using Microsoft.EntityFrameworkCore;
using TitanApi.Data;
using TitanApi.DTOs;
using TitanApi.Models;

namespace TitanApi.Services;

public class MetricService(AppDbContext db) : IMetricService
{
    public async Task<List<MetricResponse>> GetAllAsync()
{
    return await db.Metrics
        .OrderByDescending(m => m.Date)
        .Select(m => new MetricResponse(
            m.Id, m.Date, m.WeightKg, m.CalfRestCm, m.CalfPumpCm, m.ArmPumpCm, m.ChestCm))
        .ToListAsync();
}

public async Task<(bool IsSuccess, string? Error, MetricResponse? Data)> CreateAsync(CreateMetricRequest request)
{
    if (request.WeightKg is < 40 or > 200 ||
        request.CalfRestCm is < 20 or > 70 ||
        request.CalfPumpCm is < 20 or > 70 ||
        request.ArmPumpCm is < 20 or > 70 ||
        request.ChestCm is < 50 or > 180)
    {
        return (false, "Ongeldige meting: controleer of alle waarden realistisch zijn.", null);
    }

    var entity = new BodyMetric
    {
        Date = DateTime.UtcNow,
        WeightKg = request.WeightKg,
        CalfRestCm = request.CalfRestCm,
        CalfPumpCm = request.CalfPumpCm,
        ArmPumpCm = request.ArmPumpCm,
        ChestCm = request.ChestCm
    };

    db.Metrics.Add(entity);
    await db.SaveChangesAsync();

    var response = new MetricResponse(
        entity.Id, entity.Date, entity.WeightKg, entity.CalfRestCm, entity.CalfPumpCm, entity.ArmPumpCm, entity.ChestCm);

    return (true, null, response);
}

public async Task<bool> DeleteAsync(int id)
{
    var item = await db.Metrics.FindAsync(id);
    if (item is null) return false;

    db.Metrics.Remove(item);
    await db.SaveChangesAsync();
    return true;
}
}