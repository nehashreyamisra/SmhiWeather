using SmhiWeather.Client.Dtos;
using SmhiWeather.Core;
using SmhiWeather.Core.Services;
using Xunit;

namespace SmhiWeather.Tests;

public class StationResolverTests
{
    [Fact]
    public async Task Matches_city_case_insensitively()
    {
        var resolver = new StationResolver(WithStations(
            new StationSummaryDto { Id = 1, Name = "Lund", Active = true },
            new StationSummaryDto { Id = 2, Name = "Malmö", Active = true }));

        var station = await resolver.ResolveAsync(23, "lund");

        Assert.Equal(1, station.Id);
    }

    [Fact]
    public async Task Prefers_active_station_over_inactive_match()
    {
        var resolver = new StationResolver(WithStations(
            new StationSummaryDto { Id = 1, Name = "Lund", Active = false },
            new StationSummaryDto { Id = 2, Name = "Lund", Active = true }));

        var station = await resolver.ResolveAsync(23, "Lund");

        Assert.Equal(2, station.Id);
    }

    [Fact]
    public async Task Throws_CityNotFound_when_no_name_matches()
    {
        var resolver = new StationResolver(WithStations(
            new StationSummaryDto { Id = 1, Name = "Lund", Active = true }));

        var ex = await Assert.ThrowsAsync<CityNotFoundException>(() => resolver.ResolveAsync(23, "Atlantis"));
        Assert.Equal("Atlantis", ex.City);
    }

    [Fact]
    public async Task Throws_CityNotFound_for_blank_city()
    {
        var resolver = new StationResolver(new FakeSmhiClient());

        await Assert.ThrowsAsync<CityNotFoundException>(() => resolver.ResolveAsync(23, "   "));
    }

    [Fact]
    public async Task Prefers_active_startsWith_over_inactive_exact()
    {
        var resolver = new StationResolver(WithStations(
            new StationSummaryDto { Id = 1, Name = "Malmö", Active = false },
            new StationSummaryDto { Id = 2, Name = "Malmö A", Active = true }));

        var station = await resolver.ResolveAsync(23, "Malmö");

        Assert.Equal(2, station.Id);
    }

    [Fact]
    public async Task Matches_ascii_input_to_diacritics_station_name()
    {
        var resolver = new StationResolver(WithStations(
            new StationSummaryDto { Id = 1, Name = "Malmö A", Active = true }));

        var station = await resolver.ResolveAsync(23, "malmo");

        Assert.Equal(1, station.Id);
    }

    [Fact]
    public async Task Matches_goteborg_without_diacritics()
    {
        var resolver = new StationResolver(WithStations(
            new StationSummaryDto { Id = 1, Name = "Göteborg", Active = false },
            new StationSummaryDto { Id = 2, Name = "Göteborg A", Active = true }));

        var station = await resolver.ResolveAsync(23, "goteborg");

        Assert.Equal(2, station.Id);
    }

    private static FakeSmhiClient WithStations(params StationSummaryDto[] stations) =>
        new() { Stations = new StationListResponse { Station = stations } };
}
