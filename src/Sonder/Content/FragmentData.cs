using System.Text.Json.Serialization;

namespace Sonder.Content;

public sealed record FragmentData(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("asset_path")] string AssetPath = "");
