namespace SmhiWeather.Core;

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
