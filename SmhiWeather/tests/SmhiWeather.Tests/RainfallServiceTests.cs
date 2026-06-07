using SmhiWeather.Client.Dtos;
using SmhiWeather.Core;
using SmhiWeather.Core.Services;
using Xunit;

namespace SmhiWeather.Tests;

public class RainfallServiceTests
{
    [Fact]
    public async Task Sums_monthly_values_for_case_insensitive_city_match()
    {
        var client = new FakeSmhiClient
        {
            Stations = new StationListResponse
            {
                Station =
                [
                    new StationSummaryDto { Id = 1, Name = "Lund", Active = true },
                    new StationSummaryDto { Id = 2, Name = "Malmö", Active = true },
                ],
            },
            SingleStation = new SingleStationResponse
            {
                Station = new StationInfoDto { Name = "Lund" },
                Value =
                [
                    new ValueDto { From = 1_000, To = 2_000, Value = "30.0" },
                    new ValueDto { From = 3_000, To = 4_000, Value = "12.5" },
                ],
            },
        };
        var service = new RainfallService(client, new StationResolver(client));

        var result = await service.GetCityTotalLastMonthsAsync("lund");

        Assert.Equal("Lund", result.StationName);
        Assert.Equal(42.5, result.Millimeters);
        Assert.Equal(2, result.MonthCount);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1_000), result.From);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(4_000), result.To);
    }

    [Fact]
    public async Task Throws_CityNotFound_when_no_station_matches()
    {
        var client = new FakeSmhiClient
        {
            Stations = new StationListResponse
            {
                Station = [new StationSummaryDto { Id = 1, Name = "Lund", Active = true }],
            },
        };
        var service = new RainfallService(client, new StationResolver(client));

        var ex = await Assert.ThrowsAsync<CityNotFoundException>(
            () => service.GetCityTotalLastMonthsAsync("Atlantis"));
        Assert.Equal("Atlantis", ex.City);
    }

    [Fact]
    public async Task Throws_CityNotFound_when_matched_station_has_no_data()
    {
        var client = new FakeSmhiClient
        {
            Stations = new StationListResponse
            {
                Station = [new StationSummaryDto { Id = 1, Name = "Lund", Active = true }],
            },
            SingleStation = null, // SMHI 404 -> client returns null
        };
        var service = new RainfallService(client, new StationResolver(client));

        await Assert.ThrowsAsync<CityNotFoundException>(() => service.GetCityTotalLastMonthsAsync("Lund"));
    }
}
