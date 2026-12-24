using System.Text.Json.Serialization;

namespace Weather.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<WeatherStatus>))]
public enum WeatherStatus
{
    Success,
    NoData,
    ApiError,
    NetworkError
}
