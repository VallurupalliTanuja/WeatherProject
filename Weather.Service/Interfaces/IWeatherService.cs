using Weather.Core.DTOs;

namespace Weather.Service.Interfaces;

public interface IWeatherService
{
    Task<WeatherResponseDto> GetWeatherAsync(CancellationToken cancellationToken);
}
