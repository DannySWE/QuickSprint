using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SprintPlannerDashboard.Application.DTOs.FormDtos;
using SprintPlannerDashboard.Application.DTOs.SprintPlannerUserDtos;
using SprintPlannerDashboard.Application.DTOs.TokenDtos;
using SprintPlannerDashboard.Application.Services;
using SprintPlannerDashboard.Domain.Entites;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SprintPlannerDashboard.Server.Extensions.Handlers
{
    public static class SprintPlannerUserHandler
    {
        public static async Task<IResult> RegisterUser(
            [FromServices] UserManager<SprintPlannerUser> userManager,
            [FromBody] RegistrationFormDto registrationFormDto,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(SprintPlannerUserHandler));
            logger.LogInformation($"User is trying to register an account email: {registrationFormDto.Email}");

            // Maps submitted form details to a new application user record
            if (registrationFormDto.Password != registrationFormDto.VerifyPassword)
                return TypedResults.BadRequest(new {  message = "Verify password doesn't match." });

            if (registrationFormDto is null)
            {
                logger.LogWarning("RegisterUser failed: RegistrationFormDto is null.");
                return TypedResults.BadRequest(new { message = "RegistrationFormDto is null." });
            }

            SprintPlannerUser user = new SprintPlannerUser()
            {
                Email = registrationFormDto.Email,
                UserName = registrationFormDto.Email,
            };

            // Attempts to securely save the user and hash their password using the Identity manager
            var createdUser = await userManager.CreateAsync(user, registrationFormDto.Password);
            await userManager.AddToRoleAsync(user, registrationFormDto.Role);

            // Returns a 200 OK status if successful, or a 400 Bad Request status with errors if it fails
            if (createdUser.Succeeded)
            {
                logger.LogWarning($"RegisterUser Successful: Created user {user.Email}");
                return Results.Ok(createdUser);
            }
            else
            {
                logger.LogWarning($"RegisterUser failed: Failed to create user {user.Email}");
                return Results.BadRequest(createdUser);
            }
        }

        public static async Task<IResult> LoginUser(
            [FromServices] UserManager<SprintPlannerUser> userManager, 
            [FromBody] LoginFormDto loginDto,
            [FromServices]TokenService tokenService,
            ILoggerFactory loggerFactory)
        {
            // Finds the user in the database by their email address
            var user = await userManager.FindByEmailAsync(loginDto.Email);
            var logger = loggerFactory.CreateLogger(nameof(SprintPlannerUserHandler));

            // Checks if the user exists and if the submitted password is correct
            // Fail early if user doesn't exist or password matches incorrectly
            if (user == null || !await userManager.CheckPasswordAsync(user, loginDto.Password))
            {
                logger.LogWarning($"LoginUser failed: Failed to login user, invalid password or null user");
                return TypedResults.BadRequest(new { message = "Email or password is incorrect." });
            }

            var accessToken = await tokenService.CreateToken(userManager, user);
            var refreshToken = tokenService.CreateRefreshToken();

            var daysConfig = "7";
            var refreshTokenExpiryTime = DateTime.UtcNow.AddDays(double.Parse(daysConfig));

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = refreshTokenExpiryTime;

            // Commit the changes to your persistent storage layer
            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                logger.LogWarning($"LoginUser failed: Failed to commit changes to user: {user.Email}");
                return TypedResults.StatusCode(StatusCodes.Status500InternalServerError);
            }

            TokenDto tokenDto = new TokenDto(AccessToken: accessToken, RefreshToken: refreshToken, RefreshTokenExpiryTime: refreshTokenExpiryTime);
            logger.LogWarning($"LoginUser sucessful: logged in user: {user.Email}");
            return TypedResults.Ok(tokenDto);
        }

        public static async Task<IResult> DeleteUser(
            [FromServices] UserManager<SprintPlannerUser> userManager,
            [FromBody] UserDto userDto, IConfiguration _config,
            ILoggerFactory loggerFactory)
        {
            // Finds the user in the database by their email address
            var user = await userManager.FindByEmailAsync(userDto.Email);
            var logger = loggerFactory.CreateLogger(nameof(SprintPlannerUserHandler));

            // Checks if the user exists and if the submitted password is correct
            if (user != null && await userManager.CheckPasswordAsync(user, userDto.Password))
            {
                logger.LogInformation($"DeleteUser successful: Deleted user {user.Email}");
                await userManager.DeleteAsync(user);
                return TypedResults.NoContent();
            }
            // Returns a 400 Bad Request response if the email or password is wrong
            else
            {
                logger.LogWarning($"DeleteUser failed: failed to delete user: user null or email/password is incorrect.");
                return Results.BadRequest(new { message = "Email or password is incorrect." });
            }
        }

        [Authorize]
        public static async Task<IResult> GetUserProfile(ClaimsPrincipal userClaims, UserManager<SprintPlannerUser> userManager)
        {
            var userId = userClaims.Claims.FirstOrDefault(c => c.Type == "UserID")!.Value;
            var user = await userManager.FindByIdAsync(userId);

            if (user is not null)
            {
                var userRoles = await userManager.GetRolesAsync(user);

                if (userRoles.Count > 0)
                {
                    return TypedResults.Ok(new
                    {
                        Id = user.Id,
                        Email = user.Email,
                        Role = userRoles[0]
                    });
                }
                else
                {
                    return TypedResults.Ok(new
                    {
                        Id = user.Id,
                        Email = user.Email,
                    });
                }
            }
            else
            {
                return TypedResults.NotFound();
            }
        }

        public static async Task<IResult> Refresh([FromBody] TokenDto tokenDto, [FromServices] UserManager<SprintPlannerUser> userManager, [FromServices] TokenService tokenService)
        {
            // Extract the user identity from the expired access token
            var principal = tokenService.GetPrincipalFromExpiredToken(tokenDto.AccessToken);
            var userId = principal.Claims.First(u => u.Type == "UserID").Value;

            if (userId is null) return TypedResults.Unauthorized();

            // Look up the user using Identity
            var user = await userManager.FindByIdAsync(userId.ToString());
            if (user is null || user.RefreshToken != tokenDto.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return TypedResults.Unauthorized(); // 0.6.1, 0.6.13
            }

            // Generate a fresh pair of tokens
            var newAccessToken = tokenService.GenerateAccessToken(principal.Claims);
            var newRefreshToken = tokenService.CreateRefreshToken();

            // Save the new refresh token to the database (Token Rotation)
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await userManager.UpdateAsync(user);

            return TypedResults.Ok(new
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
            
        }
    }
}
