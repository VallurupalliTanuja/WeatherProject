namespace Weather.Core.Options;

public sealed class DateInputOptions
{
    public string FilePath { get; set; } = string.Empty;
    public string[] Formats { get; set; } = [];
}
