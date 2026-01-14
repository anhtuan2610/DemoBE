using System.Collections.Generic;
using ProjectDemo1.Entities;

namespace ProjectDemo1.Services.Interfaces
{
    public interface IWeatherService
    {
        IEnumerable<WeatherForecast> GetForecasts();
    }
}
