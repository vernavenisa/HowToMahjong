namespace Mahjong.Model.HongKong
{
    public static class HongKongRules
    {
        public const string Id = "hong-kong";
        public const int SeatCount = 4;
        public const int HandSize = 13;

        public static RuleSet Create(HongKongOptions options)
        {
            var judge = new WinJudge(options);
            var allowsSeveralWinners = options.MultipleWinners == MultipleWinners.AllPaid;
            var flow = new TurnFlow(
                new ITurnActionRule[] { new WinTurnAction(judge), new KongTurnAction() },
                new IClaimRule[] { new WinClaim(judge, allowsSeveralWinners), new GroupClaim(), new ChowClaim() },
                new SingleWinHandEnd(),
                IsBonus);

            return new RuleSet(Id, SeatCount, TileSets.HongKong(options.UseBonusTiles),
                () => new DealPhase(HandSize, _ => new BonusReplacementPhase(IsBonus, flow)),
                new HongKongMatchRule(options));
        }

        private static bool IsBonus(TileKind kind) =>
            kind.Category == TileCategory.Flower || kind.Category == TileCategory.Season;
    }
}
