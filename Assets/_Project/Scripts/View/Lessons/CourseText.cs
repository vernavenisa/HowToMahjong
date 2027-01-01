using System.Collections.Generic;

namespace Mahjong.View
{
    // The starting text for the course. Edit the course asset to change what players read.
    public static class CourseText
    {
        public static IReadOnlyList<LessonPart> Parts { get; } = new[]
        {
            new LessonPart("Part 1: Before you play",
                new Lesson("what-mahjong-is", "What mahjong is",
                    LessonStep.Read("Mahjong is a game for four players. Everyone plays for themselves.", table: LessonTable.Hands),
                    LessonStep.Read("There are many styles. You'll be learning Hong Kong style.", table: LessonTable.Hands),
                    LessonStep.TapHand("Each player has a hand of tiles that only they can see.", "Tap your hand.", "These tiles are yours. Everyone else only sees their backs."),
                    LessonStep.Read("On your turn, you usually draw a tile, then discard one you don't need.", table: LessonTable.Discards),
                    LessonStep.Read("Little by little, your tiles start to fit together. The first player to complete a hand wins.", table: LessonTable.Finished),
                    LessonStep.Read("If you've played rummy, this will feel familiar. Next, let's meet the tiles.", table: LessonTable.Finished)),
                new Lesson("meet-the-tiles", "Meet the tiles",
                    LessonStep.TurnOver("This is a tile. It's a bit like a playing card: a picture on one side, and a plain back so nobody else can see it.",
                        "Tap to turn it over.", "5d", "There it is. This one is the 5 of dots."),
                    LessonStep.Read("Most tiles belong to one of three suits. In each suit, the tiles go from 1 to 9.", "123456789d"),
                    LessonStep.TapTiles("This suit is dots. Count the circles to read the number.", "Tap the 5 of dots.", "2356d", "5d", "That's it: five circles."),
                    LessonStep.TapTiles("This suit is bamboo. Count the sticks. The 1 is special: it's a bird.", "Tap the 1 of bamboo.", "4168b", "1b", "Yes, the bird is the 1."),
                    LessonStep.TapTiles("This suit is characters. The top symbol is the number in Chinese. The small number in the corner helps while you're learning.",
                        "Tap the 3 of characters.", "1537c", "3c", "That's right. In Chinese, 3 is three lines."),
                    LessonStep.TapTiles("These are the winds: east, south, west and north. They have no numbers. The corner letter shows which is which.",
                        "Tap the east wind.", "SENW", "E", "That's the east wind."),
                    LessonStep.TapTiles("These are the dragons: red, green and white. On our tiles, the white dragon is a blue frame.",
                        "Tap the white dragon.", "RPG", "P", "Yes, the blue frame is the white dragon."),
                    LessonStep.Read("There are four copies of every tile you've met so far.", "5555d"),
                    LessonStep.Read("You'll also see flowers and seasons. They're bonus tiles, with only one of each. We'll come back to them later.", "1234f 1234s"),
                    LessonStep.TapTiles("Let's check what you remember.", "Tap all three bamboo tiles.", "3d 6b E 1b 7c 9b R", "6b 1b 9b", "You found all three. You know your tiles!")),
                new Lesson("set-the-table", "Set the table"),
                new Lesson("the-deal", "The deal")),
            new LessonPart("Part 2: Making a hand",
                new Lesson("the-goal", "The goal"),
                new Lesson("building-sets", "Building sets")),
            new LessonPart("Part 3: Playing",
                new Lesson("taking-a-turn", "Taking a turn"),
                new Lesson("calling", "Calling"),
                new Lesson("winning", "Winning")),
            new LessonPart("Part 4: Faan",
                new Lesson("why-faan-matter", "Why faan matter"),
                new Lesson("guided-hand", "A full guided hand"))
        };
    }
}
