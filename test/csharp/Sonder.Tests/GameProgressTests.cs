using Sonder.Core;
using Xunit;

namespace Sonder.Tests;

public sealed class GameProgressTests
{
    [Fact]
    public void MarkReadIsIdempotent()
    {
        var progress = new GameProgress();
        progress.MarkRead("old_man");
        progress.MarkRead("old_man");
        Assert.Single(progress.ReadStrangerIds);
    }

    [Fact]
    public void UnlockConnectionIsIdempotent()
    {
        var progress = new GameProgress();
        progress.UnlockConnection("oranges");
        progress.UnlockConnection("oranges");
        Assert.Single(progress.UnlockedConnectionIds);
    }
}
