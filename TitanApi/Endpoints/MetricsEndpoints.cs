using Microsoft.EntityFrameworkCore;
using TitanApi.Data;
using TitanApi.Models;

namespace TitanApi.Endpoints;

public static class MetricsEndpoints
{
    public static void MapMetricsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/metrics");

        // GET: haal alle metingen op (nieuwste bovenaan)
        group.MapGet("/", async (AppDbContext db) =>
            await db.Metrics.OrderByDescending(m => m.Date).ToListAsync());

        // POST: voeg een nieuwe meting toe met validatie
        group.MapPost("/", async (BodyMetric input, AppDbContext db) =>
        {
            if (input.WeightKg is < 40 or > 200 ||
                input.CalfRestCm is < 20 or > 70 ||
                input.CalfPumpCm is < 20 or > 70 ||
                input.ArmPumpCm is < 20 or > 70 ||
                input.ChestCm is < 50 or > 180)
            {
                return Results.BadRequest("Ongeldige meting: controleer of alle waarden realistisch zijn.");
            }

            input.Date = DateTime.UtcNow;
            db.Metrics.Add(input);
            await db.SaveChangesAsync();
            return Results.Created($"/api/metrics/{input.Id}", input);
        });

        // DELETE: verwijder een verkeerde meting
        group.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
        {
            var item = await db.Metrics.FindAsync(id);
            if (item is null) return Results.NotFound();

            db.Metrics.Remove(item);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}
