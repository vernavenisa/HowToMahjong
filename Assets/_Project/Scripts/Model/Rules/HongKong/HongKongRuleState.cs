namespace Mahjong.Model.HongKong
{
    internal sealed class HongKongRuleState : IRuleState
    {
        private int _streak;
        private int _discardCount;

        public object ViewFor(int seat) => null;

        public void RecordKong(HandState state)
        {
            _streak = KongStreak(state) + 1;
            _discardCount = state.DiscardCount;
        }

        public int KongStreak(HandState state) => _discardCount == state.DiscardCount ? _streak : 0;
    }
}
