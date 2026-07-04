using Sonder.Core;
using Xunit;

namespace Sonder.Tests;

public sealed class GraphMatchTests
{
    [Fact]
    public void EdgesMatchTreatsEdgesAsUndirected()
    {
        Assert.True(GraphMatch.EdgesMatch(
            new[] { ("b", "a") },
            new[] { ("a", "b") }));
    }

    [Fact]
    public void EdgesMatchRequiresTheSameSet()
    {
        Assert.False(GraphMatch.EdgesMatch(
            new[] { ("a", "b") },
            new[] { ("a", "b"), ("b", "c") }));
    }

    [Fact]
    public void EdgesMatchIgnoresEdgeOrder()
    {
        Assert.True(GraphMatch.EdgesMatch(
            new[] { ("b", "c"), ("a", "b") },
            new[] { ("a", "b"), ("b", "c") }));
    }
}
