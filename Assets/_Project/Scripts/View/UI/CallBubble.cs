using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    // A speech bubble for what a player calls out.
    public sealed class CallBubble : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField, Min(0.01f)] private float _popSeconds = 0.2f;
        [SerializeField, Tooltip("Size of the bubble as it appears.")]
        private AnimationCurve _pop = new AnimationCurve(new Keyframe(0, 0.5f), new Keyframe(0.6f, 1.15f), new Keyframe(1, 1));

        private float _elapsed;

        internal void Configure(TMP_Text text) => _text = text;

        public void Say(string call)
        {
            _text.text = GameText.Shouted(call);
            _elapsed = 0;
            Pop();
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private void Update()
        {
            if (_elapsed >= _popSeconds) return;

            _elapsed += Time.deltaTime;
            Pop();
        }

        private void Pop() => transform.localScale = Vector3.one * _pop.Evaluate(Mathf.Clamp01(_elapsed / _popSeconds));
    }
}
