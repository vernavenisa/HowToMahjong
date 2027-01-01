using Mahjong.AI.HongKong;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Mahjong.View.Editor.InterfaceBuilder;

namespace Mahjong.View.Editor
{
    // Creates the faan tray on the left edge, above the player's hand.
    internal static class TrayBuilder
    {
        private const float Padding = 10;
        private const float HeaderHeight = 40;
        private const float BarHeight = 8;
        private const float RowGap = 2;
        private const float GroupGap = 8;
        private const float WorthWidth = 30;

        private static readonly Vector2 TabPosition = new Vector2(0, -50);
        private static readonly Vector2 TabSize = new Vector2(64, 56);
        private static readonly Vector2 PanelSize = new Vector2(240, 264);
        private static readonly Vector2 HideSize = new Vector2(56, 32);
        private static readonly Vector2 NewsPosition = new Vector2(70, -50);
        private static readonly Vector2 NewsSize = new Vector2(210, 40);

        private static readonly Color HaveColor = new Color(0.59f, 0.77f, 0.35f);
        private static readonly Color CloseColor = new Color(0.95f, 0.62f, 0.30f);
        private static readonly Color PossibleColor = new Color(0.33f, 0.41f, 0.50f);
        private static readonly Color ImpossibleColor = new Color(0.94f, 0.58f, 0.58f);
        private static readonly Color TrackColor = new Color(0.17f, 0.22f, 0.28f);
        private static readonly Color NoteColor = new Color(0.76f, 0.80f, 0.84f);

        public static FaanTray AddFaanTray(Transform parent, GlossaryCard glossary)
        {
            var area = AddRect("Faan Tray", parent);
            Stretch(area);

            var tab = AddButton("Tab", area);
            Place((RectTransform)tab.transform, new Vector2(0, 1), TabPosition, TabSize);
            tab.GetComponentInChildren<TMP_Text>().fontSize = BodySize;

            var panel = AddImage("Panel", area, CardColor, false);
            Place(panel.rectTransform, new Vector2(0, 1), Vector2.zero, PanelSize);
            var progress = AddText("Progress", panel.transform, BodySize + 2, TextAlignmentOptions.Left, Paper);
            Place(progress.rectTransform, new Vector2(0, 1), new Vector2(Padding, 0), new Vector2(PanelSize.x - HideSize.x - 3 * Padding, HeaderHeight));
            var hide = AddButton("Hide", panel.transform);
            Place((RectTransform)hide.transform, Vector2.one, new Vector2(-Padding, -(HeaderHeight - HideSize.y) / 2), HideSize);
            hide.GetComponentInChildren<TMP_Text>().fontSize = BodySize;

            var content = AddScrollingList(panel.transform);
            var groups = new[]
            {
                AddGroup(content, PatternStatus.Have, FaanText.Have, HaveColor, Ink, null),
                AddGroup(content, PatternStatus.Close, FaanText.Close, CloseColor, Ink, "\u00BB"),
                AddGroup(content, PatternStatus.Possible, FaanText.Possible, PossibleColor, Paper, "\u2022"),
                AddGroup(content, PatternStatus.Impossible, FaanText.Impossible, ImpossibleColor, Ink, "\u00D7")
            };
            var rare = AddButton("Rare Hands", content);
            rare.gameObject.AddComponent<LayoutElement>().preferredHeight = HideSize.y;
            rare.GetComponentInChildren<TMP_Text>().fontSize = BodySize;

            var bar = AddBar(panel.transform);
            var news = AddNews(area);
            var tray = area.gameObject.AddComponent<FaanTray>();
            tray.Configure(tab, panel.gameObject, hide, progress, bar, groups, rare, news, glossary);
            tab.gameObject.SetActive(false);
            panel.gameObject.SetActive(false);
            return tray;
        }

        private static RectTransform AddBar(Transform panel)
        {
            var track = AddImage("Track", panel, TrackColor, false);
            Place(track.rectTransform, new Vector2(0, 1), new Vector2(Padding, -HeaderHeight), new Vector2(PanelSize.x - 2 * Padding, BarHeight));
            var fill = AddImage("Fill", track.transform, HaveColor, false);
            Stretch(fill.rectTransform);
            return fill.rectTransform;
        }

