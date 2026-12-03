using Microsoft.EntityFrameworkCore;
using TitanApi.Data;
using TitanApi.Endpoints;
using TitanApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Registreer SQLite database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=titan.db"));
builder.Services.AddScoped<TitanApi.Services.IMetricService, TitanApi.Services.MetricService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});


var app = builder.Build();

// Zorg dat de database bestaat en vul jouw startcijfers in als hij nog leeg is
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Metrics.Any())
    {
        db.Metrics.Add(new BodyMetric
        {
            Date = DateTime.UtcNow,
            WeightKg = 83.0,
            CalfRestCm = 36.0,
            CalfPumpCm = 37.5,
            ArmPumpCm = 40.5,
            ChestCm = 104
        });
        db.SaveChanges();
    }
}

// Serveer index.html uit wwwroot en koppel de API-endpoints
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors("AllowReact");
app.MapMetricsEndpoints();

app.Run();