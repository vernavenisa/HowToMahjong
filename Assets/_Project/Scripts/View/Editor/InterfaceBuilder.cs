using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Mahjong.View.Editor
{
    // Creates the on-screen interface. Sizes are in points on a 844 by 390 phone.
    internal static class InterfaceBuilder
    {
        private static readonly Vector2 PhoneSize = new Vector2(844, 390);
        private static readonly Vector2 PanelSize = new Vector2(124, 40);
        private static readonly Vector2 ButtonSize = new Vector2(80, 44);
        private static readonly Vector2 SummarySize = new Vector2(360, 250);
        private static readonly Vector2 CallSize = new Vector2(92, 28);
        private const float ButtonGap = 10;
        private const float TitleSize = 24;
        private const float BodySize = 14;
        private const float SmallSize = 12;
        private const float ButtonTextSize = 16;

        private static readonly Color Paper = new Color(0.98f, 0.95f, 0.88f);
        private static readonly Color Ink = new Color(0.13f, 0.12f, 0.12f);
        private static readonly Color ButtonColor = new Color(0.96f, 0.80f, 0.45f);
        private static readonly Color PanelColor = new Color(0.05f, 0.09f, 0.13f, 0.75f);
        private static readonly Color SummaryColor = new Color(0.07f, 0.11f, 0.16f, 0.96f);
        private static readonly Color ShadeColor = new Color(0, 0, 0, 0.45f);

        public static Transform CreateCanvas()
        {
            var canvasObject = new GameObject("Interface", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = PhoneSize;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var safeArea = AddRect("Safe Area", canvasObject.transform);
            Stretch(safeArea);
            safeArea.gameObject.AddComponent<SafeArea>();
            return safeArea;
        }

        public static PlayerPanel[] AddPlayerPanels(Transform parent) => new[]
        {
            AddPlayerPanel("You", parent, new Vector2(0, 0), new Vector2(8, 86), new Vector2(0, 1)),
            AddPlayerPanel("Right Player", parent, new Vector2(1, 0.5f), new Vector2(-8, 40), new Vector2(0, -1)),
            AddPlayerPanel("Far Player", parent, new Vector2(0.5f, 1), new Vector2(206, -4), new Vector2(0, -1)),
            AddPlayerPanel("Left Player", parent, new Vector2(0, 0.5f), new Vector2(8, 40), new Vector2(0, -1))
        };

        public static ActionBar AddActionBar(Transform parent)
        {
            var bar = AddRect("Action Bar", parent);
            Place(bar, new Vector2(1, 0), new Vector2(-8, 83), new Vector2(PhoneSize.x / 2, ButtonSize.y));
            var row = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = ButtonGap;
            row.childAlignment = TextAnchor.MiddleRight;
            row.childControlWidth = true;
            row.childControlHeight = true;
            row.childForceExpandWidth = false;

            var button = AddButton("Action", bar);
            var size = button.gameObject.AddComponent<LayoutElement>();
            size.minWidth = ButtonSize.x;
            size.preferredHeight = ButtonSize.y;
            button.gameObject.SetActive(false);

            var actionBar = bar.gameObject.AddComponent<ActionBar>();
            actionBar.Configure(button);
            return actionBar;
        }

        public static TMP_Text AddPrompt(Transform parent)
        {
            var prompt = AddText("Prompt", parent, SmallSize, TextAlignmentOptions.BottomLeft, Paper);
            Place(prompt.rectTransform, new Vector2(0, 0), new Vector2(140, 86), new Vector2(120, 50));
            return prompt;
        }

        public static HandSummary AddSummary(Transform parent)
        {
            var shade = AddImage("Hand Summary", parent, ShadeColor, false);
            Stretch(shade.rectTransform);

            var card = AddImage("Card", shade.transform, SummaryColor, true);
            Place(card.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, SummarySize);

            var title = AddText("Title", card.transform, TitleSize, TextAlignmentOptions.Center, Paper);
            Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -14), new Vector2(330, 32));
            var detail = AddText("Detail", card.transform, BodySize, TextAlignmentOptions.Center, ButtonColor);
            Place(detail.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -50), new Vector2(330, 22));
            var payments = AddText("Payments", card.transform, BodySize, TextAlignmentOptions.Center, Paper);
            Place(payments.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -8), new Vector2(330, 90));
            var button = AddButton("Continue", card.transform);
            Place((RectTransform)button.transform, new Vector2(0.5f, 0), new Vector2(0, 14), new Vector2(150, ButtonSize.y));

            var summary = shade.gameObject.AddComponent<HandSummary>();
            summary.Configure(title, detail, payments, button);
            shade.gameObject.SetActive(false);
            return summary;
        }

        private static PlayerPanel AddPlayerPanel(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 callSide)
        {
            var background = AddImage(name, parent, PanelColor, true);
            Place(background.rectTransform, anchor, position, PanelSize);

            var title = AddText("Name", background.transform, BodySize, TextAlignmentOptions.Left, Paper);
            Place(title.rectTransform, new Vector2(0, 1), new Vector2(8, -3), new Vector2(112, 18));
            var details = AddText("Details", background.transform, SmallSize, TextAlignmentOptions.Left, Paper);
            Place(details.rectTransform, new Vector2(0, 0), new Vector2(8, 3), new Vector2(112, 16));

            var bubble = AddImage("Call", background.transform, ButtonColor, true);
            Place(bubble.rectTransform, new Vector2(0.5f, 0.5f), callSide * (PanelSize.y + CallSize.y + ButtonGap) / 2, CallSize);
            var call = AddText("Text", bubble.transform, ButtonTextSize, TextAlignmentOptions.Center, Ink);
            Stretch(call.rectTransform);
            bubble.gameObject.SetActive(false);

            var panel = background.gameObject.AddComponent<PlayerPanel>();
            panel.Configure(background, title, details, call);
            return panel;
        }

        private static ActionButton AddButton(string name, Transform parent)
        {
            var background = AddImage(name, parent, ButtonColor, true);
            background.raycastTarget = true;
            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;

            const float sidePadding = 10;
            var row = background.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.padding = new RectOffset((int)sidePadding, (int)sidePadding, 0, 0);
            row.childAlignment = TextAnchor.MiddleCenter;
            row.childControlWidth = true;
            row.childControlHeight = true;
            var label = AddText("Label", background.transform, ButtonTextSize, TextAlignmentOptions.Center, Ink);

            var actionButton = background.gameObject.AddComponent<ActionButton>();
            actionButton.Configure(button, label);
            return actionButton;
        }

        private static Image AddImage(string name, Transform parent, Color color, bool isRounded)
        {
            const string roundedSprite = "UI/Skin/UISprite.psd";
            var image = AddRect(name, parent).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = !isRounded;
            if (!isRounded) return image;

            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(roundedSprite);
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 0.6f;
            return image;
        }

        private static TextMeshProUGUI AddText(string name, Transform parent, float size, TextAlignmentOptions alignment, Color color)
        {
            var text = AddRect(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
            text.fontSize = size;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }

        private static RectTransform AddRect(string name, Transform parent)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            return rect;
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
