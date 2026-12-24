using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var sprintPlannerDb = builder.AddConnectionString
    ("SprintPlannerAppConnectionString");

var api = builder.AddDotnetProject("SprintPlannerDashboardServer", "../SprintPlannerDashboard.Server/SprintPlannerDashboard.Server.csproj")
    .WithReference(sprintPlannerDb);

var frontend = builder.AddJavaScriptApp("SprintPlannerDashboardServerClient", "../sprintplannerdashboard.client", runScriptName: "start")
    .WithReference(api)
    .WaitFor(api)
    .WithHttpsEndpoint(env: "PORT")
    .WithExternalHttpEndpoints();


builder.Build().Run();
