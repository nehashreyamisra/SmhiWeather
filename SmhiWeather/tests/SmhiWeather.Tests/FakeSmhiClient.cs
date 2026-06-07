using SmhiWeather.Client;
using SmhiWeather.Client.Dtos;

namespace SmhiWeather.Tests;

/// For testing the services
internal sealed class FakeSmhiClient : ISmhiClient
{
    public StationSetResponse StationSet { get; init; } = new();
    public StationListResponse Stations { get; init; } = new();
    public SingleStationResponse? SingleStation { get; init; }
    public SingleStationResponse? SingleStationHour { get; init; }

    public Task<StationSetResponse> GetLatestHourAllStationsAsync(int parameter, CancellationToken cancellationToken = default) =>
        Task.FromResult(StationSet);

    public Task<StationListResponse> GetStationsAsync(int parameter, CancellationToken cancellationToken = default) =>
        Task.FromResult(Stations);

    public Task<SingleStationResponse?> GetLatestMonthsForStationAsync(int parameter, int stationId, CancellationToken cancellationToken = default) =>
        Task.FromResult(SingleStation);

    public Task<SingleStationResponse?> GetLatestDayForStationAsync(int parameter, int stationId, CancellationToken cancellationToken = default) =>
        Task.FromResult(SingleStationHour);
}
