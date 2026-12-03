using TitanApi.DTOs;

namespace TitanApi.Services;

public interface IMetricService
{
    Task<List<MetricResponse>> GetAllAsync();
    Task<(bool IsSuccess, string? Error, MetricResponse? Data)> CreateAsync(CreateMetricRequest request);
    Task<bool> DeleteAsync(int id);
}