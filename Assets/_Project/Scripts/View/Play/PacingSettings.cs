using Mahjong.Model;
using UnityEngine;

namespace Mahjong.View
{
    [CreateAssetMenu(menuName = "Mahjong/Pacing")]
    public sealed class PacingSettings : ScriptableObject
    {
        [SerializeField, Tooltip("Relaxed suits new players. Changes apply right away, even while playing.")]
        private GameSpeed _speed = GameSpeed.Relaxed;
        [SerializeField] private SpeedPreset _relaxed = new SpeedPreset(2.2f, 1.6f);
        [SerializeField] private SpeedPreset _normal = new SpeedPreset(1f, 1f);
        [SerializeField] private SpeedPreset _quick = new SpeedPreset(0.5f, 0.7f);

        [Header("Seconds at normal speed")]
        [SerializeField] private float _move = 0.28f;
        [SerializeField, Tooltip("How long opponents think before acting on their turn.")] private float _think = 0.55f;
        [SerializeField] private float _afterDeal = 0.12f;
        [SerializeField] private float _afterDraw = 0.05f;
        [SerializeField] private float _afterDiscard = 0.3f;
        [SerializeField, Tooltip("Time to notice a chow, pung, kong or flower.")] private float _afterCall = 0.8f;
        [SerializeField] private float _afterWin = 1.4f;

        public float Move => _move * Preset.MoveScale;
        public float Think => _think * Preset.PauseScale;

        private SpeedPreset Preset
        {
            get
            {
                switch (_speed)
                {
                    case GameSpeed.Relaxed: return _relaxed;
                    case GameSpeed.Quick: return _quick;
                    default: return _normal;
                }
            }
        }

        public float PauseAfter(GameEvent gameEvent) => NormalPauseAfter(gameEvent) * Preset.PauseScale;

        private float NormalPauseAfter(GameEvent gameEvent)
        {
            switch (gameEvent)
            {
                case TilesDealtEvent _: return _afterDeal;
                case TileDrawnEvent _: return _afterDraw;
                case TileDiscardedEvent _: return _afterDiscard;
                case BonusRevealedEvent _:
                case MeldMadeEvent _:
                case MeldUpgradedEvent _:
                case KongDeclaredEvent _: return _afterCall;
                case HandWonEvent _: return _afterWin;
                default: return 0;
            }
        }
    }
}
