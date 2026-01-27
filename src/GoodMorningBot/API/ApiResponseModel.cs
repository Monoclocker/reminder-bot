using System.Text.Json.Serialization;

namespace GoodMorningBot.API;

public sealed class ApiResponseModel
{
    [JsonPropertyName("hits")]
    public IEnumerable<ImageResponse> Images { get; init; }
}