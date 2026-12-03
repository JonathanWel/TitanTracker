using TitanApi.DTOs;
using TitanApi.Services;

namespace TitanApi.Endpoints;

public static class MetricsEndpoints
{
    public static void MapMetricsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/metrics");

        group.MapGet("/", async (IMetricService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapPost("/", async (CreateMetricRequest request, IMetricService service) =>
        {
            var result = await service.CreateAsync(request);
            return result.IsSuccess
                ? Results.Created($"/api/metrics/{result.Data!.Id}", result.Data)
                : Results.BadRequest(result.Error);
        });

        group.MapDelete("/{id:int}", async (int id, IMetricService service) =>
            await service.DeleteAsync(id) ? Results.NoContent() : Results.NotFound());
    }
}