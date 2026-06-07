using System.Text.Json.Serialization;

namespace SmhiWeather.Client.Dtos;

public sealed class SingleStationResponse
{
    [JsonPropertyName("value")] public IReadOnlyList<ValueDto>? Value { get; init; }
    [JsonPropertyName("parameter")] public ParameterDto? Parameter { get; init; }
    [JsonPropertyName("station")] public StationInfoDto? Station { get; init; }
    [JsonPropertyName("period")] public PeriodDto? Period { get; init; }
}

public sealed class StationInfoDto
{
    [JsonPropertyName("key")] public string? Key { get; init; }
    [JsonPropertyName("name")] public string? Name { get; init; }
}

public sealed class PeriodDto
{
    [JsonPropertyName("from")] public long From { get; init; }
    [JsonPropertyName("to")] public long To { get; init; }
}
