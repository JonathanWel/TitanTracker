using Microsoft.EntityFrameworkCore;
using TitanApi.Data;
using TitanApi.DTOs;
using TitanApi.Services;

namespace TitanApi.Tests;

public class MetricServiceTests
{
    private static AppDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_ValidMetric_SavesAndReturnsDto()
    {
        await using var db = CreateInMemoryDb();
        var service = new MetricService(db);

        var result = await service.CreateAsync(new CreateMetricRequest(83.0, 36.0, 37.5, 40.5, 104.0));

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(104.0, result.Data.ChestCm);
    }

    [Fact]
    public async Task CreateAsync_InvalidNegativeWeight_ReturnsValidationError()
    {
        await using var db = CreateInMemoryDb();
        var service = new MetricService(db);

        var result = await service.CreateAsync(new CreateMetricRequest(-50.0, 36.0, 37.5, 40.5, 104.0));

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Empty(db.Metrics);
    }
}