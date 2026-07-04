namespace Sonder.Core;

public sealed class GameProgress
{
    private readonly HashSet<string> _read = new(StringComparer.Ordinal);
    private readonly HashSet<string> _connections = new(StringComparer.Ordinal);

    public IReadOnlyCollection<string> ReadStrangerIds => _read;
    public IReadOnlyCollection<string> UnlockedConnectionIds => _connections;

    public void MarkRead(string strangerId)
    {
        _read.Add(strangerId);
    }

    public bool IsRead(string strangerId)
    {
        return _read.Contains(strangerId);
    }

    public void UnlockConnection(string connectionId)
    {
        _connections.Add(connectionId);
    }

    public bool IsConnectionUnlocked(string connectionId)
    {
        return _connections.Contains(connectionId);
    }
}
