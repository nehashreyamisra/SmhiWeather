namespace SmhiWeather.Client;

public sealed class SmhiOptions
{
    public string BaseUrl { get; set; } = "https://opendata-download-metobs.smhi.se/api";

    public string ApiVersion { get; set; } = "1.0";

    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
}
