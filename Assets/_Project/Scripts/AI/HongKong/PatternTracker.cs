using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using Mahjong.Model.HongKong;

namespace Mahjong.AI.HongKong
{
    // Works out which scoring patterns a player has, is close to, could still make, or has lost.
    public sealed class PatternTracker
    {
        public const int DefaultCloseWithin = 2;

        private const int SetSize = 3;
        private const int KongSize = 4;
        private const int PairSize = 2;
        private const int BonusPerCategory = 4;

        private static readonly int[] AllKinds = Enumerable.Range(0, TileCounts.KindCount).ToArray();
        private static readonly int[] Winds = KindsWhere(kind => kind.Category == TileCategory.Wind);
        private static readonly int[] Dragons = KindsWhere(kind => kind.Category == TileCategory.Dragon);
        private static readonly int[] Honors = KindsWhere(kind => kind.IsHonor);
        private static readonly int[] Terminals = KindsWhere(kind => kind.IsTerminal);
        private static readonly int[] TerminalsAndHonors = KindsWhere(kind => kind.IsTerminal || kind.IsHonor);

        private readonly HongKongOptions _options;
        private readonly int _closeWithin;
        private readonly HongKongHandEvaluator _evaluator;
        private readonly HongKongScorer _scorer;
        private readonly HandDistance _distance = new HandDistance();

        public PatternTracker(HongKongOptions options, int closeWithin = DefaultCloseWithin)
        {
            _options = options;
            _closeWithin = closeWithin;
            _evaluator = new HongKongHandEvaluator(options.AllowSevenPairs);
            _scorer = new HongKongScorer(options.LimitFaan);
        }

        public HandProgress Track(TrackedHand hand)
        {
            var table = new Table(hand);
            var patterns = HongKongPatterns.AllIds.Where(IsPlayed).Select(id => ProgressOf(id, table)).ToArray();
            var score = ScoreIfComplete(hand);
            return score != null
                ? new HandProgress(patterns.Select(pattern => WhenComplete(pattern, score)).ToArray(), score.Total, true)
                : WithoutDoubleCounting(patterns);
        }

        private bool IsPlayed(string id)
        {
            switch (id)
            {
                case HongKongPatterns.SevenPairs: return _options.AllowSevenPairs;
                case HongKongPatterns.NoBonus:
                case HongKongPatterns.OwnFlower:
                case HongKongPatterns.OwnSeason:
                case HongKongPatterns.AllFlowers:
                case HongKongPatterns.AllSeasons: return _options.UseBonusTiles;
                default: return true;
            }
        }

        private ScoreResult ScoreIfComplete(TrackedHand hand)
        {
            if (hand.Concealed.Count % SetSize != PairSize) return null;

            var context = new HongKongWinContext(
                hand.SeatWind, hand.RoundWind, hand.Drawn ?? hand.Concealed[hand.Concealed.Count - 1], hand.Bonus, _options.UseBonusTiles,
                isSelfDraw: hand.Drawn.HasValue,
                isLastTile: hand.IsLastTile,
                kongStreak: hand.Drawn.HasValue ? hand.KongStreak : 0,
                isHeavenly: hand.Drawn.HasValue && hand.IsOpening && hand.IsDealer);
            return _scorer.Score(_evaluator.GetReadings(hand.Concealed, hand.Melds), context);
        }

        private static PatternProgress WhenComplete(PatternProgress pattern, ScoreResult score)
        {
            var awarded = score.Awarded.FirstOrDefault(scored => scored.Id == pattern.Id);
            if (awarded != null) return new PatternProgress(pattern.Id, PatternStatus.Have, NoteWhenHeld(pattern), awarded.Value, 0, pattern.Kind);
            if (score.Skipped.Any(skipped => skipped.Id == pattern.Id)) return PartOfAnother(pattern);
            return pattern.Status == PatternStatus.Have
                ? new PatternProgress(pattern.Id, PatternStatus.Possible, PatternNote.None, pattern.Faan)
                : pattern;
        }

