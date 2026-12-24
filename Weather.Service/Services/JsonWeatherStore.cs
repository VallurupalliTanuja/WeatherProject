using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Weather.Core.Constants;
using Weather.Core.DTOs;
using Weather.Core.Options;
using Weather.Service.Interfaces;

namespace Weather.Service.Services;

public sealed class JsonWeatherStore(
    IOptions<WeatherStorageOptions> options,
    ILogger<JsonWeatherStore> logger) : IWeatherStore
{
    private static readonly JsonSerializerOptions SerializerOptions =
        new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly string _directoryPath = options.Value.DirectoryPath;

    public async Task<WeatherResultDto?> FindAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var path = GetPath(date);

        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<WeatherResultDto>(
                stream,
                SerializerOptions,
                cancellationToken);
        }
        catch (Exception exception) when (exception is JsonException || IsFileError(exception))
        {
            logger.LogWarning(exception, LogMessages.ReadFailed, date);
            return null;
        }
    }

    public async Task SaveAsync(WeatherResultDto result, CancellationToken cancellationToken)
    {
        try
        {
            Directory.CreateDirectory(_directoryPath);
            await using var stream = File.Create(GetPath(result.Date));
            await JsonSerializer.SerializeAsync(stream, result, SerializerOptions, cancellationToken);
        }
        catch (Exception exception) when (IsFileError(exception))
        {
            logger.LogWarning(exception, LogMessages.SaveFailed, result.Date);
        }
    }

    private string GetPath(DateOnly date)
    {
        var fileName = date.ToString(FileFormats.IsoDate, CultureInfo.InvariantCulture) + FileFormats.JsonExtension;
        return Path.Combine(_directoryPath, fileName);
    }

    private static bool IsFileError(Exception exception)
    {
        return exception is IOException or UnauthorizedAccessException;
    }
}
