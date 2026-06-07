using System.Text.Json.Serialization;

namespace SmhiWeather.Client.Dtos;

public sealed class StationListResponse
{
    [JsonPropertyName("station")] public IReadOnlyList<StationSummaryDto> Station { get; init; } = [];
}

public sealed class StationSummaryDto
{
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("active")] public bool Active { get; init; }
}
