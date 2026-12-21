using Mahjong.Model;
using UnityEngine;

namespace Mahjong.View
{
    [CreateAssetMenu(menuName = "Mahjong/Pacing")]
    public sealed class PacingSettings : ScriptableObject
    {
        [Header("Seconds")]
        [SerializeField] private float _move = 0.28f;
        [SerializeField, Tooltip("How long opponents think before acting on their turn.")] private float _think = 0.55f;
        [SerializeField] private float _afterDeal = 0.12f;
        [SerializeField] private float _afterDraw = 0.05f;
        [SerializeField] private float _afterDiscard = 0.3f;
        [SerializeField, Tooltip("Time to notice a chow, pung, kong or flower.")] private float _afterCall = 0.8f;
        [SerializeField] private float _afterWin = 1.4f;

        public float Move => _move;
        public float Think => _think;

        public float PauseAfter(GameEvent gameEvent)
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
