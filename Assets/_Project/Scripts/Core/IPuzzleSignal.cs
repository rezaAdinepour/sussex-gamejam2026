using System;

namespace Cloudfall.Core
{
    /// <summary>
    /// Something a puzzle can be "solved" by: a lit flame, a pressed plate, a full basin,
    /// a spinning windmill, an activated element switch...
    /// <see cref="Cloudfall.Puzzles.PuzzleLock"/> listens to these to open doors and turn on updrafts.
    /// </summary>
    public interface IPuzzleSignal
    {
        bool IsSignalOn { get; }
        event Action SignalChanged;
    }
}
