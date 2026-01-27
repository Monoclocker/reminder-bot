using System.Text.Json.Serialization;

namespace GoodMorningBot.API;

public sealed class ImageResponse
{
    [JsonPropertyName("largeImageURL")]
    public required string Url { get; init; }
}