        private static RectTransform AddScrollingList(Transform panel)
        {
            const float top = HeaderHeight + BarHeight + Padding;

            // The invisible image lets a drag start anywhere in the list.
            var view = AddImage("List", panel, Color.clear, false);
            view.raycastTarget = true;
            Place(view.rectTransform, new Vector2(0, 1), new Vector2(Padding, -top), new Vector2(PanelSize.x - 2 * Padding, PanelSize.y - top - Padding / 2));
            view.gameObject.AddComponent<RectMask2D>();

            var content = AddRect("Content", view.transform);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(0.5f, 1);
            content.sizeDelta = Vector2.zero;
            Stack(content, GroupGap);
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.viewport = view.rectTransform;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            return content;
        }

        // Without a symbol, the group gets a check mark.
        private static FaanGroup AddGroup(Transform content, PatternStatus status, string title, Color color, Color textColor, string symbol)
        {
            const float headerHeight = 24;
            const float symbolWidth = 24;

            var area = AddRect(title, content);
            Stack(area, RowGap);

            var header = AddImage("Header", area, color, true);
            header.gameObject.AddComponent<LayoutElement>().preferredHeight = headerHeight;
            var symbolArea = new Vector2(symbolWidth, headerHeight);
            if (symbol == null)
            {
                var check = AddImage("Symbol", header.transform, textColor, false);
                check.sprite = ControlSprites.checkmark;
                check.raycastTarget = false;
                Place(check.rectTransform, new Vector2(0, 0.5f), Vector2.zero, symbolArea);
            }
            else
            {
                var mark = AddText("Symbol", header.transform, TitleSize, TextAlignmentOptions.Center, textColor);
                mark.text = symbol;
                Place(mark.rectTransform, new Vector2(0, 0.5f), Vector2.zero, symbolArea);
            }

            var label = AddText("Title", header.transform, BodySize, TextAlignmentOptions.Left, textColor);
            label.text = title;
            label.fontStyle = FontStyles.Bold;
            Stretch(label.rectTransform);
            label.rectTransform.offsetMin = new Vector2(symbolWidth, 0);

            var group = area.gameObject.AddComponent<FaanGroup>();
            group.Configure(status, AddRow(area));
            return group;
        }

        private static FaanRowView AddRow(Transform group)
        {
            const float lineHeight = 20;

            var background = AddImage("Faan", group, Color.clear, false);
            background.raycastTarget = true;
            Stack(background.rectTransform, 0);
            var button = background.gameObject.AddComponent<Button>();

            var line = AddRect("Line", background.transform);
            line.gameObject.AddComponent<LayoutElement>().preferredHeight = lineHeight;
            var title = AddText("Name", line, BodySize, TextAlignmentOptions.Left, ButtonColor);
            Stretch(title.rectTransform);
            title.rectTransform.offsetMax = new Vector2(-WorthWidth, 0);
            var worth = AddText("Worth", line, BodySize, TextAlignmentOptions.Right, Paper);
            Stretch(worth.rectTransform);
            var note = AddText("Note", background.transform, SmallSize, TextAlignmentOptions.TopLeft, NoteColor);

            var row = background.gameObject.AddComponent<FaanRowView>();
            row.Configure(button, title, worth, note);
            return row;
        }

        private static FaanNews AddNews(Transform area)
        {
            const float smallestText = 9;
            const float inset = 3;

            var background = AddImage("News", area, HaveColor, true);
            Place(background.rectTransform, new Vector2(0, 1), NewsPosition, NewsSize);
            var text = AddText("Text", background.transform, BodySize, TextAlignmentOptions.Center, Ink);
            text.fontStyle = FontStyles.Bold;
            text.enableAutoSizing = true;
            text.fontSizeMin = smallestText;
            text.fontSizeMax = BodySize;
            Stretch(text.rectTransform, inset);

            var group = background.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            var news = background.gameObject.AddComponent<FaanNews>();
            news.Configure(group, text);
            background.gameObject.SetActive(false);
            return news;
        }
    }
}
