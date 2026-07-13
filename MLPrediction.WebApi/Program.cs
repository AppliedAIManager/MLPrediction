using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
// Swagger/Swashbuckle is provided via package; keep configuration minimal to avoid runtime type mismatches.

var builder = WebApplication.CreateBuilder(args);

// Add controllers only. Do not depend on Swashbuckle/Swagger at runtime so the app can run without package restore.
builder.Services.AddControllers();

var app = builder.Build();

// Serve static files (including the static Swagger UI) from wwwroot for all environments.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