        private static PatternNote NoteWhenHeld(PatternProgress pattern) =>
            pattern.Status == PatternStatus.Have ? pattern.Note : PatternNote.None;

        private HandProgress WithoutDoubleCounting(IReadOnlyList<PatternProgress> patterns)
        {
            var held = patterns.Where(pattern => pattern.Status == PatternStatus.Have).Select(pattern => pattern.Id).ToArray();
            var limit = held.FirstOrDefault(HongKongPatterns.IsLimit);
            var included = held.SelectMany(HongKongPatterns.IncludedIn).ToList();
            if (held.Contains(HongKongPatterns.GreatDragons)) included.Add(HongKongPatterns.SmallDragons);
            if (limit != null) included.AddRange(held.Where(id => id != limit));

            var counted = patterns
                .Select(pattern => pattern.Status == PatternStatus.Have && included.Contains(pattern.Id) ? PartOfAnother(pattern) : pattern)
                .ToArray();
            var faan = counted.Where(pattern => pattern.Status == PatternStatus.Have).Sum(pattern => pattern.Faan);
            return new HandProgress(counted, Math.Min(faan, _options.LimitFaan), false);
        }

        private static PatternProgress PartOfAnother(PatternProgress pattern) =>
            new PatternProgress(pattern.Id, PatternStatus.Have, PatternNote.PartOfAnother, 0, 0, pattern.Kind);

        private PatternProgress ProgressOf(string id, Table table)
        {
            var hand = table.Hand;
            switch (id)
            {
                case HongKongPatterns.DragonSet: return DragonPungs(table);
                case HongKongPatterns.SeatWind: return WindPung(id, hand.SeatWind, table);
                case HongKongPatterns.RoundWind: return WindPung(id, hand.RoundWind, table);
                case HongKongPatterns.SmallDragons: return Sets(id, Dragons, Dragons.Length - 1, true, table);
                case HongKongPatterns.GreatDragons: return Sets(id, Dragons, Dragons.Length, false, table);
                case HongKongPatterns.SmallWinds: return Sets(id, Winds, Winds.Length - 1, true, table);
                case HongKongPatterns.GreatWinds: return Sets(id, Winds, Winds.Length, false, table);

                case HongKongPatterns.AllSequences:
                    return table.HasGroup ? Lost(id, PatternNote.HasPung) : Whole(id, Away(table, SetShape.Sequences, TileCounts.AllSuits, true));
                case HongKongPatterns.AllTriplets: return AllPungs(id, AllKinds, table);
                case HongKongPatterns.FourConcealedTriplets: return table.HasCalled ? Lost(id, PatternNote.CalledASet) : AllPungs(id, AllKinds, table);
                case HongKongPatterns.MixedTerminals: return MixedTerminals(table);
                case HongKongPatterns.AllHonors: return AllPungs(id, Honors, table);
                case HongKongPatterns.AllTerminals: return AllPungs(id, Terminals, table);
                case HongKongPatterns.FourKongs: return FourKongs(table);
                case HongKongPatterns.MixedOneSuit: return OneSuit(id, table, true);
                case HongKongPatterns.AllOneSuit: return OneSuit(id, table, false);

                case HongKongPatterns.SevenPairs: return Special(id, table, SpecialHands.PairsAway);
                case HongKongPatterns.ThirteenOrphans: return Special(id, table, SpecialHands.OrphansAway);
                case HongKongPatterns.NineGates: return Special(id, table, SpecialHands.GatesAway);

                case HongKongPatterns.ConcealedHand:
                    return table.HasCalled ? Lost(id, PatternNote.CalledASet) : Held(id, PatternNote.LostByCalling);
                case HongKongPatterns.NoBonus:
                    return hand.Bonus.Count > 0 ? Lost(id, PatternNote.DrewFlower) : Held(id, PatternNote.LostByFlower);
                case HongKongPatterns.OwnFlower: return OwnBonus(id, TileCategory.Flower, hand);
                case HongKongPatterns.OwnSeason: return OwnBonus(id, TileCategory.Season, hand);
                case HongKongPatterns.AllFlowers: return AllBonus(id, TileCategory.Flower, hand);
                case HongKongPatterns.AllSeasons: return AllBonus(id, TileCategory.Season, hand);

                case HongKongPatterns.HeavenlyHand: return AtTheStart(id, hand.IsOpening && hand.IsDealer);
                case HongKongPatterns.EarthlyHand: return AtTheStart(id, hand.IsOpening && !hand.IsDealer);
                default: return new PatternProgress(id, PatternStatus.Possible, PatternNote.DependsOnTheWin, FaanOf(id));
            }
        }

