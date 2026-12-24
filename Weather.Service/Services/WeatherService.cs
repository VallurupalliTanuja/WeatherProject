using Weather.Core.DTOs;
using Weather.Core.Enums;
using Weather.Service.Interfaces;

namespace Weather.Service.Services;

public sealed class WeatherService(
    IDateInputReader dateInputReader,
    IWeatherStore weatherStore,
    IWeatherClient weatherClient) : IWeatherService
{
    public async Task<WeatherResponseDto> GetWeatherAsync(CancellationToken cancellationToken)
    {
        var input = await dateInputReader.ReadAsync(cancellationToken);
        var results = new List<WeatherResultDto>(input.ValidDates.Count);

        foreach (var date in input.ValidDates)
        {
            results.Add(await GetForDateAsync(date, cancellationToken));
        }

        return new WeatherResponseDto(results, input.InvalidDates);
    }

    private async Task<WeatherResultDto> GetForDateAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var stored = await weatherStore.FindAsync(date, cancellationToken);

        if (stored is not null)
        {
            return stored;
        }

        var result = await weatherClient.FetchAsync(date, cancellationToken);

        if (result.Status == WeatherStatus.Success)
        {
            await weatherStore.SaveAsync(result, cancellationToken);
        }

        return result;
    }
}
