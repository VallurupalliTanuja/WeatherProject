using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Weather.Core.DTOs;
using Weather.Core.Enums;
using Weather.Core.Options;
using Weather.Service.Services;
using Weather.Tests.Helpers;

namespace Weather.Tests.Services;

public sealed class JsonWeatherStoreTests : IDisposable
{
    private readonly TemporaryDirectory _directory = new();
    private readonly string _storagePath;
    private readonly JsonWeatherStore _store;

    private readonly WeatherResultDto _result = new()
    {
        Date = new DateOnly(2021, 2, 27),
        MinTemperature = 9.9,
        MaxTemperature = 22.8,
        Precipitation = 30.2,
        Status = WeatherStatus.Success
    };

    public JsonWeatherStoreTests()
    {
        _storagePath = _directory.GetPath("weather-data");
        var options = Options.Create(new WeatherStorageOptions { DirectoryPath = _storagePath });
        _store = new JsonWeatherStore(options, NullLogger<JsonWeatherStore>.Instance);
    }

    [Fact]
    public async Task SaveAsync_ThenFindAsync_ReturnsSavedResult()
    {
        await _store.SaveAsync(_result, CancellationToken.None);

        var found = await _store.FindAsync(_result.Date, CancellationToken.None);

        Assert.Equal(_result, found);
        Assert.True(File.Exists(Path.Combine(_storagePath, "2021-02-27.json")));
    }

    [Fact]
    public async Task FindAsync_NothingStored_ReturnsNull()
    {
        Assert.Null(await _store.FindAsync(_result.Date, CancellationToken.None));
    }

    [Theory]
    [InlineData("")]
    [InlineData("{}")]
    [InlineData("""{"date":"2021-02""")]
    public async Task FindAsync_DamagedFile_ReturnsNull(string content)
    {
        Directory.CreateDirectory(_storagePath);
        await File.WriteAllTextAsync(Path.Combine(_storagePath, "2021-02-27.json"), content);

        Assert.Null(await _store.FindAsync(_result.Date, CancellationToken.None));
    }

    [Fact]
    public async Task SaveAsync_StorageUnavailable_DoesNotThrow()
    {
        await File.WriteAllTextAsync(_storagePath, "a file where the folder should be");

        var exception = await Record.ExceptionAsync(async () =>
        {
            await _store.SaveAsync(_result, CancellationToken.None);
        });

        Assert.Null(exception);
    }

    public void Dispose()
    {
        _directory.Dispose();
    }
}
