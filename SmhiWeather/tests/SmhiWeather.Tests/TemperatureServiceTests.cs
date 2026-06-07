using SmhiWeather.Client;
using SmhiWeather.Client.Dtos;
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
                    Station("C", 3_000, null),      // missing value -> skip
                    new StationValuesDto { Name = "D", Value = null }, // no series -> skip
                ],
            },
        };
        var service = new TemperatureService(client);

        var result = await service.GetSwedenAverageLastHourAsync();

        Assert.Equal(15.0, result.AverageCelsius);
        Assert.Equal(2, result.StationCount);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(2_000), result.AsOf);
    }

    [Fact]
    public async Task Throws_when_no_usable_readings()
    {
        var service = new TemperatureService(new FakeSmhiClient());

        await Assert.ThrowsAsync<SmhiException>(() => service.GetSwedenAverageLastHourAsync());
    }

    private static StationValuesDto Station(string name, long date, string? value) => new()
    {
        Name = name,
        Value = [new ValueDto { Date = date, Value = value }],
    };
}
