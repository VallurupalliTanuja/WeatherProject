using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Weather.Core.Constants;
using Weather.Core.DTOs;
using Weather.Core.Enums;
using Weather.Core.Options;
using Weather.Service.Interfaces;

namespace Weather.Service.Services;

public sealed class OpenMeteoClient(
    HttpClient httpClient,
    IOptions<OpenMeteoOptions> options,
    ILogger<OpenMeteoClient> logger) : IWeatherClient
{
    private readonly OpenMeteoOptions _options = options.Value;

    public async Task<WeatherResultDto> FetchAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var url = string.Create(
            CultureInfo.InvariantCulture,
            $"?latitude={_options.Latitude}&longitude={_options.Longitude}&start_date={date:yyyy-MM-dd}&end_date={date:yyyy-MM-dd}&daily={OpenMeteoApi.DailyFields}&timezone={_options.Timezone}");

        try
        {
            var response = await httpClient.GetFromJsonAsync<OpenMeteoResponseDto>(url, cancellationToken);
            return ToResult(date, response?.Daily);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            var status = exception is JsonException or HttpRequestException { StatusCode: not null }
                ? WeatherStatus.ApiError
                : WeatherStatus.NetworkError;

            logger.LogWarning(exception, LogMessages.FetchFailed, date, status);
            return new WeatherResultDto { Date = date, Status = status };
        }
    }

    private static WeatherResultDto ToResult(DateOnly date, OpenMeteoDailyDto? daily)
    {
        var min = daily?.TemperatureMin?.FirstOrDefault();
        var max = daily?.TemperatureMax?.FirstOrDefault();
        var precipitation = daily?.PrecipitationSum?.FirstOrDefault();

        if (min is null || max is null || precipitation is null)
        {
            return new WeatherResultDto { Date = date, Status = WeatherStatus.NoData };
        }

        return new WeatherResultDto
        {
            Date = date,
            MinTemperature = min,
            MaxTemperature = max,
            Precipitation = precipitation,
            Status = WeatherStatus.Success
        };
    }
}
