namespace AspireApp.Shared.Models;

public record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary) : IEquatable<WeatherForecast>
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}