using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Visuals
{
    /// <summary>
    /// A friendly little local (frog, mole, salamander, bird...) who hops about, turns to look at Nim,
    /// and chats when Nim comes close: a hint first, then small talk. Pure charm, no combat.
    /// Setup: a child Visual with the SpriteRenderer (drawn facing right) and a SpeechBubble following this object.
    /// </summary>
    public class Critter : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private SpeechBubble _bubble;
        [TextArea] [SerializeField] private string[] _lines = { "Hello!" };
        [SerializeField] private float _talkRadius = 2.6f;
        [SerializeField] private float _talkEvery = 6f;
        [SerializeField] private Vector2 _hopInterval = new Vector2(1.5f, 4f);
        [SerializeField] private float _hopHeight = 0.25f;

        private Transform _player;
        private int _next;
        private float _talkTimer, _hopTimer, _hopT = 1f;
        private bool _wasNear;
        private Vector3 _visualBase;

        private void Start()
        {
            PlayerController p = FindFirstObjectByType<PlayerController>();
            if (p != null) _player = p.transform;
            if (_renderer != null) _visualBase = _renderer.transform.localPosition;
            _hopTimer = Random.Range(_hopInterval.x, _hopInterval.y);
        }

        private void Update()
        {
            Hop();
            if (_player == null || _lines == null || _lines.Length == 0) return;

            Vector2 toPlayer = _player.position - transform.position;
            bool near = toPlayer.sqrMagnitude < _talkRadius * _talkRadius;
            if (near && _renderer != null) _renderer.flipX = toPlayer.x < 0f;

            if (near)
            {
                _talkTimer -= Time.deltaTime;
                if (!_wasNear || _talkTimer <= 0f)
                {
                    if (_bubble != null) _bubble.Say(_lines[_next], 3f);
                    _next = (_next + 1) % _lines.Length;
                    _talkTimer = _talkEvery;
                    _hopT = 0f; // excited little hop when talking
                }
            }
            _wasNear = near;
        }

        private void Hop()
        {
            if (_renderer == null) return;
            _hopTimer -= Time.deltaTime;
            if (_hopTimer <= 0f)
            {
                _hopTimer = Random.Range(_hopInterval.x, _hopInterval.y);
                _hopT = 0f;
            }
            if (_hopT < 1f)
            {
                _hopT = Mathf.Min(1f, _hopT + Time.deltaTime * 3f);
                float y = Mathf.Sin(_hopT * Mathf.PI) * _hopHeight;
                // Squash on the way up and on landing, like Nim.
                float s = 1f + Mathf.Sin(_hopT * Mathf.PI * 2f) * 0.12f;
                _renderer.transform.localPosition = _visualBase + Vector3.up * y;
                _renderer.transform.localScale = new Vector3(2f - s, s, 1f);
            }
        }
    }
}
