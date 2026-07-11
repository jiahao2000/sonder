using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sonder.Content;

public sealed record StrangerData(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("display_name")] string DisplayName,
    [property: JsonPropertyName("scene_id")] string SceneId,
    [property: JsonPropertyName("insight_text")] string InsightText,
    [property: JsonPropertyName("fragments")] IReadOnlyList<FragmentData> Fragments,
    [property: JsonPropertyName("correct_edges")] IReadOnlyList<string[]> CorrectEdges);
