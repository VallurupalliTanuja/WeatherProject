using Weather.Core.Enums;

namespace Weather.Core.DTOs;

public sealed record WeatherResultDto
{
    public required DateOnly Date { get; init; }
    public double? MinTemperature { get; init; }
    public double? MaxTemperature { get; init; }
    public double? Precipitation { get; init; }
    public required WeatherStatus Status { get; init; }
}
