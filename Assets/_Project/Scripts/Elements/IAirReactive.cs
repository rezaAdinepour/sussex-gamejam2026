using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>Information about an Air gust hitting something.</summary>
    public readonly struct AirHit
    {
        public readonly Vector2 Origin;
        /// <summary>Direction the gust blows (normalised).</summary>
        public readonly Vector2 Direction;
        public readonly GameObject Source;

        public AirHit(Vector2 origin, Vector2 direction, GameObject source)
        {
            Origin = origin;
            Direction = direction;
            Source = source;
        }
    }

    /// <summary>
    /// Anything that reacts to Nim's Air gust: windmills, flames (blown out), chimes, leaf piles...
    /// Implement on a component that sits on (or above) a collider inside the gust area.
    /// </summary>
    public interface IAirReactive
    {
        void OnGusted(AirHit hit);
    }
}
