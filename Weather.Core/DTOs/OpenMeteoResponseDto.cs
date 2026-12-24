namespace Weather.Core.DTOs;

public sealed record OpenMeteoResponseDto
{
    public OpenMeteoDailyDto? Daily { get; init; }
}