        private PatternProgress DragonPungs(Table table)
        {
            var held = Dragons.Count(kind => table.IsMeldedGroup(kind) || table.Counts[kind] >= SetSize);
            return held > 0
                ? new PatternProgress(HongKongPatterns.DragonSet, PatternStatus.Have, PatternNote.None, held * FaanOf(HongKongPatterns.DragonSet))
                : Pung(HongKongPatterns.DragonSet, Dragons, table);
        }

        private PatternProgress WindPung(string id, Wind wind, Table table) =>
            Pung(id, new[] { TileCounts.IndexOf(new TileKind(TileCategory.Wind, (int)wind)) }, table);

        // One pung from the given kinds, naming the kind that is closest.
        private PatternProgress Pung(string id, IReadOnlyList<int> kinds, Table table)
        {
            var only = kinds.Count == 1 ? TileCounts.KindAt(kinds[0]) : (TileKind?)null;
            if (kinds.Any(kind => table.IsMeldedGroup(kind) || table.Counts[kind] >= SetSize)) return Held(id, PatternNote.None, only);
            if (table.OpenSets == 0) return Lost(id, PatternNote.HasOtherSet, only);

            var reachable = kinds.Where(kind => table.Obtainable[kind] >= SetSize).OrderByDescending(kind => table.Counts[kind]).ToArray();
            if (reachable.Length == 0) return Lost(id, PatternNote.TilesGone, only);

            var needed = SetSize - table.Counts[reachable[0]];
            var status = needed == 1 ? PatternStatus.Close : PatternStatus.Possible;
            return new PatternProgress(id, status, PatternNote.KindNeeded, FaanOf(id), needed, TileCounts.KindAt(reachable[0]));
        }

        private PatternProgress Sets(string id, IReadOnlyList<int> kinds, int sets, bool needsPair, Table table)
        {
            var needed = sets - kinds.Count(table.IsMeldedGroup);
            if (needed < 0 || needed > table.OpenSets) return Lost(id, PatternNote.HasOtherSet);

            var open = kinds.Where(kind => !table.IsMeldedGroup(kind));
            var tiles = GroupCosts.TilesNeeded(open, table.Counts, table.Obtainable, needed, needsPair, SetSize);
            return tiles == 0 ? Held(id, PatternNote.None) : Whole(id, tiles);
        }

        private PatternProgress AllPungs(string id, IReadOnlyCollection<int> kinds, Table table)
        {
            if (table.HasChow) return Lost(id, PatternNote.HasChow);
            if (table.MeldKinds.Any(kind => !kinds.Contains(kind))) return Lost(id, PatternNote.HasOtherSet);
            return Whole(id, PungsAway(table, kinds, table.OpenSets, true));
        }

        private PatternProgress FourKongs(Table table)
        {
            const string id = HongKongPatterns.FourKongs;
            if (table.HasChow) return Lost(id, PatternNote.HasChow);

            var pungs = table.Hand.Melds.Where(meld => meld.Size < KongSize).Select(meld => TileCounts.IndexOf(meld.Kind.Value)).ToArray();
            if (pungs.Any(kind => table.Obtainable[kind] == 0)) return Lost(id, PatternNote.TilesGone);

            var upgrades = pungs.Count(kind => table.Counts[kind] == 0);
            return Whole(id, upgrades + GroupCosts.TilesNeeded(AllKinds, table.Counts, table.Obtainable, table.OpenSets, true, KongSize));
        }

