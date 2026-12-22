using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Mahjong.View.Editor.InterfaceBuilder;

namespace Mahjong.View.Editor
{
    // Creates the cards shown after a hand and after a match.
    internal static class ResultsBuilder
    {
        private const float Flexible = 0;
        private const float Margin = 20;
        private const float RowGap = 3;
        private const float SectionGap = 6;
        private const float TitleHeight = 32;
        private const float TileHeight = 44;
        private const float SideWidth = 190;

        private static readonly Vector2 HandCard = new Vector2(720, 350);
        private static readonly Vector2 MatchCard = new Vector2(360, 250);
        private static readonly Color CardColor = new Color(0.07f, 0.11f, 0.16f, 0.97f);
        private static readonly Color ShadeColor = new Color(0, 0, 0, 0.45f);

        private static readonly float[] PatternColumns = { 134, Flexible, 24 };
        private static readonly float[] ScoreColumns = { Flexible, 50, 56 };
        private static readonly float[] StandingColumns = { 60, Flexible, 70 };

        public static HandSummary AddHandSummary(Transform parent, TileTheme theme)
        {
            const float tilesTop = Margin + TitleHeight;
            const float bodyTop = tilesTop + TileHeight + Margin / 2;
            var innerWidth = HandCard.x - 2 * Margin;
            var bodyHeight = HandCard.y - bodyTop - Margin;

            var card = AddCard("Hand Summary", parent, HandCard);
            var title = AddTitle(card, new Vector2(Margin, -Margin / 2), innerWidth, TextAlignmentOptions.Left);
            var tiles = AddTiles(card, theme, new Vector2(Margin, -tilesTop), new Vector2(innerWidth, TileHeight));

            var scoring = AddColumn("Scoring", card, new Vector2(Margin, -bodyTop), new Vector2(innerWidth - SideWidth - Margin, bodyHeight));
            var patterns = AddTable("Patterns", scoring, PatternColumns, BodySize);
            var total = AddText("Total", scoring, BodySize + 2, TextAlignmentOptions.Right, ButtonColor);
            var note = AddText("Note", scoring, SmallSize, TextAlignmentOptions.TopLeft, Paper);

            var payments = AddColumn("Payments", card, new Vector2(HandCard.x - Margin - SideWidth, -bodyTop), new Vector2(SideWidth, bodyHeight));
            var scores = AddTable("Scores", payments, ScoreColumns, BodySize);
            var payment = AddText("Payment", payments, SmallSize, TextAlignmentOptions.TopLeft, Paper);

            var button = AddButton("Continue", card);
            Place((RectTransform)button.transform, new Vector2(1, 0), new Vector2(-Margin, Margin / 2), new Vector2(SideWidth, ButtonSize.y));

            var root = card.parent.gameObject;
            var summary = root.AddComponent<HandSummary>();
            summary.Configure(title, tiles, patterns, total, note, scores, payment, button);
            root.SetActive(false);
            return summary;
        }

        public static MatchSummary AddMatchSummary(Transform parent)
        {
            const float tableTop = Margin + TitleHeight + Margin / 2;
            var innerWidth = MatchCard.x - 2 * Margin;

            var card = AddCard("Match Summary", parent, MatchCard);
            var title = AddTitle(card, new Vector2(Margin, -Margin / 2), innerWidth, TextAlignmentOptions.Center);
            var column = AddColumn("Standings", card, new Vector2(Margin, -tableTop), new Vector2(innerWidth, MatchCard.y - tableTop));
            var standings = AddTable("Places", column, StandingColumns, BodySize + 2);
            var button = AddButton("Play Again", card);
            Place((RectTransform)button.transform, new Vector2(0.5f, 0), new Vector2(0, Margin), new Vector2(SideWidth, ButtonSize.y));

            var root = card.parent.gameObject;
            var summary = root.AddComponent<MatchSummary>();
            summary.Configure(title, standings, button);
            root.SetActive(false);
            return summary;
        }

        private static Transform AddCard(string name, Transform parent, Vector2 size)
        {
            var shade = AddImage(name, parent, ShadeColor, false);
            Stretch(shade.rectTransform);
            var card = AddImage("Card", shade.transform, CardColor, true);
            Place(card.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            return card.transform;
        }

        private static TMP_Text AddTitle(Transform card, Vector2 position, float width, TextAlignmentOptions alignment)
        {
            var title = AddText("Title", card, TitleSize, alignment, Paper);
            Place(title.rectTransform, new Vector2(0, 1), position, new Vector2(width, TitleHeight));
            return title;
        }

        private static TileRow AddTiles(Transform card, TileTheme theme, Vector2 position, Vector2 size)
        {
            var area = AddRect("Tiles", card);
            Place(area, new Vector2(0, 1), position, size);

            var tile = AddRect("Tile", area).gameObject.AddComponent<RawImage>();
            tile.raycastTarget = false;
            Place(tile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);

            var row = area.gameObject.AddComponent<TileRow>();
            row.Configure(theme, tile);
            return row;
        }

        private static Transform AddColumn(string name, Transform card, Vector2 position, Vector2 size)
        {
            var column = AddRect(name, card);
            Place(column, new Vector2(0, 1), position, size);
            Stack(column, SectionGap);
            return column;
        }

        // Columns have a fixed width, except one that takes the space left. Those after it hold numbers, so they align right.
        private static TextTable AddTable(string name, Transform parent, float[] widths, float textSize)
        {
            var area = AddRect(name, parent);
            Stack(area, RowGap);

            var rowArea = AddRect("Row", area);
            var layout = rowArea.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;

            var lastText = Array.IndexOf(widths, Flexible);
            var cells = widths.Select((width, column) =>
            {
                var cell = AddText($"Cell {column + 1}", rowArea, textSize, column > lastText ? TextAlignmentOptions.TopRight : TextAlignmentOptions.TopLeft, Paper);
                var size = cell.gameObject.AddComponent<LayoutElement>();
                size.minWidth = width;
                size.preferredWidth = width;
                size.flexibleWidth = width == Flexible ? 1 : 0;
                return (TMP_Text)cell;
            }).ToArray();

            var row = rowArea.gameObject.AddComponent<TextRow>();
            row.Configure(cells);
            var table = area.gameObject.AddComponent<TextTable>();
            table.Configure(row);
            return table;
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
