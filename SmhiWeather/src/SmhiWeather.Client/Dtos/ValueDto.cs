using System.Text.Json.Serialization;

namespace SmhiWeather.Client.Dtos;

public sealed class ValueDto
{
    [JsonPropertyName("date")] public long Date { get; init; }

    [JsonPropertyName("from")] public long From { get; init; }

    [JsonPropertyName("to")] public long To { get; init; }

    [JsonPropertyName("ref")] public string? Ref { get; init; }

    [JsonPropertyName("value")] public string? Value { get; init; }

    [JsonPropertyName("quality")] public string? Quality { get; init; }
}

public sealed class ParameterDto
{
    [JsonPropertyName("key")] public string? Key { get; init; }
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("unit")] public string? Unit { get; init; }
}
