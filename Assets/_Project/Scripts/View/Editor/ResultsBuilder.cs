using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Mahjong.View.Editor.CardBuilder;
using static Mahjong.View.Editor.InterfaceBuilder;

namespace Mahjong.View.Editor
{
    // Creates the cards shown after a hand and after a match.
    internal static class ResultsBuilder
    {
        private const float Flexible = 0;
        private const float RowGap = 3;
        private const float SectionGap = 6;
        private const float SideWidth = 200;

        private static readonly Vector2 HandCard = new Vector2(720, 350);
        private static readonly Vector2 MatchCard = new Vector2(360, 250);
        private static readonly Color HeadingColor = new Color(0.72f, 0.76f, 0.80f);

        private static readonly float[] PatternColumns = { 130, Flexible, 36 };
        private static readonly float[] ScoreColumns = { Flexible, 68, 52 };
        private static readonly float[] StandingColumns = { 60, Flexible, 70 };
        private static readonly string[] PatternHeadings = { "Pattern", "What it means", "Faan" };
        private static readonly string[] ScoreHeadings = { "Points", "This hand", "Score" };

        public static HandSummary AddHandSummary(Transform canvas, TileTheme theme, GlossaryCard glossary)
        {
            const float tilesTop = Margin + TitleHeight;
            const float bodyTop = tilesTop + TileHeight + LabelHeight + Margin / 2;
            var innerWidth = HandCard.x - 2 * Margin;
            var bodyHeight = HandCard.y - bodyTop - Margin;

            var (root, card) = AddCard("Hand Summary", canvas, HandCard);
            var title = AddTitle(card, innerWidth, TextAlignmentOptions.Left);
            var tiles = AddTiles(card, theme, new Vector2(Margin, -tilesTop), new Vector2(innerWidth, TileHeight), glossary);

            var scoring = AddColumn("Scoring", card, new Vector2(Margin, -bodyTop), new Vector2(innerWidth - SideWidth - Margin, bodyHeight));
            var patterns = AddTable("Patterns", scoring, PatternColumns, BodySize, PatternHeadings, glossary);
            var total = AddText("Total", scoring, BodySize + 2, TextAlignmentOptions.Right, Paper);
            var note = AddText("Note", scoring, SmallSize, TextAlignmentOptions.TopLeft, Paper);

            var payments = AddColumn("Payments", card, new Vector2(HandCard.x - Margin - SideWidth, -bodyTop), new Vector2(SideWidth, bodyHeight - ButtonSize.y));
            var scores = AddTable("Scores", payments, ScoreColumns, BodySize, ScoreHeadings);
            var payment = AddText("Payment", payments, SmallSize, TextAlignmentOptions.TopLeft, Paper);

            var button = AddButton("Continue", card);
            Place((RectTransform)button.transform, new Vector2(1, 0), new Vector2(-Margin, Margin / 2), new Vector2(SideWidth, ButtonSize.y));

            foreach (var text in new[] { total, note, payment }) MakeTappable(text, glossary);
            var summary = root.AddComponent<HandSummary>();
            summary.Configure(title, tiles, patterns, total, note, scores, payment, button);
            root.SetActive(false);
            return summary;
        }

        public static MatchSummary AddMatchSummary(Transform canvas)
        {
            const float tableTop = Margin + TitleHeight + Margin / 2;
            var innerWidth = MatchCard.x - 2 * Margin;

            var (root, card) = AddCard("Match Summary", canvas, MatchCard);
            var title = AddTitle(card, innerWidth, TextAlignmentOptions.Center);
            var column = AddColumn("Standings", card, new Vector2(Margin, -tableTop), new Vector2(innerWidth, MatchCard.y - tableTop));
            var standings = AddTable("Places", column, StandingColumns, BodySize + 2);
            var button = AddButton("Play Again", card);
            Place((RectTransform)button.transform, new Vector2(0.5f, 0), new Vector2(0, Margin), new Vector2(SideWidth, ButtonSize.y));

            var summary = root.AddComponent<MatchSummary>();
            summary.Configure(title, standings, button);
            root.SetActive(false);
            return summary;
        }

        private static Transform AddColumn(string name, Transform card, Vector2 position, Vector2 size)
        {
            var column = AddRect(name, card);
            Place(column, new Vector2(0, 1), position, size);
            Stack(column, SectionGap);
            return column;
        }

        private static TextTable AddTable(string name, Transform parent, float[] widths, float textSize, string[] headings = null, GlossaryCard glossary = null)
        {
            var area = AddRect(name, parent);
            Stack(area, RowGap);
            if (headings != null) AddRow("Headings", area, widths, textSize, HeadingColor, glossary).Show(headings);

            var table = area.gameObject.AddComponent<TextTable>();
            table.Configure(AddRow("Row", area, widths, textSize, Paper, glossary));
            return table;
        }

        // Columns have a fixed width, except one that takes the space left. Those after it hold numbers, so they align right.
        private static TextRow AddRow(string name, Transform parent, float[] widths, float textSize, Color color, GlossaryCard glossary)
        {
            var area = AddRect(name, parent);
            var layout = area.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            var lastText = Array.IndexOf(widths, Flexible);
            var cells = widths.Select((width, column) =>
            {
                var cell = AddText($"Cell {column + 1}", area, textSize, column > lastText ? TextAlignmentOptions.TopRight : TextAlignmentOptions.TopLeft, color);
                var size = cell.gameObject.AddComponent<LayoutElement>();
                size.minWidth = width;
                size.preferredWidth = width;
                size.flexibleWidth = width == Flexible ? 1 : 0;
                if (glossary != null) MakeTappable(cell, glossary);
                return (TMP_Text)cell;
            }).ToArray();

            var row = area.gameObject.AddComponent<TextRow>();
            row.Configure(cells);
            return row;
        }

        private static void Stack(RectTransform area, float gap)
        {
            var stack = area.gameObject.AddComponent<VerticalLayoutGroup>();
            stack.spacing = gap;
            stack.childControlWidth = true;
            stack.childControlHeight = true;
            stack.childForceExpandHeight = false;
        }
    }
}
