using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    public static class HongKongPatterns
    {
        public const string AllSequences = "hk.all-sequences";
        public const string ConcealedHand = "hk.concealed-hand";
        public const string SelfDraw = "hk.self-draw";
        public const string SeatWind = "hk.seat-wind";
        public const string RoundWind = "hk.round-wind";
        public const string DragonSet = "hk.dragon-set";
        public const string NoBonus = "hk.no-bonus";
        public const string OwnFlower = "hk.own-flower";
        public const string OwnSeason = "hk.own-season";
        public const string LastTile = "hk.last-tile";
        public const string RobbingKong = "hk.robbing-kong";
        public const string KongReplacement = "hk.kong-replacement";
        public const string AllFlowers = "hk.all-flowers";
        public const string AllSeasons = "hk.all-seasons";
        public const string AllTriplets = "hk.all-triplets";
        public const string MixedOneSuit = "hk.mixed-one-suit";
        public const string MixedTerminals = "hk.mixed-terminals";
        public const string SevenPairs = "hk.seven-pairs";
        public const string SmallDragons = "hk.small-dragons";
        public const string SmallWinds = "hk.small-winds";
        public const string AllOneSuit = "hk.all-one-suit";
        public const string GreatDragons = "hk.great-dragons";
        public const string FourConcealedTriplets = "hk.four-concealed-triplets";
        public const string DoubleKongReplacement = "hk.double-kong-replacement";
        public const string AllHonors = "hk.all-honors";
        public const string AllTerminals = "hk.all-terminals";
        public const string NineGates = "hk.nine-gates";
        public const string GreatWinds = "hk.great-winds";
        public const string FourKongs = "hk.four-kongs";
        public const string ThirteenOrphans = "hk.thirteen-orphans";
        public const string HeavenlyHand = "hk.heavenly-hand";
        public const string EarthlyHand = "hk.earthly-hand";

        private const int WindKinds = 4;
        private const int DragonKinds = 3;
        private const int BonusPerCategory = 4;
        private const int DoubleKongStreak = 2;

        internal static readonly IReadOnlyList<PatternDefinition> Definitions = new[]
        {
            PatternDefinition.Limit(HeavenlyHand, (_, context) => context.IsHeavenly),
            PatternDefinition.Limit(EarthlyHand, (_, context) => context.IsEarthly),
            PatternDefinition.Limit(ThirteenOrphans, (reading, _) => reading.Form == HandForm.ThirteenOrphans),
            PatternDefinition.Limit(GreatWinds, (reading, _) => CountGroups(reading, TileCategory.Wind) == WindKinds),
            PatternDefinition.Limit(FourKongs, (reading, _) => IsFourKongs(reading)),
            PatternDefinition.Limit(NineGates, (reading, _) => IsNineGates(reading)),
            PatternDefinition.Limit(AllHonors, (reading, _) => reading.Kinds.All(kind => kind.IsHonor)),
            PatternDefinition.Limit(AllTerminals, (reading, _) => reading.Kinds.All(kind => kind.IsTerminal)),

            PatternDefinition.Scoring(DoubleKongReplacement, 8, (_, context) => context.KongStreak >= DoubleKongStreak, KongReplacement, SelfDraw),
            PatternDefinition.Scoring(FourConcealedTriplets, 8, IsFourConcealedTriplets, AllTriplets, ConcealedHand),
            PatternDefinition.Scoring(GreatDragons, 8, (reading, _) => CountGroups(reading, TileCategory.Dragon) == DragonKinds, DragonSet),
            PatternDefinition.Scoring(AllOneSuit, 7, (reading, _) => IsOneSuit(reading) && !HasHonors(reading)),
            PatternDefinition.Scoring(SmallWinds, 6, (reading, _) => IsSmall(reading, TileCategory.Wind, WindKinds), SeatWind, RoundWind),
            PatternDefinition.Scoring(SmallDragons, 5, (reading, _) => IsSmall(reading, TileCategory.Dragon, DragonKinds), DragonSet),
            PatternDefinition.Scoring(SevenPairs, 4, (reading, _) => reading.Form == HandForm.SevenPairs, ConcealedHand),
            PatternDefinition.Scoring(MixedTerminals, 4, (reading, _) => IsMixedTerminals(reading), AllTriplets),
            PatternDefinition.Scoring(MixedOneSuit, 3, (reading, _) => IsOneSuit(reading) && HasHonors(reading)),
            PatternDefinition.Scoring(AllTriplets, 3, (reading, _) => IsAll(reading, MeldType.Group)),
            PatternDefinition.Scoring(AllFlowers, 2, (_, context) => HasAllBonus(context, TileCategory.Flower), OwnFlower),
            PatternDefinition.Scoring(AllSeasons, 2, (_, context) => HasAllBonus(context, TileCategory.Season), OwnSeason),
            PatternDefinition.Scoring(AllSequences, 1, (reading, _) => IsAll(reading, MeldType.Sequence)),
            PatternDefinition.Scoring(ConcealedHand, 1, (reading, _) => IsConcealed(reading)),
            PatternDefinition.Scoring(SelfDraw, 1, (_, context) => context.IsSelfDraw),
            PatternDefinition.Scoring(KongReplacement, 1, (_, context) => context.KongStreak > 0),
            PatternDefinition.Scoring(RobbingKong, 1, (_, context) => context.IsRobbingKong),
            PatternDefinition.Scoring(LastTile, 1, (_, context) => context.IsLastTile),
            PatternDefinition.Scoring(SeatWind, 1, (reading, context) => HasWindGroup(reading, context.SeatWind)),
            PatternDefinition.Scoring(RoundWind, 1, (reading, context) => HasWindGroup(reading, context.RoundWind)),
            PatternDefinition.PerMatch(DragonSet, 1, reading => CountGroups(reading, TileCategory.Dragon)),
            PatternDefinition.Scoring(NoBonus, 1, (_, context) => context.BonusTilesInPlay && context.Bonus.Count == 0),
            PatternDefinition.Scoring(OwnFlower, 1, (_, context) => HasOwnBonus(context, TileCategory.Flower)),
            PatternDefinition.Scoring(OwnSeason, 1, (_, context) => HasOwnBonus(context, TileCategory.Season))
        };

        public static IReadOnlyList<string> AllIds { get; } = Definitions.Select(definition => definition.Id).ToArray();

        public static int FaanOf(string id) => Find(id).Faan;

        // A limit pattern is worth the most faan the options allow.
        public static bool IsLimit(string id) => Find(id).IsLimit;

        // Patterns that are not counted again when this one is scored.
        public static IReadOnlyList<string> IncludedIn(string id) => Find(id).Includes;

        private static PatternDefinition Find(string id) => Definitions.Single(definition => definition.Id == id);

        private static bool IsAll(HandReading reading, MeldType type) =>
            reading.Form == HandForm.Standard && reading.Sets.All(set => set.Type == type);

        private static bool IsConcealed(HandReading reading) => reading.Sets.All(set => !set.IsExposed);

        private static bool HasHonors(HandReading reading) => reading.Kinds.Any(kind => kind.IsHonor);

        private static bool IsOneSuit(HandReading reading) =>
            reading.Kinds.Where(kind => kind.IsSuited).Select(kind => kind.Category).Distinct().Count() == 1;

        private static int CountGroups(HandReading reading, TileCategory category) =>
            reading.Sets.Count(set => set.Type == MeldType.Group && set.Kind.Category == category);

        private static bool IsSmall(HandReading reading, TileCategory category, int kinds) =>
            CountGroups(reading, category) == kinds - 1 && reading.Pair?.Category == category;

        private static bool HasWindGroup(HandReading reading, Wind wind) =>
            reading.Sets.Any(set => set.Type == MeldType.Group && set.Kind == new TileKind(TileCategory.Wind, (int)wind));

        private static bool IsMixedTerminals(HandReading reading) =>
            IsAll(reading, MeldType.Group)
            && HasHonors(reading)
            && reading.Kinds.Any(kind => kind.IsTerminal)
            && reading.Kinds.All(kind => kind.IsTerminal || kind.IsHonor);

        private static bool IsFourConcealedTriplets(HandReading reading, HongKongWinContext context) =>
            IsAll(reading, MeldType.Group)
            && IsConcealed(reading)
            && (context.IsSelfDraw || reading.Pair == context.WinningKind);

        private static bool IsFourKongs(HandReading reading) =>
            reading.Form == HandForm.Standard && reading.Sets.All(set => set.Size == HongKongHandEvaluator.KongSize);

        private static bool IsNineGates(HandReading reading)
        {
            if (reading.Form != HandForm.Standard || !IsConcealed(reading) || !IsOneSuit(reading) || HasHonors(reading)) return false;
            if (reading.Sets.Any(set => set.Size != HongKongHandEvaluator.SetSize)) return false;

            return Enumerable.Range(TileKind.LowestSuitedRank, TileKind.HighestSuitedRank).All(rank =>
            {
                var isEnd = rank == TileKind.LowestSuitedRank || rank == TileKind.HighestSuitedRank;
                return reading.Kinds.Count(kind => kind.Rank == rank) >= (isEnd ? HongKongHandEvaluator.SetSize : 1);
            });
        }

        private static bool HasAllBonus(HongKongWinContext context, TileCategory category) =>
            context.Bonus.Count(kind => kind.Category == category) == BonusPerCategory;

        private static bool HasOwnBonus(HongKongWinContext context, TileCategory category) =>
            context.Bonus.Contains(new TileKind(category, (int)context.SeatWind));
    }
}
