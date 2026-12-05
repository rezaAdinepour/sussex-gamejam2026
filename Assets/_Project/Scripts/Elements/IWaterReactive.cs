using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>Information about a water blob hitting something.</summary>
    public readonly struct WaterHit
    {
        public readonly Vector2 Point;
        public readonly Vector2 Direction;
        public readonly GameObject Source;

        public WaterHit(Vector2 point, Vector2 direction, GameObject source)
        {
            Point = point;
            Direction = direction;
            Source = source;
        }
    }

    /// <summary>
    /// Anything that reacts to Nim's Water power: seed pods, basins, flames...
    /// Implement on a component that sits on (or above) the collider the blob hits.
    /// </summary>
    public interface IWaterReactive
    {
        void OnWatered(WaterHit hit);
    }
}
