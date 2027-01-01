using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Mahjong.View.Editor.InterfaceBuilder;

namespace Mahjong.View.Editor
{
    // Creates cards that sit over the table, and the parts they share.
    internal static class CardBuilder
    {
        public const float Margin = 20;
        public const float TitleHeight = 32;
        public const float TileHeight = 44;
        public const float LabelHeight = 18;

        private static readonly Vector2 SettingsCard = new Vector2(380, 250);
        private static readonly Vector2 GlossaryCardSize = new Vector2(440, 270);
        private static readonly Vector2 LeaveButtonSize = new Vector2(120, 44);
        private static readonly Vector2 OpenButtonSize = new Vector2(88, 44);
        private static readonly Color TrackColor = new Color(0.35f, 0.42f, 0.50f);
        public static readonly Color ShadeColor = new Color(0, 0, 0, 0.6f);

        public static GlossaryCard AddGlossaryCard(Transform canvas, TileTheme theme, GlossaryAsset glossary)
        {
            const float meaningTop = Margin + TitleHeight + Margin / 2;
            const float meaningHeight = 90;
            const float tilesTop = meaningTop + meaningHeight + Margin / 2;
            var innerWidth = GlossaryCardSize.x - 2 * Margin;

            var (root, card) = AddCard("Glossary Card", canvas, GlossaryCardSize);
            var explainer = root.AddComponent<GlossaryCard>();
            var title = AddTitle(card, innerWidth, TextAlignmentOptions.Left);
            var tiles = AddTiles(card, theme, new Vector2(Margin, -tilesTop), new Vector2(innerWidth, TileHeight));
            var meaning = AddText("Meaning", card, BodySize, TextAlignmentOptions.TopLeft, Paper);
            Place(meaning.rectTransform, new Vector2(0, 1), new Vector2(Margin, -meaningTop), new Vector2(innerWidth, meaningHeight));
            var close = AddCloseButton(card);

            explainer.Configure(glossary, title, tiles, meaning, MakeTappable(meaning, explainer), close);
            root.SetActive(false);
            return explainer;
        }

        public static SettingsMenu AddSettings(Transform canvas, Transform safeArea)
        {
            const float rowTop = Margin + TitleHeight + Margin / 2;
            const float sliderTop = rowTop + Margin;
            const float sliderHeight = 24;
            const float endsTop = sliderTop + sliderHeight;
            const float toggleTop = endsTop + 2 * Margin;
            const float boxSize = 24;
            var innerWidth = SettingsCard.x - 2 * Margin;

            var open = AddButton("Settings", safeArea);
            Place((RectTransform)open.transform, Vector2.one, new Vector2(-8, -4), OpenButtonSize);

            var (root, card) = AddCard("Settings Card", canvas, SettingsCard);
            AddTitle(card, innerWidth, TextAlignmentOptions.Left).text = GameText.Settings;
            AddLine(card, GameText.Speed, BodySize, TextAlignmentOptions.TopLeft, new Vector2(Margin, -rowTop), innerWidth);
            var speed = AddSlider(card, new Vector2(Margin, -sliderTop), new Vector2(innerWidth, sliderHeight));
            AddLine(card, GameText.Slower, SmallSize, TextAlignmentOptions.TopLeft, new Vector2(Margin, -endsTop), innerWidth);
            AddLine(card, GameText.Faster, SmallSize, TextAlignmentOptions.TopRight, new Vector2(Margin, -endsTop), innerWidth);
            var labels = AddToggle(card, new Vector2(Margin, -toggleTop), new Vector2(innerWidth, boxSize), GameText.TileLabels);

            var menu = root.AddComponent<SettingsMenu>();
            var leave = AddButton("Leave", card);
            Place((RectTransform)leave.transform, Vector2.zero, new Vector2(Margin, Margin / 2), LeaveButtonSize);
            menu.Configure(open, speed, labels, AddCloseButton(card), leave);
            root.SetActive(false);
            return menu;
        }

