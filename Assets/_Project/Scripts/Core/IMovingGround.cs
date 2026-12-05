using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>
    /// Ground that moves (platforms, lifts, floating stones). The player controller
    /// adds this velocity so Nim rides along instead of sliding off.
    /// </summary>
    public interface IMovingGround
    {
        Vector2 Velocity { get; }
    }
}