        private PatternProgress OneSuit(string id, Table table, bool withHonors)
        {
            var meldSuits = table.MeldKinds.Where(kind => kind < TileCounts.FirstHonor).Aggregate(0, (suits, kind) => suits | SuitOf(kind));
            var hasHonorMeld = table.MeldKinds.Any(kind => kind >= TileCounts.FirstHonor);
            var suitsLeft = Enumerable.Range(0, TileCounts.SuitCount).Select(suit => 1 << suit).Where(suit => (meldSuits & ~suit) == 0).ToArray();
            if (suitsLeft.Length == 0 || (hasHonorMeld && !withHonors)) return Lost(id, PatternNote.HasOtherSet);

            return Whole(id, suitsLeft.Min(suit => withHonors && !hasHonorMeld
                ? AwayWithAnHonor(table, suit)
                : Away(table, SetShape.Any, suit, withHonors)));
        }

        // The hand needs a pung or the pair to be honors, so each kind is tried as both.
        private int AwayWithAnHonor(Table table, int suit)
        {
            var best = HandDistance.Impossible;
            foreach (var honor in Honors)
            {
                best = Math.Min(best, Away(table, SetShape.Any, suit, true, 1 << honor - TileCounts.FirstHonor));
                if (table.Obtainable[honor] < PairSize) continue;

                var counts = table.Counts.Clone();
                var obtainable = table.Obtainable.Clone();
                counts.Remove(honor, counts[honor]);
                obtainable.Remove(honor, obtainable[honor]);
                var sets = _distance.TilesAway(counts, obtainable, table.OpenSets, PlanFor(SetShape.Any, suit, true, 0), false);
                best = Math.Min(best, Math.Max(0, PairSize - table.Counts[honor]) + sets);
            }

            return best;
        }

        private PatternProgress MixedTerminals(Table table)
        {
            const string id = HongKongPatterns.MixedTerminals;
            if (table.HasChow) return Lost(id, PatternNote.HasChow);
            if (table.MeldKinds.Any(kind => !TerminalsAndHonors.Contains(kind))) return Lost(id, PatternNote.HasOtherSet);

            var hasHonor = table.MeldKinds.Any(Honors.Contains);
            var hasTerminal = table.MeldKinds.Any(Terminals.Contains);
            var best = HandDistance.Impossible;
            for (var honorSets = 0; honorSets <= table.OpenSets; honorSets++)
            {
                var terminalSets = table.OpenSets - honorSets;
                foreach (var honorPair in new[] { true, false })
                {
                    if (!hasHonor && honorSets == 0 && !honorPair) continue;
                    if (!hasTerminal && terminalSets == 0 && honorPair) continue;

                    best = Math.Min(best, PungsAway(table, Honors, honorSets, honorPair) + PungsAway(table, Terminals, terminalSets, !honorPair));
                }
            }

            return Whole(id, best);
        }

        private static int PungsAway(Table table, IReadOnlyCollection<int> kinds, int sets, bool needsPair) =>
            GroupCosts.TilesNeeded(kinds, table.Counts, table.Obtainable, sets, needsPair, SetSize);

        private PatternProgress Special(string id, Table table, Func<TileCounts, TileCounts, int> tilesAway)
        {
            if (table.HasCalled) return Lost(id, PatternNote.CalledASet);
            return table.Hand.Melds.Count > 0 ? Lost(id, PatternNote.HasAnySet) : Whole(id, tilesAway(table.Counts, table.Obtainable));
        }

        private PatternProgress OwnBonus(string id, TileCategory category, TrackedHand hand)
        {
            var own = new TileKind(category, (int)hand.SeatWind);
            if (hand.Bonus.Contains(own)) return Held(id, PatternNote.None, own);
            return hand.OthersBonus.Contains(own)
                ? Lost(id, PatternNote.TakenByAnother, own)
                : new PatternProgress(id, PatternStatus.Possible, PatternNote.DrawTheFlower, FaanOf(id), 1, own);
        }

