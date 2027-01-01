using System.Collections.Generic;

namespace Mahjong.View
{
    // The starting text for the glossary. Edit the glossary asset to change what players read.
    public static class GlossaryText
    {
        public static IReadOnlyList<GlossaryEntry> Entries { get; } = new[]
        {
            new GlossaryEntry("faan", "Faan",
                "The points a hand earns for its patterns. A complete hand still needs at least 3 faan before you can win with it.",
                "", "faan"),
            new GlossaryEntry("chow", "Chow",
                "Three tiles in a row from the same suit. You can only call one with a discard from the player on your left.",
                "345b", "chow", "chows"),
            new GlossaryEntry("pung", "Pung",
                "Three matching tiles. You can call one with a discard from any player.",
                "555d", "pung", "pungs"),
            new GlossaryEntry("kong", "Kong",
                "Four matching tiles. It counts as one set, and you draw an extra tile to make up for the fourth.",
                "GGGG", "kong", "kongs"),
            new GlossaryEntry("set", "Set",
                "A chow, pung or kong. A winning hand is almost always four sets and a pair.",
                "234c 888d EEEE", "set", "sets"),
            new GlossaryEntry("pair", "Pair",
                "Two matching tiles. Almost every winning hand has one pair along with its four sets.",
                "77b", "pair", "pairs"),
            new GlossaryEntry("call", "Calling",
                "Taking another player's discard to finish a set or to win. A called set is placed face up, where everyone can see it.",
                "", "call", "calls", "called", "calling", "claim"),
            new GlossaryEntry("mahjong", "Mahjong",
                "What you call to win, once your hand is complete and has enough faan.",
                "123d 456b 888c RRR 99d", "mahjong"),
            new GlossaryEntry("concealed", "Concealed",
                "Kept hidden from the other players. A concealed hand has no sets made by calling.",
                "", "concealed"),
            new GlossaryEntry("self-draw", "Self-draw",
                "Winning with a tile you drew yourself. All three opponents pay you.",
                "", "self-draw"),
            new GlossaryEntry("suit", "Suit",
                "One of three families of tiles numbered 1 to 9: dots, bamboo and characters.",
                "123d 123b 123c", "suit", "suits"),
            new GlossaryEntry("wind", "Winds",
                "East, south, west and north tiles. A pung or kong of winds earns faan when it matches your seat or the current round.",
                "E S W N", "wind", "winds"),
            new GlossaryEntry("dragon", "Dragons",
                "Red, green and white dragon tiles. Every pung or kong of dragons earns faan.",
                "R G P", "dragon", "dragons"),
            new GlossaryEntry("flower", "Flowers and seasons",
                "Bonus tiles. When you draw one, it's put to one side and you draw again. The ones that match your seat earn faan, and so does having none.",
                "1234f 1234s", "flower", "flowers", "season", "seasons"),
            new GlossaryEntry("dealer", "Dealer",
                "The player who goes first, always sitting East. They stay dealer if they win or if nobody does.",
                "", "dealer"),
            new GlossaryEntry("wall", "Wall",
                "The face-down tiles everyone draws from. If it runs out, nobody wins the hand.",
                "", "wall"),
            new GlossaryEntry("limit", "Limit",
                "The most faan that counts, however big the hand is. In this game it's 10.",
                "", "limit")
        };
    }
}
