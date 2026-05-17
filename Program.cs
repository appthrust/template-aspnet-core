var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var status = () => Results.Json(new
{
    service = "aspnet-core",
    databaseConfigured = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DATABASE_URL")),
});

app.MapGet("/", status);
app.MapGet("/healthz", status);

app.Run();
