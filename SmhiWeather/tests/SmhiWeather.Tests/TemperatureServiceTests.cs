using SmhiWeather.Client;
using SmhiWeather.Client.Dtos;
using SmhiWeather.Core;
using SmhiWeather.Core.Services;
using Xunit;

namespace SmhiWeather.Tests;

public class TemperatureServiceTests
{
    [Fact]
    public async Task Averages_valid_readings_and_ignores_unusable_ones()
    {
        var client = new FakeSmhiClient
        {
            StationSet = new StationSetResponse
            {
                Station =
                [
                    Station("A", 1_000, "10.0"),
                    Station("B", 2_000, "20.0"),
                    Station("C", 3_000, null),
                    new StationValuesDto { Name = "D", Value = null },
                ],
            },
        };
        var service = new TemperatureService(client, new StationResolver(client));

        var result = await service.GetSwedenAverageLastHourAsync();

        Assert.Equal(15.0, result.AverageCelsius);
        Assert.Equal(2, result.StationCount);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(2_000), result.AsOf);
    }

    [Fact]
    public async Task Throws_when_no_usable_readings()
    {
        var client = new FakeSmhiClient();
        var service = new TemperatureService(client, new StationResolver(client));

        await Assert.ThrowsAsync<SmhiException>(() => service.GetSwedenAverageLastHourAsync());
    }

    [Fact]
    public async Task City_temperature_returns_reading_for_matched_station()
    {
        var client = new FakeSmhiClient
        {
            Stations = new StationListResponse
            {
                Station = [new StationSummaryDto { Id = 1, Name = "Lund", Active = true }],
            },
            SingleStationHour = new SingleStationResponse
            {
                Station = new StationInfoDto { Name = "Lund" },
                Value = [new ValueDto { Date = 5_000, Value = "18.3" }],
            },
        };
        var service = new TemperatureService(client, new StationResolver(client));

        var result = await service.GetCityTemperatureLastHourAsync("lund");

        Assert.Equal("Lund", result.StationName);
        Assert.Equal(18.3, result.Celsius);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(5_000), result.Timestamp);
    }

    [Fact]
    public async Task City_temperature_throws_when_no_station_matches()
    {
        var client = new FakeSmhiClient
        {
            Stations = new StationListResponse
            {
                Station = [new StationSummaryDto { Id = 1, Name = "Lund", Active = true }],
            },
        };
        var service = new TemperatureService(client, new StationResolver(client));

        await Assert.ThrowsAsync<CityNotFoundException>(() => service.GetCityTemperatureLastHourAsync("Atlantis"));
    }

    [Fact]
    public async Task City_temperature_throws_when_station_has_no_data()
    {
        var client = new FakeSmhiClient
        {
            Stations = new StationListResponse
            {
                Station = [new StationSummaryDto { Id = 1, Name = "Lund", Active = true }],
            },
            SingleStationHour = null,
        };
        var service = new TemperatureService(client, new StationResolver(client));

        await Assert.ThrowsAsync<CityNotFoundException>(() => service.GetCityTemperatureLastHourAsync("Lund"));
    }

    private static StationValuesDto Station(string name, long date, string? value) => new()
    {
        Name = name,
        Value = [new ValueDto { Date = date, Value = value }],
    };
}
