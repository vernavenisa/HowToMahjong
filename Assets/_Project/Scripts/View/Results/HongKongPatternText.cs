using System.Collections.Generic;
using Mahjong.Model.HongKong;

namespace Mahjong.View
{
    // The starting text for a Hong Kong pattern guide. Edit the guide asset to change what players read.
    public static class HongKongPatternText
    {
        public static IReadOnlyList<PatternEntry> Entries { get; } = new[]
        {
            new PatternEntry(HongKongPatterns.AllSequences, "All chows", "Every set is a chow"),
            new PatternEntry(HongKongPatterns.ConcealedHand, "Concealed hand", "No sets called before the winning tile"),
            new PatternEntry(HongKongPatterns.SelfDraw, "Self-draw", "Drew the winning tile"),
            new PatternEntry(HongKongPatterns.SeatWind, "Seat wind", "A pung or kong of the winner's own wind"),
            new PatternEntry(HongKongPatterns.RoundWind, "Round wind", "A pung or kong of this round's wind"),
            new PatternEntry(HongKongPatterns.DragonSet, "Dragon pung", "1 faan for each pung or kong of dragons"),
            new PatternEntry(HongKongPatterns.NoBonus, "No flowers", "No flower or season tiles"),
            new PatternEntry(HongKongPatterns.OwnFlower, "Own flower", "The flower that matches the winner's seat"),
            new PatternEntry(HongKongPatterns.OwnSeason, "Own season", "The season that matches the winner's seat"),
            new PatternEntry(HongKongPatterns.LastTile, "Last tile", "Won after the last tile was drawn"),
            new PatternEntry(HongKongPatterns.RobbingKong, "Robbing a kong", "Won with a tile added to someone's kong"),
            new PatternEntry(HongKongPatterns.KongReplacement, "After a kong", "Won with the extra tile from a kong"),
            new PatternEntry(HongKongPatterns.AllFlowers, "All flowers", "All four flower tiles"),
            new PatternEntry(HongKongPatterns.AllSeasons, "All seasons", "All four season tiles"),
            new PatternEntry(HongKongPatterns.AllTriplets, "All pungs", "Every set is a pung or kong"),
            new PatternEntry(HongKongPatterns.MixedOneSuit, "Mixed one suit", "One suit, plus winds or dragons"),
            new PatternEntry(HongKongPatterns.MixedTerminals, "Mixed terminals", "Sets of only 1s, 9s, winds or dragons"),
            new PatternEntry(HongKongPatterns.SevenPairs, "Seven pairs", "Seven pairs instead of four sets"),
            new PatternEntry(HongKongPatterns.SmallDragons, "Small dragons", "Two dragon sets and a pair of the third"),
            new PatternEntry(HongKongPatterns.SmallWinds, "Small winds", "Three wind sets and a pair of the fourth"),
            new PatternEntry(HongKongPatterns.AllOneSuit, "All one suit", "Every tile is from one suit"),
            new PatternEntry(HongKongPatterns.GreatDragons, "Great dragons", "A set of each of the three dragons"),
            new PatternEntry(HongKongPatterns.FourConcealedTriplets, "Four hidden pungs", "Four pungs or kongs made without calling"),
            new PatternEntry(HongKongPatterns.DoubleKongReplacement, "After two kongs", "Won with the extra tile from a second kong"),
            new PatternEntry(HongKongPatterns.AllHonors, "All honors", "Only winds and dragons"),
            new PatternEntry(HongKongPatterns.AllTerminals, "All terminals", "Only 1s and 9s"),
            new PatternEntry(HongKongPatterns.NineGates, "Nine gates", "Hidden 1112345678999, plus one more"),
            new PatternEntry(HongKongPatterns.GreatWinds, "Great winds", "A set of each of the four winds"),
            new PatternEntry(HongKongPatterns.FourKongs, "Four kongs", "Every set is a kong"),
            new PatternEntry(HongKongPatterns.ThirteenOrphans, "Thirteen orphans", "Each 1, 9, wind and dragon, and one pair"),
            new PatternEntry(HongKongPatterns.HeavenlyHand, "Heavenly hand", "The dealer won with the opening hand"),
            new PatternEntry(HongKongPatterns.EarthlyHand, "Earthly hand", "Won with the dealer's first discard")
        };
    }
}
