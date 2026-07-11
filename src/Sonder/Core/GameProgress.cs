using System;
using System.Collections.Generic;
using System.Linq;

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

    public sealed class SaveData
    {
        public string[] ReadStrangers { get; set; } = Array.Empty<string>();
        public string[] UnlockedConnections { get; set; } = Array.Empty<string>();
    }

    public SaveData ToSaveData()
    {
        return new SaveData
        {
            ReadStrangers = _read.ToArray(),
            UnlockedConnections = _connections.ToArray()
        };
    }

    public static GameProgress FromSaveData(SaveData data)
    {
        var progress = new GameProgress();
        foreach (var id in data.ReadStrangers)
        {
            progress.MarkRead(id);
        }
        foreach (var id in data.UnlockedConnections)
        {
            progress.UnlockConnection(id);
        }
        return progress;
    }
}
