namespace Weather.Core.DTOs;

public sealed record WeatherResponseDto(
    IReadOnlyList<WeatherResultDto> Results,
    IReadOnlyList<string> InvalidDates);
