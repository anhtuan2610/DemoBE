using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDemo1.DTOs;
using ProjectDemo1.Entities;
using ProjectDemo1.Services.Interfaces;

namespace ProjectDemo1.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IWeatherService _weatherService;
        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(IWeatherService weatherService, ILogger<WeatherForecastController> logger)
        {
            _weatherService = weatherService;
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public ActionResult<ApiResponse<IEnumerable<WeatherForecast>>> Get()
        {
            var data = _weatherService.GetForecasts();
            return Ok(ApiResponse<IEnumerable<WeatherForecast>>.Ok(data));
        }
    }
}
