using Microsoft.EntityFrameworkCore;
using TitanApi.Models;

namespace TitanApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<BodyMetric> Metrics => Set<BodyMetric>();
}