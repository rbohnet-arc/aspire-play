using AspireApp.Shared.Models;

namespace AspireApp.ApiService.Interfaces;

public interface IWeatherService
{
    IEnumerable<WeatherForecast> GetWeatherForecast();
}