using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>Information about a fire spark hitting something.</summary>
    public readonly struct FireHit
    {
        public readonly Vector2 Point;
        public readonly Vector2 Direction;
        public readonly GameObject Source;

        public FireHit(Vector2 point, Vector2 direction, GameObject source)
        {
            Point = point;
            Direction = direction;
            Source = source;
        }
    }

    /// <summary>
    /// Anything that reacts to Nim's Fire power: braziers, torches, thorn vines, ice...
    /// Implement on a component that sits on (or above) the collider the spark hits.
    /// </summary>
    public interface IFireReactive
    {
        void OnIgnited(FireHit hit);
    }
}
