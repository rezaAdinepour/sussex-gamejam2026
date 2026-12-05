using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>Small null-safe helpers for the "objects shown while on / off" lists used by puzzles.</summary>
    public static class ObjectToggle
    {
        /// <summary>SetActive on every object in the list. Safe with a null list or empty slots.</summary>
        public static void SetAll(GameObject[] objects, bool active)
        {
            if (objects == null) return;
            foreach (GameObject go in objects)
                if (go != null) go.SetActive(active);
        }
    }
}