        private PatternProgress AllBonus(string id, TileCategory category, TrackedHand hand)
        {
            if (hand.OthersBonus.Any(kind => kind.Category == category)) return Lost(id, PatternNote.TakenByAnother);

            var needed = BonusPerCategory - hand.Bonus.Count(kind => kind.Category == category);
            if (needed == 0) return Held(id, PatternNote.None);
            var status = needed == 1 ? PatternStatus.Close : PatternStatus.Possible;
            return new PatternProgress(id, status, PatternNote.MoreFlowers, FaanOf(id), needed);
        }

        private PatternProgress AtTheStart(string id, bool isPossible) =>
            isPossible ? new PatternProgress(id, PatternStatus.Possible, PatternNote.DependsOnTheWin, FaanOf(id)) : Lost(id, PatternNote.TooLate);

        private int Away(Table table, SetShape shape, int suits, bool allowsHonors, int requiredHonors = 0) =>
            _distance.TilesAway(table.Counts, table.Obtainable, table.OpenSets, PlanFor(shape, suits, allowsHonors, requiredHonors));

        private static HandPlan PlanFor(SetShape shape, int suits, bool allowsHonors, int requiredHonors) =>
            new HandPlan(HandPlan.AnyHand, HandForm.Standard, shape, suits, allowsHonors, requiredHonors, 0);

        // A pattern made by the whole hand is only finished when the hand is, which the scoring decides.
        private PatternProgress Whole(string id, int tiles)
        {
            if (tiles >= HandDistance.Impossible) return Lost(id, PatternNote.TilesGone);

            var needed = Math.Max(1, tiles);
            return new PatternProgress(id, StatusFor(needed), PatternNote.TilesNeeded, FaanOf(id), needed);
        }

        private PatternStatus StatusFor(int tilesNeeded) => tilesNeeded <= _closeWithin ? PatternStatus.Close : PatternStatus.Possible;

        private PatternProgress Held(string id, PatternNote note, TileKind? kind = null) =>
            new PatternProgress(id, PatternStatus.Have, note, FaanOf(id), 0, kind);

        private PatternProgress Lost(string id, PatternNote note, TileKind? kind = null) =>
            new PatternProgress(id, PatternStatus.Impossible, note, FaanOf(id), 0, kind);

        private int FaanOf(string id) => HongKongPatterns.IsLimit(id) ? _options.LimitFaan : HongKongPatterns.FaanOf(id);

        private static int SuitOf(int kind) => 1 << kind / TileCounts.RanksPerSuit;

        private static int[] KindsWhere(Func<TileKind, bool> matches) =>
            AllKinds.Where(index => matches(TileCounts.KindAt(index))).ToArray();

        private sealed class Table
        {
            public TrackedHand Hand { get; }
            public TileCounts Counts { get; }
            public TileCounts Obtainable { get; }
            public IReadOnlyList<int> MeldKinds { get; }
            public int OpenSets => HandAnalyzer.SetsPerHand - Hand.Melds.Count;
            public bool HasCalled => Hand.Melds.Any(meld => meld.IsExposed);
            public bool HasChow => Hand.Melds.Any(meld => meld.Type == MeldType.Sequence);
            public bool HasGroup => Hand.Melds.Any(meld => meld.Type == MeldType.Group);

            public Table(TrackedHand hand)
            {
                Hand = hand;
                Counts = TileCounts.From(hand.Concealed);
                MeldKinds = hand.Melds.Select(meld => TileCounts.IndexOf(meld.Kind.Value)).ToArray();

                var seen = TileCounts.From(hand.Concealed.Concat(hand.Gone).Concat(hand.Melds.SelectMany(meld => meld.Tiles).Select(tile => tile.Kind)));
                Obtainable = Counts.Clone();
                foreach (var kind in AllKinds) Obtainable.Add(kind, Math.Max(0, TileCounts.CopiesPerKind - seen[kind]));
            }

            public bool IsMeldedGroup(int kind) => Hand.Melds.Any(meld => meld.Type == MeldType.Group && TileCounts.IndexOf(meld.Kind.Value) == kind);
        }
    }
}
