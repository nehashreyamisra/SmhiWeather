namespace SmhiWeather.Client;

public sealed class SmhiException : Exception
{
    public SmhiException(string message) : base(message)
    {
    }

    public SmhiException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
