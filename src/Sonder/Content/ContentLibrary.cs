using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Sonder.Content;

public sealed class ContentLibrary
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public IReadOnlyDictionary<string, StrangerData> Strangers { get; }
    public IReadOnlyDictionary<string, ConnectionData> Connections { get; }

    private ContentLibrary(
        IReadOnlyDictionary<string, StrangerData> strangers,
        IReadOnlyDictionary<string, ConnectionData> connections)
    {
        Strangers = strangers;
        Connections = connections;
    }

    public static ContentLibrary LoadFromFiles(string strangersPath, string connectionsPath)
    {
        var strangersJson = File.ReadAllText(strangersPath);
        var connectionsJson = File.ReadAllText(connectionsPath);
        var strangers = JsonSerializer.Deserialize<List<StrangerData>>(strangersJson, Options) ?? [];
        var connections = JsonSerializer.Deserialize<List<ConnectionData>>(connectionsJson, Options) ?? [];

        return new ContentLibrary(
            strangers.ToDictionary(s => s.Id, StringComparer.Ordinal),
            connections.ToDictionary(c => c.Id, StringComparer.Ordinal));
    }

    public IReadOnlyList<StrangerData> StrangersInScene(string sceneId)
    {
        return Strangers.Values.Where(s => s.SceneId == sceneId).ToArray();
    }
}
