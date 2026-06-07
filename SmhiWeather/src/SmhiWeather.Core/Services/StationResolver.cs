using System.Globalization;
using System.Text;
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

    /// Resolves free-text city to a station (case-insensitive)
    /// Tries all match levels for active stations first, then falls back to inactive.
    private static StationSummaryDto? Match(IReadOnlyList<StationSummaryDto> stations, string city)
    {
        var query = city.Trim();

        return FirstActive(stations, s => NameEquals(s.Name, query))
            ?? FirstActive(stations, s => NameStartsWith(s.Name, query))
            ?? FirstActive(stations, s => NameContains(s.Name, query))
            ?? FirstInactive(stations, s => NameEquals(s.Name, query))
            ?? FirstInactive(stations, s => NameStartsWith(s.Name, query))
            ?? FirstInactive(stations, s => NameContains(s.Name, query));
    }

    private static StationSummaryDto? FirstActive(IReadOnlyList<StationSummaryDto> stations, Func<StationSummaryDto, bool> predicate)
    {
        foreach (var s in stations)
            if (s.Active && predicate(s))
                return s;
        return null;
    }

    private static StationSummaryDto? FirstInactive(IReadOnlyList<StationSummaryDto> stations, Func<StationSummaryDto, bool> predicate)
    {
        foreach (var s in stations)
            if (!s.Active && predicate(s))
                return s;
        return null;
    }

    private static bool NameEquals(string? name, string query) =>
        name is not null && string.Equals(RemoveDiacritics(name), RemoveDiacritics(query), StringComparison.OrdinalIgnoreCase);

    private static bool NameStartsWith(string? name, string query) =>
        name is not null && RemoveDiacritics(name).StartsWith(RemoveDiacritics(query), StringComparison.OrdinalIgnoreCase);

    private static bool NameContains(string? name, string query) =>
        name is not null && RemoveDiacritics(name).Contains(RemoveDiacritics(query), StringComparison.OrdinalIgnoreCase);

    private static string RemoveDiacritics(string text)
    {
        var normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}
