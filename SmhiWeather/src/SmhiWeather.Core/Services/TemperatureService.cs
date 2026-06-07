using System.Globalization;
using SmhiWeather.Client;
using SmhiWeather.Core.Models;

namespace SmhiWeather.Core.Services;

public sealed class TemperatureService
{
    /// <summary>SMHI parameter 1: air temperature, instantaneous value, once per hour.</summary>
    private const int AirTemperatureHourlyParameter = 1;

    private readonly ISmhiClient _client;

    public TemperatureService(ISmhiClient client)
    {
        _client = client;
    }

    public async Task<AverageTemperature> GetSwedenAverageLastHourAsync(CancellationToken cancellationToken = default)
    {
        var response = await _client
            .GetLatestHourAllStationsAsync(AirTemperatureHourlyParameter, cancellationToken)
            .ConfigureAwait(false);

        var readings = new List<TemperatureReading>();
        foreach (var station in response.Station)
        {
            // Skip any placeholders or mmissing values
            var latest = station.Value is { Count: > 0 } values ? values[^1] : null;
            if (latest is null ||
                !double.TryParse(latest.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var celsius))
            {
                continue;
            }

            readings.Add(new TemperatureReading(
                station.Name ?? station.Key ?? "unknown",
                celsius,
                DateTimeOffset.FromUnixTimeMilliseconds(latest.Date)));
        }

        if (readings.Count == 0)
            throw new SmhiException("SMHI returned no usable temperature readings for the last hour.");

        return new AverageTemperature(
            AverageCelsius: Math.Round(readings.Average(r => r.Celsius), 2),
            StationCount: readings.Count,
            AsOf: readings.Max(r => r.Timestamp));
    }
}
