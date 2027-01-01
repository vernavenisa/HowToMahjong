using System.Collections.Generic;
using Mahjong.Model.HongKong;

namespace Mahjong.View
{
    // The starting text for a Hong Kong pattern guide. Edit the guide asset to change what players read.
    public static class HongKongPatternText
    {
        public static IReadOnlyList<PatternEntry> Entries { get; } = new[]
        {
            new PatternEntry(HongKongPatterns.AllSequences, "All chows", "Every set is a chow", "234d 567d 345b 678c 99b"),
            new PatternEntry(HongKongPatterns.ConcealedHand, "Concealed hand", "No sets called before the winning tile"),
            new PatternEntry(HongKongPatterns.SelfDraw, "Self-draw", "Drew the winning tile"),
            new PatternEntry(HongKongPatterns.SeatWind, "Seat wind", "A pung or kong of the winner's own wind"),
            new PatternEntry(HongKongPatterns.RoundWind, "Round wind", "A pung or kong of this round's wind"),
            new PatternEntry(HongKongPatterns.DragonSet, "Dragon pung", "1 faan for each pung or kong of dragons", "RRR"),
            new PatternEntry(HongKongPatterns.NoBonus, "No flowers", "No flower or season tiles"),
            new PatternEntry(HongKongPatterns.OwnFlower, "Own flower", "The flower that matches the winner's seat"),
            new PatternEntry(HongKongPatterns.OwnSeason, "Own season", "The season that matches the winner's seat"),
            new PatternEntry(HongKongPatterns.LastTile, "Last tile", "Won after the last tile was drawn", "", true),
            new PatternEntry(HongKongPatterns.RobbingKong, "Robbing a kong", "Won with a tile added to someone's kong", "", true),
            new PatternEntry(HongKongPatterns.KongReplacement, "After a kong", "Won with the extra tile from a kong"),
            new PatternEntry(HongKongPatterns.AllFlowers, "All flowers", "All four flower tiles", "1234f", true),
            new PatternEntry(HongKongPatterns.AllSeasons, "All seasons", "All four season tiles", "1234s", true),
            new PatternEntry(HongKongPatterns.AllTriplets, "All pungs", "Every set is a pung or kong", "222d 555b 888c EEE 77b"),
            new PatternEntry(HongKongPatterns.MixedOneSuit, "Mixed one suit", "One suit, plus winds or dragons", "123d 456d 888d EEE RR"),
            new PatternEntry(HongKongPatterns.MixedTerminals, "Mixed terminals", "Sets of only 1s, 9s, winds or dragons", "111d 999b 111c RRR EE", true),
            new PatternEntry(HongKongPatterns.SevenPairs, "Seven pairs", "Seven pairs instead of four sets", "11d 44d 22b 77b 99c EE RR"),
            new PatternEntry(HongKongPatterns.SmallDragons, "Small dragons", "Two dragon sets and a pair of the third", "RRR GGG PP", true),
            new PatternEntry(HongKongPatterns.SmallWinds, "Small winds", "Three wind sets and a pair of the fourth", "EEE SSS WWW NN", true),
            new PatternEntry(HongKongPatterns.AllOneSuit, "All one suit", "Every tile is from one suit", "123d 345d 678d 999d 55d"),
            new PatternEntry(HongKongPatterns.GreatDragons, "Great dragons", "A set of each of the three dragons", "RRR GGG PPP", true),
            new PatternEntry(HongKongPatterns.FourConcealedTriplets, "Four hidden pungs", "Four pungs or kongs made without calling", "111d 444d 777b EEE 99c", true),
            new PatternEntry(HongKongPatterns.DoubleKongReplacement, "After two kongs", "Won with the extra tile from a second kong", "", true),
            new PatternEntry(HongKongPatterns.AllHonors, "All honors", "Only winds and dragons", "EEE SSS RRR GGG WW", true),
            new PatternEntry(HongKongPatterns.AllTerminals, "All terminals", "Only 1s and 9s", "111d 999d 111b 999c 11c", true),
            new PatternEntry(HongKongPatterns.NineGates, "Nine gates", "Hidden 1112345678999 in one suit, plus one more", "1112345678999d 5d", true),
            new PatternEntry(HongKongPatterns.GreatWinds, "Great winds", "A set of each of the four winds", "EEE SSS WWW NNN", true),
            new PatternEntry(HongKongPatterns.FourKongs, "Four kongs", "Every set is a kong", "1111d 5555b 8888c EEEE 22d", true),
            new PatternEntry(HongKongPatterns.ThirteenOrphans, "Thirteen orphans", "Each 1, 9, wind and dragon, and one pair", "19d 19b 19c EESWN RGP", true),
            new PatternEntry(HongKongPatterns.HeavenlyHand, "Heavenly hand", "The dealer won with the opening hand", "", true),
            new PatternEntry(HongKongPatterns.EarthlyHand, "Earthly hand", "Won with the dealer's first discard", "", true)
        };
    }
}
