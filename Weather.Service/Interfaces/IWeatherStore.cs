using Weather.Core.DTOs;

namespace Weather.Service.Interfaces;

public interface IWeatherStore
{
    Task<WeatherResultDto?> FindAsync(DateOnly date, CancellationToken cancellationToken);

    Task SaveAsync(WeatherResultDto result, CancellationToken cancellationToken);
}
