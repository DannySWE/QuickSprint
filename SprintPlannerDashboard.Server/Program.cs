using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using SprintPlannerDashboard.Application.Services;
using SprintPlannerDashboard.Domain.Entites;
using SprintPlannerDashboard.Domain.Interfaces;
using SprintPlannerDashboard.Server.Data;
using SprintPlannerDashboard.Server.Extensions.Endpoints;
using SprintPlannerDashboard.Server.Repositories;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//Generate Documents for Minimal API endpoints
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "SprintProjectsAPI",
            Version = "v1",
            Description = "An API for managing sprint projects."
        };

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Enter a valid JWT bearer token."
        };

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer")] = new List<string>()
        });

        return Task.CompletedTask;
    });
});

//enable Aspire Open Telemerty(OTEL)
builder.AddServiceDefaults();
//generates problem details HTTP responses for API errors
builder.Services.AddProblemDetails();
//Adding the applications DbContexts
builder.Services.AddDbContext<SprintPlannerDbContext>(option =>
{
    //sql server sprint database connection string via user secrets
    option.UseSqlServer(builder.Configuration["ConnectionStrings:SprintPlannerAppConnectionString"]);
});
builder.Services.AddDbContext<SprintPlannerUserDbContext>(options =>
{
    //sql server user database connection string via user secrets
    options.UseSqlServer(builder.Configuration["ConnectionStrings:SprintPlannerAppConnectionStringUsers"]);
});
builder.EnrichSqlServerDbContext<SprintPlannerDbContext>();

//Adds roles store for the specified user class and context
builder.Services
    .AddIdentityCore<SprintPlannerUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SprintPlannerUserDbContext>();
//Configures IdentityOptions for password requriements
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
});

//Add authentication and JWT bearer token options
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Prevents the application from saving the access token in the AuthenticationProperties.
        // Disabling this reduces memory usage since the token is already read from the request headers.
        options.SaveToken = false;

        // Defines the specific rules for validating incoming JWT tokens
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Forces the application to verify that the token was signed by a trusted key
            ValidateIssuerSigningKey = true,
            // Specifies the secret key used to decrypt and verify the token's digital signature
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["AppSettings:JWTSecret"]!)),
            ValidateIssuer = true,
            ValidateAudience = true,

            ValidIssuer = builder.Configuration["AppSettings:Issuer"],
            ValidAudience = builder.Configuration["AppSettings:Audience"]
        };
    });

//Adds authorization and authorization builder
builder.Services.AddAuthorization()
    .AddAuthorizationBuilder()
    //Adds a policy for authorizing a user 
        .AddPolicy("RequireAdmin", policy =>
        {
            policy.RequireAuthenticatedUser()
            .RequireClaim(ClaimTypes.Role, "Admin");
        });
//Registeres metadata-discovery services for OpenAPI, Swagger or Scalar to inspect
//ASP.NET Core Minimal API endpoints. Methods like MapGet and MapPost will be seen
//by document genereators
builder.Services.AddEndpointsApiExplorer();
//registers Cross-Origin Resource Sharing (CORS) services in an ASP.NET Core
//application's Dependency Injection (DI) container
builder.Services.AddCors();
//Register the nessecary classes or interfaces into the dependecy injection service
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<SprintProjectRepository>();
builder.Services.AddScoped<SprintProjectBoardRepository>();
builder.Services.AddScoped<SprintRepository>();
builder.Services.AddScoped<BacklogItemRepository>();
builder.Services.AddScoped<ProjectTaskRepository>();
builder.Services.AddScoped<TokenService>();

var app = builder.Build();

//MIDDLEWARE
//Aspire endpoints
app.MapDefaultEndpoints();

app.UseCors(options =>
{
    options.WithOrigins(["https://localhost:7127", "http://localhost:5091"])
    .AllowAnyMethod()
    .AllowAnyHeader();
});


app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // openapi/v1.json
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseExceptionHandler();
}

//will cause authorization using http to fail because the redirect
//does not carry the header, use https 
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

//app.MapIdentityApi<SprintPlannerUser>();
app.MapSprintProjectEndpoints()
    .MapProjectBoardEndpoints()
    .MapSprintEndpoints()
    .MapBacklogItemEndpoints()
    .MapProjectTaskEndpoints()
    .MapUserAuthEndpoints();


app.MapFallbackToFile("/index.html");

app.Run();

