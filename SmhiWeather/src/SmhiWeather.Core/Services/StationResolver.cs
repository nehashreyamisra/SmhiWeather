using SmhiWeather.Client;
using SmhiWeather.Client.Dtos;

namespace SmhiWeather.Core.Services;

/// Resolves free-text city name to the SMHI station that should serve it
public sealed class StationResolver
{
    private readonly ISmhiClient _client;

    public StationResolver(ISmhiClient client)
    {
        _client = client;
    }

    /// Finds station that best matches "city" parameter among SMHI's stations
    public async Task<StationSummaryDto> ResolveAsync(int parameter, string city, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new CityNotFoundException(string.Empty, "A city name is required.");

        var catalogue = await _client
            .GetStationsAsync(parameter, cancellationToken)
            .ConfigureAwait(false);

        return Match(catalogue.Station, city)
            ?? throw new CityNotFoundException(city);
    }

    /// Resolves free-text city to a station (case-insensitive),
    /// prefers active stations and the most specific name match
    private static StationSummaryDto? Match(IReadOnlyList<StationSummaryDto> stations, string city)
    {
        var query = city.Trim();

        return PreferActive(stations, s => string.Equals(s.Name, query, StringComparison.OrdinalIgnoreCase))
            ?? PreferActive(stations, s => s.Name?.StartsWith(query, StringComparison.OrdinalIgnoreCase) == true)
            ?? PreferActive(stations, s => s.Name?.Contains(query, StringComparison.OrdinalIgnoreCase) == true);
    }

    private static StationSummaryDto? PreferActive(IReadOnlyList<StationSummaryDto> stations, Func<StationSummaryDto, bool> predicate)
    {
        StationSummaryDto? inactiveMatch = null;
        foreach (var station in stations)
        {
            if (!predicate(station))
                continue;

            if (station.Active)
                return station;

            inactiveMatch ??= station;
        }

        return inactiveMatch;
    }
}