        // The shade fills the screen, while the card stays clear of notches.
        public static (GameObject Root, Transform Card) AddCard(string name, Transform canvas, Vector2 size)
        {
            var shade = AddImage(name, canvas, ShadeColor, false);
            Stretch(shade.rectTransform);
            var area = AddRect("Safe Area", shade.transform);
            Stretch(area);
            area.gameObject.AddComponent<SafeArea>();

            var card = AddImage("Card", area, CardColor, true);
            Place(card.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            return (shade.gameObject, card.transform);
        }

        public static TMP_Text AddTitle(Transform card, float width, TextAlignmentOptions alignment)
        {
            var title = AddText("Title", card, TitleSize, alignment, Paper);
            Place(title.rectTransform, new Vector2(0, 1), new Vector2(Margin, -Margin / 2), new Vector2(width, TitleHeight));
            return title;
        }

        public static TileRow AddTiles(Transform card, TileTheme theme, Vector2 position, Vector2 size, GlossaryCard glossary = null)
        {
            var area = AddRect("Tiles", card);
            Place(area, new Vector2(0, 1), position, size);

            var tile = AddRect("Tile", area).gameObject.AddComponent<RawImage>();
            tile.raycastTarget = false;
            Place(tile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);

            var label = AddText("Label", area, SmallSize, TextAlignmentOptions.Center, Paper);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.zero;
            label.rectTransform.pivot = new Vector2(0.5f, 1);
            label.rectTransform.sizeDelta = new Vector2(0, LabelHeight);
            if (glossary != null) MakeTappable(label, glossary);

            var row = area.gameObject.AddComponent<TileRow>();
            row.Configure(theme, tile, label);
            return row;
        }

        public static TappableText MakeTappable(TMP_Text text, GlossaryCard glossary)
        {
            var tappable = text.gameObject.AddComponent<TappableText>();
            tappable.Configure(text, glossary);
            return tappable;
        }

        private static ActionButton AddCloseButton(Transform card)
        {
            var button = AddButton("Close", card);
            Place((RectTransform)button.transform, new Vector2(1, 0), new Vector2(-Margin, Margin / 2), new Vector2(OpenButtonSize.x + Margin, ButtonSize.y));
            return button;
        }

        private static void AddLine(Transform card, string text, float size, TextAlignmentOptions alignment, Vector2 position, float width)
        {
            var line = AddText(text, card, size, alignment, Paper);
            line.text = text;
            Place(line.rectTransform, new Vector2(0, 1), position, new Vector2(width, Margin));
        }

        private static Slider AddSlider(Transform card, Vector2 position, Vector2 size)
        {
            var slider = DefaultControls.CreateSlider(ControlSprites).GetComponent<Slider>();
            slider.name = "Speed";
            slider.transform.SetParent(card, false);
            Place((RectTransform)slider.transform, new Vector2(0, 1), position, size);
            slider.transform.GetChild(0).GetComponent<Image>().color = TrackColor;
            slider.fillRect.GetComponent<Image>().color = ButtonColor;
            slider.handleRect.sizeDelta = new Vector2(size.y, 0);
            return slider;
        }

        private static Toggle AddToggle(Transform card, Vector2 position, Vector2 size, string text)
        {
            var toggle = AddRect("Tile Labels", card).gameObject.AddComponent<Toggle>();
            Place((RectTransform)toggle.transform, new Vector2(0, 1), position, size);

            var box = AddImage("Box", toggle.transform, Paper, true);
            box.raycastTarget = true;
            Place(box.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(size.y, size.y));
            var check = AddImage("Check", box.transform, Ink, false);
            check.sprite = ControlSprites.checkmark;
            check.raycastTarget = false;
            Stretch(check.rectTransform);

            var label = AddText("Label", toggle.transform, BodySize, TextAlignmentOptions.Left, Paper);
            label.text = text;
            label.raycastTarget = true;
            Stretch(label.rectTransform);
            label.rectTransform.offsetMin = new Vector2(size.y + Margin / 2, 0);

            toggle.targetGraphic = box;
            toggle.graphic = check;
            return toggle;
        }
    }
}
