using NSubstitute;
using Weather.Core.DTOs;
using Weather.Core.Enums;
using Weather.Service.Interfaces;
using Weather.Service.Services;

namespace Weather.Tests.Services;

public class WeatherServiceTests
{
    private static readonly DateOnly FirstDate = new(2021, 2, 27);
    private static readonly DateOnly SecondDate = new(2022, 6, 2);

    private readonly IDateInputReader _reader = Substitute.For<IDateInputReader>();
    private readonly IWeatherStore _store = Substitute.For<IWeatherStore>();
    private readonly IWeatherClient _client = Substitute.For<IWeatherClient>();
    private readonly WeatherService _service;

    public WeatherServiceTests()
    {
        _service = new WeatherService(_reader, _store, _client);
        _store.FindAsync(default, default).ReturnsForAnyArgs((WeatherResultDto?)null);
    }

    [Fact]
    public async Task GetWeatherAsync_StoredDate_DoesNotCallClient()
    {
        var stored = CreateResult(FirstDate, WeatherStatus.Success);
        SetInput([FirstDate]);
        _store.FindAsync(FirstDate, Arg.Any<CancellationToken>()).Returns(stored);

        var response = await _service.GetWeatherAsync(CancellationToken.None);

        Assert.Equal([stored], response.Results);
        await _client.DidNotReceiveWithAnyArgs().FetchAsync(default, default);
        await _store.DidNotReceiveWithAnyArgs().SaveAsync(default!, default);
    }

    [Fact]
    public async Task GetWeatherAsync_NewDate_FetchesAndStoresResult()
    {
        var fetched = CreateResult(FirstDate, WeatherStatus.Success);
        SetInput([FirstDate]);
        _client.FetchAsync(FirstDate, Arg.Any<CancellationToken>()).Returns(fetched);

        var response = await _service.GetWeatherAsync(CancellationToken.None);

        Assert.Equal([fetched], response.Results);
        await _store.Received(1).SaveAsync(fetched, Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(WeatherStatus.NoData)]
    [InlineData(WeatherStatus.ApiError)]
    [InlineData(WeatherStatus.NetworkError)]
    public async Task GetWeatherAsync_FailedFetch_IsReturnedButNotStored(WeatherStatus status)
    {
        var failed = CreateResult(FirstDate, status);
        SetInput([FirstDate]);
        _client.FetchAsync(FirstDate, Arg.Any<CancellationToken>()).Returns(failed);

        var response = await _service.GetWeatherAsync(CancellationToken.None);

        Assert.Equal([failed], response.Results);
        await _store.DidNotReceiveWithAnyArgs().SaveAsync(default!, default);
    }

    [Fact]
    public async Task GetWeatherAsync_OneDateFails_StillReturnsOthersInOrder()
    {
        var failed = CreateResult(FirstDate, WeatherStatus.NetworkError);
        var fetched = CreateResult(SecondDate, WeatherStatus.Success);
        SetInput([FirstDate, SecondDate]);
        _client.FetchAsync(FirstDate, Arg.Any<CancellationToken>()).Returns(failed);
        _client.FetchAsync(SecondDate, Arg.Any<CancellationToken>()).Returns(fetched);

        var response = await _service.GetWeatherAsync(CancellationToken.None);

        Assert.Equal([failed, fetched], response.Results);
    }

    [Fact]
    public async Task GetWeatherAsync_InvalidDates_ArePassedThrough()
    {
        SetInput([], ["April 31, 2022"]);

        var response = await _service.GetWeatherAsync(CancellationToken.None);

        Assert.Empty(response.Results);
        Assert.Equal(["April 31, 2022"], response.InvalidDates);
    }

    private void SetInput(DateOnly[] validDates, string[]? invalidDates = null)
    {
        _reader.ReadAsync(Arg.Any<CancellationToken>()).Returns(new DateInputDto(validDates, invalidDates ?? []));
    }

    private static WeatherResultDto CreateResult(DateOnly date, WeatherStatus status)
    {
        return new WeatherResultDto { Date = date, Status = status };
    }
}
