using System.Globalization;
using SmhiWeather.Client;
using SmhiWeather.Client.Dtos;
using SmhiWeather.Core.Models;

namespace SmhiWeather.Core.Services;

public sealed class RainfallService
{
    /// SMHI Parameter 23: monthly sum of precipitation
    private const int MonthlyPrecipitationParameter = 23;

    private readonly ISmhiClient _client;
    private readonly StationResolver _stationResolver;

    public RainfallService(ISmhiClient client, StationResolver stationResolver)
    {
        _client = client;
        _stationResolver = stationResolver;
    }

    public async Task<RainfallTotal> GetCityTotalLastMonthsAsync(string city, CancellationToken cancellationToken = default)
    {
        var station = await _stationResolver
            .ResolveAsync(MonthlyPrecipitationParameter, city, cancellationToken)
            .ConfigureAwait(false);

        var data = await _client
            .GetLatestMonthsForStationAsync(MonthlyPrecipitationParameter, station.Id, cancellationToken)
            .ConfigureAwait(false);

        var monthly = ParseMonthlyValues(data?.Value);
        if (monthly.Count == 0)
        {
            var stationName = data?.Station?.Name ?? station.Name ?? "unknown";
            throw new CityNotFoundException(
                city,
                $"Station '{stationName}' (city '{city}') has no precipitation data for the last months.");
        }

        return new RainfallTotal(
            City: city,
            StationName: data?.Station?.Name ?? station.Name ?? city,
            Millimeters: Math.Round(monthly.Sum(m => m.Millimeters), 1),
            From: monthly.Min(m => m.From),
            To: monthly.Max(m => m.To),
            MonthCount: monthly.Count);
    }

    /// Parses monthly precipitation entries
    private static List<(double Millimeters, DateTimeOffset From, DateTimeOffset To)> ParseMonthlyValues(IReadOnlyList<ValueDto>? values)
    {
        var result = new List<(double, DateTimeOffset, DateTimeOffset)>();
        if (values is null)
            return result;

        foreach (var v in values)
        {
            if (double.TryParse(v.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var mm))
            {
                result.Add((
                    mm,
                    DateTimeOffset.FromUnixTimeMilliseconds(v.From),
                    DateTimeOffset.FromUnixTimeMilliseconds(v.To)));
            }
        }

        return result;
    }
}
