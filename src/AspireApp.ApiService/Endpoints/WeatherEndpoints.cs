using AspireApp.ApiService.Interfaces;
using AspireApp.Shared;
using Microsoft.AspNetCore.Mvc;

namespace AspireApp.ApiService.Endpoints;

public class WeatherEndpoints : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api/weather");

        api.MapGet("/", () => "Weather API is running. Navigate to /api/weather/forecast to see sample data.");

        api.MapGet("/forecast", WeatherEndpoints.GetMyWeatherForecast)
            .WithName("GetWeatherForecast")
            .WithTags("Weather");
    }

    public static async Task<IResult> GetMyWeatherForecast([FromServices] IWeatherService weatherService)
    {
        var forecast = weatherService.GetWeatherForecast();
        return Results.Ok(forecast);
    }
}
