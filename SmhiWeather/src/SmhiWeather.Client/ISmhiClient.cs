using SmhiWeather.Client.Dtos;

namespace SmhiWeather.Client;

/// Boundary abstraction over SMHI Open Data API
public interface ISmhiClient
{
    Task<StationSetResponse> GetLatestHourAllStationsAsync(int parameter, CancellationToken cancellationToken = default);

    Task<StationListResponse> GetStationsAsync(int parameter, CancellationToken cancellationToken = default);

    Task<SingleStationResponse?> GetLatestMonthsForStationAsync(int parameter, int stationId, CancellationToken cancellationToken = default);

    Task<SingleStationResponse?> GetLatestDayForStationAsync(int parameter, int stationId, CancellationToken cancellationToken = default);
}
