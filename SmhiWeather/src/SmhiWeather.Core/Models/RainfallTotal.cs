namespace SmhiWeather.Core.Models;

public sealed record RainfallTotal(
    string City,
    string StationName,
    double Millimeters,
    DateTimeOffset From,
    DateTimeOffset To,
    int MonthCount);
