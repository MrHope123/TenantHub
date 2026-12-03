// TenantHub.API — composition root
// Full middleware pipeline, DI wiring, and controllers added in Task 4.
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "TenantHub API");
app.Run();

// Required by WebApplicationFactory in integration tests
public partial class Program { }
