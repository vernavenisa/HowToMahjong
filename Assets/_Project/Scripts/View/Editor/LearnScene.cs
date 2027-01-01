using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Mahjong.View.Editor.InterfaceBuilder;

namespace Mahjong.View.Editor
{
    internal static class LearnScene
    {
        private const float Edge = 8;
        private const float Gap = 10;
        private const float TextSize = 17;

        private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopMiddle = new Vector2(0.5f, 1);

        private static readonly Vector2 TitleArea = new Vector2(360, 44);
        private static readonly Vector2 ColumnSize = new Vector2(365, 320);
        private const float ColumnTop = 56;
        private const float RowHeight = 34;
        private const float StatusWidth = 90;
        private const float StartWidth = 72;

        private static readonly Vector2 StepCard = new Vector2(540, 118);
        private const float StepTop = 54;
        private static readonly Vector2 TilesArea = new Vector2(600, 88);
        private const float TilesPlace = -34;
        private const float ButtonsPlace = 83;
        private static readonly Vector2 StepButton = new Vector2(100, 44);
        private static readonly Vector2 LeaveButton = new Vector2(120, 44);

        private static readonly Color TileBack = new Color(0.13f, 0.47f, 0.33f);

        public static void AddContents(TableView table, TileTheme theme)
        {
            var safeArea = CreateCanvas();
            var list = AddList(safeArea);
            var lesson = AddLesson(safeArea, table, theme);
            new GameObject("Learn Screen").AddComponent<LearnScreen>().Configure(PlayAssets.LoadCourse(), list, lesson);
        }

        private static LessonList AddList(Transform parent)
        {
            var area = AddRect("Lesson List", parent);
            Stretch(area);

            var title = AddText("Title", area, TitleSize, TextAlignmentOptions.Center, Paper);
            title.text = LessonText.Learn;
            Place(title.rectTransform, TopMiddle, new Vector2(0, -Edge), TitleArea);
            var back = AddButton("Back", area);
            Place((RectTransform)back.transform, new Vector2(0, 1), new Vector2(Edge, -Edge), StepButton);

            var columns = new[] { AddColumn(area, -1), AddColumn(area, 1) };
            var list = area.gameObject.AddComponent<LessonList>();
            list.Configure(columns, AddPartCard(columns[0]), back);
            return list;
        }

        private static Transform AddColumn(Transform area, int side)
        {
            var column = AddRect("Column", area);
            Place(column, TopMiddle, new Vector2(side * (ColumnSize.x + Gap) / 2, -ColumnTop), ColumnSize);
            Stack(column, Gap);
            return column;
        }

        private static LessonPartCard AddPartCard(Transform column)
        {
            const int sidePadding = 12;
            const int endPadding = 8;

            var card = AddImage("Part", column, CardColor, true);
            Stack(card.rectTransform, 0);
            card.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(sidePadding, sidePadding, endPadding, endPadding);
            var title = AddText("Title", card.transform, BodySize, TextAlignmentOptions.Left, Paper);
            title.fontStyle = FontStyles.Bold;

            var part = card.gameObject.AddComponent<LessonPartCard>();
            part.Configure(title, AddRow(card.transform));
            return part;
        }

        private static LessonRow AddRow(Transform card)
        {
            const float buttonInset = 3;

            var row = AddRect("Lesson", card);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = RowHeight;
            var title = AddText("Title", row, BodySize, TextAlignmentOptions.Left, Paper);
            Stretch(title.rectTransform);
            title.rectTransform.offsetMax = new Vector2(-StatusWidth, 0);

            var status = AddText("Status", row, SmallSize, TextAlignmentOptions.Right, Paper);
            Place(status.rectTransform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(StatusWidth, RowHeight));
            var start = AddButton("Start", row);
            Place((RectTransform)start.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(StartWidth, RowHeight - buttonInset));

            var lesson = row.gameObject.AddComponent<LessonRow>();
            lesson.Configure(title, status, start);
            return lesson;
        }

        private static LessonView AddLesson(Transform parent, TableView table, TileTheme theme)
        {
            var area = AddRect("Lesson", parent);
            Stretch(area);

            var place = AddText("Place", area, BodySize, TextAlignmentOptions.Left, Paper);
            Place(place.rectTransform, new Vector2(0, 1), new Vector2(2 * Edge, -Edge), TitleArea);
            var leave = AddButton("Leave", area);
            Place((RectTransform)leave.transform, Vector2.one, new Vector2(-Edge, -Edge / 2), LeaveButton);

            var (text, prompt) = AddStepCard(area);
            var tiles = AddTiles(area, theme);
            var back = AddButton("Back", area);
            Place((RectTransform)back.transform, Vector2.zero, new Vector2(Edge, ButtonsPlace), StepButton);
            var next = AddButton("Next", area);
            Place((RectTransform)next.transform, new Vector2(1, 0), new Vector2(-Edge, ButtonsPlace), StepButton);

            var lesson = area.gameObject.AddComponent<LessonView>();
            lesson.Configure(table, place, text, prompt, tiles, back, next, leave);
            area.gameObject.SetActive(false);
            return lesson;
        }

        private static (TMP_Text Text, TMP_Text Prompt) AddStepCard(Transform area)
        {
            const int padding = 12;

            var card = AddImage("Step", area, CardColor, true);
            Place(card.rectTransform, TopMiddle, new Vector2(0, -StepTop), StepCard);
            Stack(card.rectTransform, padding / 2f);
            var stack = card.GetComponent<VerticalLayoutGroup>();
            stack.padding = new RectOffset(padding, padding, padding, padding);
            stack.childAlignment = TextAnchor.MiddleCenter;

            var text = AddText("Text", card.transform, TextSize, TextAlignmentOptions.Center, Paper);
            var prompt = AddText("Prompt", card.transform, TextSize, TextAlignmentOptions.Center, Paper);
            prompt.fontStyle = FontStyles.Bold;
            return (text, prompt);
        }

        private static LessonTiles AddTiles(Transform area, TileTheme theme)
        {
            var row = AddRect("Tiles", area);
            Place(row, Middle, new Vector2(0, TilesPlace), TilesArea);

            var tile = AddRect("Tile", row);
            tile.anchorMin = new Vector2(0, 0.5f);
            tile.anchorMax = new Vector2(0, 0.5f);
            var face = tile.gameObject.AddComponent<RawImage>();
            var button = tile.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.transition = Selectable.Transition.None;
            var back = AddImage("Back", tile, TileBack, true);
            Stretch(back.rectTransform);

            var view = tile.gameObject.AddComponent<LessonTile>();
            view.Configure(button, face, back);
            var tiles = row.gameObject.AddComponent<LessonTiles>();
            tiles.Configure(theme, view);
            return tiles;
        }
    }
}
