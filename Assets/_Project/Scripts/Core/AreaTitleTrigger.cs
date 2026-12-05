using System;
using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>
    /// Shows a title card ("Power 1 · Water", "Level 2 · The Muddy Climb") the first time Nim
    /// enters an area. AreaTitleUI listens for <see cref="Entered"/> and fades the card in and out.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class AreaTitleTrigger : MonoBehaviour
    {
        public static event Action<string, string> Entered;

        [SerializeField] private string _title = "Level 1";
        [SerializeField] private string _subtitle = "";

        private bool _shown;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Entered = null;

        private void Reset() => GetComponent<Collider2D>().isTrigger = true;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_shown || other.GetComponentInParent<PlayerController>() == null) return;
            _shown = true;
            Entered?.Invoke(_title, _subtitle);
        }
    }
}
