namespace SmhiWeather.Core.Models;

public sealed record TemperatureReading(string StationName, double Celsius, DateTimeOffset Timestamp);

public sealed record AverageTemperature(double AverageCelsius, int StationCount, DateTimeOffset AsOf);
