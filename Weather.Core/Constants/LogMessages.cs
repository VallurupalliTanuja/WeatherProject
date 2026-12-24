namespace Weather.Core.Constants;

public static class LogMessages
{
    public const string InvalidDate = "Skipping invalid date {Input}";
    public const string FetchFailed = "Weather fetch for {Date} failed with {Status}";
    public const string ReadFailed = "Stored weather for {Date} could not be read and will be fetched again";
    public const string SaveFailed = "Weather for {Date} could not be stored";
}
