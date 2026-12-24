using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;
using Weather.Core.Options;
using Weather.Service.Interfaces;
using Weather.Service.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.Configure<DateInputOptions>(builder.Configuration.GetSection("DateInput"));
builder.Services.Configure<OpenMeteoOptions>(builder.Configuration.GetSection("OpenMeteo"));
builder.Services.Configure<WeatherStorageOptions>(builder.Configuration.GetSection("WeatherStorage"));

builder.Services.AddSingleton<IDateParser, DateParser>();
builder.Services.AddSingleton<IDateInputReader, DateFileReader>();
builder.Services.AddSingleton<IWeatherStore, JsonWeatherStore>();
builder.Services.AddScoped<IWeatherService, WeatherService>();

builder.Services
    .AddHttpClient<IWeatherClient, OpenMeteoClient>((provider, client) =>
    {
        client.BaseAddress = new Uri(provider.GetRequiredService<IOptions<OpenMeteoOptions>>().Value.BaseUrl);
    })
    .AddResilienceHandler(nameof(OpenMeteoClient), pipeline =>
    {
        // Order matters: the first timeout covers all attempts, the last covers each one.
        pipeline.AddTimeout(TimeSpan.FromSeconds(30));
        pipeline.AddRetry(new HttpRetryStrategyOptions
        {
            MaxRetryAttempts = 3,
            BackoffType = DelayBackoffType.Exponential,
            Delay = TimeSpan.FromSeconds(1),
            UseJitter = true
        });
        pipeline.AddTimeout(TimeSpan.FromSeconds(10));
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.MapControllers();

app.Run();
