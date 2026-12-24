using System.Text.Json.Serialization;
using Weather.Core.Constants;

namespace Weather.Core.DTOs;

public sealed record OpenMeteoDailyDto
{
    [JsonPropertyName(OpenMeteoApi.TemperatureMax)]
    public IReadOnlyList<double?>? TemperatureMax { get; init; }

    [JsonPropertyName(OpenMeteoApi.TemperatureMin)]
    public IReadOnlyList<double?>? TemperatureMin { get; init; }

    [JsonPropertyName(OpenMeteoApi.PrecipitationSum)]
    public IReadOnlyList<double?>? PrecipitationSum { get; init; }
}
