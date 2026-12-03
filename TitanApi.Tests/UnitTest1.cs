using Microsoft.EntityFrameworkCore;
using TitanApi.Data;
using TitanApi.Models;

namespace TitanApi.Tests;

public class MetricsDatabaseTests 
{
    [Fact] 
    public async Task CanSaveAndRetrieveBodyMetricWithChest() 
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options; 
        
        await using var db = new AppDbContext(options); 
        
        db.Metrics.Add(new BodyMetric 
        {
            WeightKg = 83.0, 
            CalfRestCm = 36.0, 
            CalfPumpCm = 37.5, 
            ArmPumpCm = 40.5, 
            ChestCm = 104.0 
        }); 
        await db.SaveChangesAsync(); 
        
        var saved = await db.Metrics.FirstOrDefaultAsync(); 
        Assert.NotNull(saved); 
        Assert.Equal(83.0, saved.WeightKg); 
        Assert.Equal(104.0, saved.ChestCm); 
    } 
}
