namespace Mahjong.AI
{
    public static class AiProfiles
    {
        public static AiProfile Beginner { get; } = new AiProfile(
            countsVisibleTiles: false,
            minimumAwareness: 0.5,
            slipChance: 0.3,
            slipTolerance: 0.6,
            claimEagerness: 1.5,
            planLoyalty: 0,
            valueWeight: 0,
            defenceThreshold: 0.85,
            defenceWeight: 0.5,
            scoreCaution: 0);

        public static AiProfile Casual { get; } = new AiProfile(
            countsVisibleTiles: true,
            minimumAwareness: 1,
            slipChance: 0.12,
            slipTolerance: 0.4,
            claimEagerness: 1,
            planLoyalty: 0.5,
            valueWeight: 0.2,
            defenceThreshold: 0.6,
            defenceWeight: 0.8,
            scoreCaution: 0);

        public static AiProfile Experienced { get; } = new AiProfile(
            countsVisibleTiles: true,
            minimumAwareness: 1,
            slipChance: 0,
            slipTolerance: 0,
            claimEagerness: 1,
            planLoyalty: 0,
            valueWeight: 0.8,
            defenceThreshold: 0.1,
            defenceWeight: 1.5,
            scoreCaution: 0.5);
    }
}
