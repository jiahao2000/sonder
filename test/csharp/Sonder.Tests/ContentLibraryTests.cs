using Sonder.Content;
using Xunit;

namespace Sonder.Tests;

public sealed class ContentLibraryTests
{
    [Fact]
    public void LoadsThreeStrangersAndOneConnection()
    {
        var library = ContentLibrary.LoadFromFiles(
            "data/content/strangers.json",
            "data/content/connections.json");

        Assert.Equal(3, library.Strangers.Count);
        Assert.True(library.Strangers.ContainsKey("old_man"));
        Assert.True(library.Strangers.ContainsKey("art_student"));
        Assert.True(library.Strangers.ContainsKey("clerk"));
        Assert.True(library.Connections.ContainsKey("oranges"));
    }

    [Fact]
    public void FiltersStrangersBySceneId()
    {
        var library = ContentLibrary.LoadFromFiles(
            "data/content/strangers.json",
            "data/content/connections.json");

        var subway = library.StrangersInScene("subway_car").Select(s => s.Id).ToArray();
        Assert.Contains("old_man", subway);
        Assert.Contains("art_student", subway);
        Assert.DoesNotContain("clerk", subway);
    }
}
