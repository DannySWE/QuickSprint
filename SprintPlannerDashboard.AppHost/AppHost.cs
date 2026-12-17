using Projects;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("SprintPlannerDashboard-Server", "../SprintPlannerDashboard.Server/SprintPlannerDashboard.Server.csproj");
//builder.AddProject("SprintPlannerDashboard-Client", "../sprintPlannerDashboard.client/sprintPlannerDashboard.client.esproj");


builder.Build().Run();
