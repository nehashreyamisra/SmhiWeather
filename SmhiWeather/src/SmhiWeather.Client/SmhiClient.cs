using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SmhiWeather.Client.Dtos;

namespace SmhiWeather.Client;

public sealed class SmhiClient : ISmhiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly SmhiOptions _options;

    public SmhiClient(HttpClient http, SmhiOptions options)
    {
        _http = http;
        _options = options;
    }

    public Task<StationSetResponse> GetLatestHourAllStationsAsync(int parameter, CancellationToken cancellationToken = default) =>
        GetRequiredAsync<StationSetResponse>(
            $"version/{_options.ApiVersion}/parameter/{parameter}/station-set/all/period/latest-hour/data.json",
            cancellationToken);

    public Task<StationListResponse> GetStationsAsync(int parameter, CancellationToken cancellationToken = default) =>
        GetRequiredAsync<StationListResponse>(
            $"version/{_options.ApiVersion}/parameter/{parameter}.json",
            cancellationToken);

    public async Task<SingleStationResponse?> GetLatestMonthsForStationAsync(int parameter, int stationId, CancellationToken cancellationToken = default)
    {
        var path = $"version/{_options.ApiVersion}/parameter/{parameter}/station/{stationId}/period/latest-months/data.json";
        return await GetOptionalAsync<SingleStationResponse>(path, cancellationToken).ConfigureAwait(false);
    }

    public async Task<SingleStationResponse?> GetLatestDayForStationAsync(int parameter, int stationId, CancellationToken cancellationToken = default)
    {
        var path = $"version/{_options.ApiVersion}/parameter/{parameter}/station/{stationId}/period/latest-day/data.json";
        return await GetOptionalAsync<SingleStationResponse>(path, cancellationToken).ConfigureAwait(false);
    }

    private async Task<T?> GetOptionalAsync<T>(string path, CancellationToken cancellationToken) where T : class
    {
        using var response = await _http.GetAsync(path, cancellationToken).ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await EnsureSuccessAsync(response, path).ConfigureAwait(false);
        return await DeserializeAsync<T>(response, path, cancellationToken).ConfigureAwait(false);
    }

    private async Task<T> GetRequiredAsync<T>(string path, CancellationToken cancellationToken)
    {
        using var response = await _http.GetAsync(path, cancellationToken).ConfigureAwait(false);
        await EnsureSuccessAsync(response, path).ConfigureAwait(false);
        return await DeserializeAsync<T>(response, path, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<T> DeserializeAsync<T>(HttpResponseMessage response, string path, CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken).ConfigureAwait(false)
                ?? throw new SmhiException($"SMHI returned an empty body for '{path}'.");
        }
        catch (JsonException ex)
        {
            throw new SmhiException($"SMHI returned a response for '{path}' that could not be parsed.", ex);
        }
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, string path)
    {
        if (response.IsSuccessStatusCode)
            return;

        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        throw new SmhiException(
            $"SMHI request '{path}' failed with {(int)response.StatusCode} {response.ReasonPhrase}. {Truncate(body)}");
    }

    private static string Truncate(string value) =>
        value.Length <= 200 ? value : value[..200] + "…";
}
