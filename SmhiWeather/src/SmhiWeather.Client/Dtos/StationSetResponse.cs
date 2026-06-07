using System.Text.Json.Serialization;

namespace SmhiWeather.Client.Dtos;

public sealed class StationSetResponse
{
    [JsonPropertyName("updated")] public long Updated { get; init; }
    [JsonPropertyName("parameter")] public ParameterDto? Parameter { get; init; }
    [JsonPropertyName("station")] public IReadOnlyList<StationValuesDto> Station { get; init; } = [];
}

public sealed class StationValuesDto
{
    [JsonPropertyName("key")] public string? Key { get; init; }
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("value")] public IReadOnlyList<ValueDto>? Value { get; init; }
}
