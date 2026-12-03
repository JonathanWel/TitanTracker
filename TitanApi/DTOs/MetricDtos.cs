namespace TitanApi.DTOs;

public record CreateMetricRequest(
    double WeightKg,
    double CalfRestCm,
    double CalfPumpCm,
    double ArmPumpCm,
    double ChestCm);

public record MetricResponse(
    int Id,
    DateTime Date,
    double WeightKg,
    double CalfRestCm,
    double CalfPumpCm,
    double ArmPumpCm,
    double ChestCm);