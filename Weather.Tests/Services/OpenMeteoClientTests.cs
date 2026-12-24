using System.Globalization;
using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Weather.Core.Enums;
using Weather.Core.Options;
using Weather.Service.Services;
using Weather.Tests.Helpers;

namespace Weather.Tests.Services;

public class OpenMeteoClientTests
{
    private const string ValidResponse =
        """{"daily":{"temperature_2m_max":[22.8],"temperature_2m_min":[9.9],"precipitation_sum":[30.2]}}""";

    private static readonly DateOnly Date = new(2021, 2, 27);

    [Fact]
    public async Task FetchAsync_ValidResponse_ReturnsWeather()
    {
        var client = CreateClient(new StubHttpMessageHandler(HttpStatusCode.OK, ValidResponse));

        var result = await client.FetchAsync(Date, CancellationToken.None);

        Assert.Equal(WeatherStatus.Success, result.Status);
        Assert.Equal(Date, result.Date);
        Assert.Equal(9.9, result.MinTemperature);
        Assert.Equal(22.8, result.MaxTemperature);
        Assert.Equal(30.2, result.Precipitation);
    }

    [Fact]
    public async Task FetchAsync_CultureWithDecimalComma_SendsInvariantUrl()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var originalCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

        try
        {
            await CreateClient(handler).FetchAsync(Date, CancellationToken.None);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }

        Assert.Equal(
            "https://example.test/v1/archive?latitude=32.78&longitude=-96.8" +
            "&start_date=2021-02-27&end_date=2021-02-27" +
            "&daily=temperature_2m_max,temperature_2m_min,precipitation_sum&timezone=auto",
            handler.RequestUri?.AbsoluteUri);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("""{"daily":{"temperature_2m_max":[],"temperature_2m_min":[],"precipitation_sum":[]}}""")]
    [InlineData("""{"daily":{"temperature_2m_max":[null],"temperature_2m_min":[null],"precipitation_sum":[null]}}""")]
    [InlineData("""{"daily":{"temperature_2m_max":[22.8],"temperature_2m_min":[9.9],"precipitation_sum":[null]}}""")]
    public async Task FetchAsync_MissingValues_ReturnsNoData(string content)
    {
        var client = CreateClient(new StubHttpMessageHandler(HttpStatusCode.OK, content));

        var result = await client.FetchAsync(Date, CancellationToken.None);

        Assert.Equal(WeatherStatus.NoData, result.Status);
        Assert.Null(result.MinTemperature);
        Assert.Null(result.MaxTemperature);
        Assert.Null(result.Precipitation);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, """{"error":true,"reason":"out of range"}""")]
    [InlineData(HttpStatusCode.BadGateway, "<html></html>")]
    [InlineData(HttpStatusCode.OK, "<html></html>")]
    public async Task FetchAsync_ErrorOrUnreadableResponse_ReturnsApiError(HttpStatusCode statusCode, string content)
    {
        var client = CreateClient(new StubHttpMessageHandler(statusCode, content));

        var result = await client.FetchAsync(Date, CancellationToken.None);

        Assert.Equal(WeatherStatus.ApiError, result.Status);
    }

    [Fact]
    public async Task FetchAsync_ConnectionFailure_ReturnsNetworkError()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, ValidResponse, new HttpRequestException());

        var result = await CreateClient(handler).FetchAsync(Date, CancellationToken.None);

        Assert.Equal(WeatherStatus.NetworkError, result.Status);
    }

    [Fact]
    public async Task FetchAsync_Timeout_ReturnsNetworkError()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, ValidResponse, new TaskCanceledException());

        var result = await CreateClient(handler).FetchAsync(Date, CancellationToken.None);

        Assert.Equal(WeatherStatus.NetworkError, result.Status);
    }

    [Fact]
    public async Task FetchAsync_CancelledByCaller_Throws()
    {
        var client = CreateClient(new StubHttpMessageHandler(HttpStatusCode.OK, ValidResponse));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
            await client.FetchAsync(Date, new CancellationToken(canceled: true));
        });
    }

    private static OpenMeteoClient CreateClient(StubHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/v1/archive") };
        var options = Options.Create(new OpenMeteoOptions { Latitude = 32.78, Longitude = -96.8, Timezone = "auto" });
        return new OpenMeteoClient(httpClient, options, NullLogger<OpenMeteoClient>.Instance);
    }
}
