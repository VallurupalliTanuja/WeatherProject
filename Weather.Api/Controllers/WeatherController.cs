using Microsoft.AspNetCore.Mvc;
using Weather.Core.DTOs;
using Weather.Service.Interfaces;

namespace Weather.Api.Controllers;

[ApiController]
[Route("api/weather")]
public sealed class WeatherController(IWeatherService weatherService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<WeatherResponseDto>> GetAsync(CancellationToken cancellationToken)
    {
        return Ok(await weatherService.GetWeatherAsync(cancellationToken));
    }
        
}
