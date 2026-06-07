namespace SmhiWeather.Core;

/// <summary>
/// Thrown when a requested city cannot be resolved to a station with usable data.
/// Represents a client-input problem (HTTP 404), distinct from an upstream SMHI failure.
/// </summary>
public sealed class CityNotFoundException : Exception
{
        public string City { get; }

    public CityNotFoundException(string city)
        : this(city, $"No weather station matching city '{city}' was found.")
    {
    }

    public CityNotFoundException(string city, string message) : base(message)
    {
        City = city;
    }
}
