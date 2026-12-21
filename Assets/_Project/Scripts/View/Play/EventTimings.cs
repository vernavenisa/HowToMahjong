using System;
using Mahjong.Model;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class EventTimings
    {
        private const int KongSize = 4;

        [Header("Calls")]
        [SerializeField] private CallTiming _chow = new CallTiming(0.55f, 0.45f, 0.75f);
        [SerializeField] private CallTiming _pung = new CallTiming(0.55f, 0.45f, 0.75f);
        [SerializeField] private CallTiming _kong = new CallTiming(0.6f, 0.5f, 0.9f);
        [SerializeField] private CallTiming _flower = new CallTiming(0.15f, 0.3f, 0.2f);
        [SerializeField] private CallTiming _win = new CallTiming(0.7f, 0.5f, 0.9f);
        [SerializeField, Range(0, 1), Tooltip("Shortens the pauses for your own calls.")] private float _ownCallScale = 0.4f;

        [Header("Ordinary moves")]
        [SerializeField, Min(0)] private float _tileMove = 0.28f;
        [SerializeField, Min(0)] private float _afterDeal = 0f;
        [SerializeField, Min(0)] private float _afterDraw = 0f;
        [SerializeField, Min(0)] private float _afterDiscard = 0.05f;

        public EventBeats For(GameEvent gameEvent, bool isOwn)
        {
            switch (gameEvent)
            {
                case MeldMadeEvent made: return Call(TimingOf(made.Meld), isOwn);
                case KongDeclaredEvent _: return AnnounceOnly(Call(_kong, isOwn));
                case MeldUpgradedEvent _: return WithoutAnnouncement(Call(_kong, isOwn));
                case BonusRevealedEvent _: return Call(_flower, isOwn);
                case HandWonEvent _: return _win.Beats;
                case TilesDealtEvent _: return new EventBeats(0, _tileMove, _afterDeal);
                case TileDrawnEvent _: return new EventBeats(0, _tileMove, _afterDraw);
                case TileDiscardedEvent _: return new EventBeats(0, _tileMove, _afterDiscard);
                default: return default;
            }
        }

        private CallTiming TimingOf(Meld meld)
        {
            if (meld.Type == MeldType.Sequence) return _chow;
            return meld.Size == KongSize ? _kong : _pung;
        }

        private EventBeats Call(CallTiming timing, bool isOwn) => isOwn ? timing.Beats.Scaled(_ownCallScale, 1) : timing.Beats;

        private static EventBeats AnnounceOnly(EventBeats beats) => new EventBeats(beats.Announce, 0, 0);

        private static EventBeats WithoutAnnouncement(EventBeats beats) => new EventBeats(0, beats.Move, beats.Hold);
    }
}
