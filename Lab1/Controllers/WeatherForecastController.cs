using Microsoft.AspNetCore.Mvc;
using Lab1.Services;
using Lab1.Models;
using Lab1.Models.Enums;

namespace Lab1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly ILogger<WeatherController> _logger;
        public WeatherController(ILogger<WeatherController> logger)
        {
            _logger = logger;
        }
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet]
        public IEnumerable<WeatherForecast> Get()
        {
            _logger.LogInformation("User requested weather");
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("temperature/{cityId}")]
        public string GetTempForCity(int cityId, [FromServices] ITemperatureService temperatureService)
        {
            try
            {
                _logger.LogInformation("User requested temperature for {cityId}", cityId);
                return temperatureService.GetTempForCity(cityId);
            }
            catch
            {
                _logger.LogError("User requested temperature for {cityId}", cityId);
                return "City not found";
            }
            
        }
        [HttpGet("winddirection")]
        public string GetWindDirection([FromServices] IWindService windService)
        {
                _logger.LogInformation("User requested wind direction");
                return windService.GetWindDirection();

        }
        [HttpGet("forecast/{cityName}")]
        public async Task<ActionResult<WeatherResponse>> GetWeatherForecastAsync(
        string cityName,
        [FromServices] IWeatherForecastService weatherService)
        {
            try
            {
                _logger.LogInformation("User requested forecast for {CityName}", cityName);

                var forecast = await weatherService.GetWeatherForecastAsync(cityName);

                return Ok(forecast);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Forecast not found for city {CityName}", cityName);

                return NotFound($"City '{cityName}' not found.");
            }
        }
    }
}