using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>Information about an Earth stomp shockwave.</summary>
    public readonly struct EarthHit
    {
        /// <summary>Where Nim's feet hit the ground.</summary>
        public readonly Vector2 ImpactPoint;
        public readonly GameObject Source;

        public EarthHit(Vector2 impactPoint, GameObject source)
        {
            ImpactPoint = impactPoint;
            Source = source;
        }
    }

    /// <summary>
    /// Anything that reacts to Nim's Earth stomp shockwave: cracked blocks, loose rocks, bells...
    /// Implement on a component that sits on (or above) a collider inside the shockwave area.
    /// </summary>
    public interface IEarthReactive
    {
        void OnStomped(EarthHit hit);
    }
}
