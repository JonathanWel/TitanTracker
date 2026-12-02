namespace TitanApi.Models;

public class BodyMetric
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public double WeightKg { get; set; }
    public double CalfRestCm { get; set; }
    public double CalfPumpCm { get; set; }
    public double ArmPumpCm { get; set; }
    public double ChestCm { get; set; }
}