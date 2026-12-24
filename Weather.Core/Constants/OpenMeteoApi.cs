namespace Weather.Core.Constants;

public static class OpenMeteoApi
{
    public const string TemperatureMax = "temperature_2m_max";
    public const string TemperatureMin = "temperature_2m_min";
    public const string PrecipitationSum = "precipitation_sum";
    public const string DailyFields = $"{TemperatureMax},{TemperatureMin},{PrecipitationSum}";
}
