namespace Weather.Core.Options;

public sealed class OpenMeteoOptions
{
    public string BaseUrl { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Timezone { get; set; } = string.Empty;
}
