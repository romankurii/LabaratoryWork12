using Microsoft.AspNetCore.Mvc;
using LaboratoryWork12.Services;

namespace LaboratoryWork12.Controllers;

[ApiController]
[Route("api/weather")]
public class WeatherController : ControllerBase
{
    private readonly WeatherService _weatherService;

    public WeatherController(WeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet("{city}")]
    public async Task<IActionResult> GetWeather(string city)
    {
        var result = await _weatherService.GetFormattedWeatherAsync(city);

        return Ok(new { message = result });
    }
}