using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sonder.Content;

public sealed record ConnectionData(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("intersection_text")] string IntersectionText,
    [property: JsonPropertyName("correct_edges")] IReadOnlyList<string[]> CorrectEdges);
