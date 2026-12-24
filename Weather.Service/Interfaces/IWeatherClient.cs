using Weather.Core.DTOs;

namespace Weather.Service.Interfaces;

public interface IWeatherClient
{
    Task<WeatherResultDto> FetchAsync(DateOnly date, CancellationToken cancellationToken);
}
