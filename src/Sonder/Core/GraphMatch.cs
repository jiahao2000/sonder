using System;
using System.Collections.Generic;
using System.Linq;

namespace Sonder.Core;

public static class GraphMatch
{
    public static bool EdgesMatch(IEnumerable<(string A, string B)> playerEdges, IEnumerable<(string A, string B)> correctEdges)
    {
        var player = ToEdgeSet(playerEdges);
        var correct = ToEdgeSet(correctEdges);
        return player.SetEquals(correct);
    }

    public static string EdgeKey(string a, string b)
    {
        return string.CompareOrdinal(a, b) <= 0 ? $"{a}|{b}" : $"{b}|{a}";
    }

    private static HashSet<string> ToEdgeSet(IEnumerable<(string A, string B)> edges)
    {
        return edges.Select(edge => EdgeKey(edge.A, edge.B)).ToHashSet(StringComparer.Ordinal);
    }
}
