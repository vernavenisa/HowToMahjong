using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Mahjong.View.Editor
{
    // Creates the on-screen interface. Sizes are in points on the phone in PhoneFrame.
    internal static class InterfaceBuilder
    {
        private static readonly Vector2 PanelSize = new Vector2(124, 40);
        public static readonly Vector2 ButtonSize = new Vector2(80, 44);
        private static readonly Vector2 CallSize = new Vector2(104, 34);
        private const float ButtonGap = 10;
        public const float TitleSize = 24;
        public const float BodySize = 14;
        public const float SmallSize = 12;
        private const float ButtonTextSize = 16;

        public static readonly Color Paper = new Color(0.98f, 0.95f, 0.88f);
        public static readonly Color Ink = new Color(0.13f, 0.12f, 0.12f);
        public static readonly Color ButtonColor = new Color(0.96f, 0.80f, 0.45f);
        public static readonly Color CardColor = new Color(0.07f, 0.11f, 0.16f);
        private static readonly Color SpeechColor = new Color(0.98f, 0.95f, 0.88f);
        private static readonly Color SpeechInk = new Color(0.69f, 0.13f, 0.13f);
        private static readonly Color PanelColor = new Color(0.05f, 0.09f, 0.13f, 0.75f);

        public static DefaultControls.Resources ControlSprites => new DefaultControls.Resources
        {
            standard = LoadSprite("UISprite"),
            background = LoadSprite("Background"),
            knob = LoadSprite("Knob"),
            checkmark = LoadSprite("Checkmark")
        };

        public static Transform CreateCanvas()
        {
            var canvasObject = new GameObject("Interface", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = PhoneFrame.Size;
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
            Place(bar, new Vector2(1, 0), new Vector2(-8, 83), new Vector2(PhoneFrame.Size.x / 2, ButtonSize.y));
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

        // Fills the space between the four discard areas.
        public static MessageBanner AddMessageBanner(Transform parent, GlossaryCard glossary)
        {
            const float borderWidth = 2;
            const float padding = 6;
            const float smallestText = 12;
            const float largestText = 15;

            var border = AddImage("Message", parent, CardColor, true);
            Place(border.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 36), new Vector2(236, 52));
            var background = AddImage("Background", border.transform, CardColor, true);
            Stretch(background.rectTransform, borderWidth);

            var text = AddText("Text", background.transform, largestText, TextAlignmentOptions.Center, Paper);
            text.enableAutoSizing = true;
            text.fontSizeMin = smallestText;
            text.fontSizeMax = largestText;
            Stretch(text.rectTransform, padding);
            CardBuilder.MakeTappable(text, glossary);

            var banner = border.gameObject.AddComponent<MessageBanner>();
            banner.Configure(border, text);
            return banner;
        }

        public static RoundPanel AddRoundPanel(Transform parent)
        {
            var background = AddImage("Round", parent, PanelColor, true);
            Place(background.rectTransform, new Vector2(0, 1), new Vector2(8, -4), PanelSize);
            var (round, tilesLeft) = AddTwoLines(background.transform);

            var panel = background.gameObject.AddComponent<RoundPanel>();
            panel.Configure(round, tilesLeft);
            return panel;
        }

        private static PlayerPanel AddPlayerPanel(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 callSide)
        {
            var background = AddImage(name, parent, PanelColor, true);
            Place(background.rectTransform, anchor, position, PanelSize);

            var (title, details) = AddTwoLines(background.transform);

            var call = AddCallBubble(background.transform, callSide);

            var panel = background.gameObject.AddComponent<PlayerPanel>();
            panel.Configure(background, title, details, call);
            return panel;
        }

        // Shaped like speech, so it is never mistaken for a button. The tail points at the player.
        private static CallBubble AddCallBubble(Transform panel, Vector2 side)
        {
            const float tailSize = 12;
            const float textSize = 18;
            const float roundness = 0.5f;
            const float quarterTurn = 45;

            var bubble = AddImage("Call", panel, SpeechColor, true);
            bubble.pixelsPerUnitMultiplier = roundness;
            Place(bubble.rectTransform, new Vector2(0.5f, 0.5f), side * ((PanelSize.y + CallSize.y) / 2 + tailSize), CallSize);

            var tail = AddImage("Tail", bubble.transform, SpeechColor, false);
            tail.raycastTarget = false;
            Place(tail.rectTransform, new Vector2(0.5f, 0.5f), -side * CallSize.y / 2, new Vector2(tailSize, tailSize));
            tail.rectTransform.localRotation = Quaternion.Euler(0, 0, quarterTurn);

            var text = AddText("Text", bubble.transform, textSize, TextAlignmentOptions.Center, SpeechInk);
            text.fontStyle = FontStyles.Bold;
            Stretch(text.rectTransform);

            var call = bubble.gameObject.AddComponent<CallBubble>();
            call.Configure(text);
            bubble.gameObject.SetActive(false);
            return call;
        }

        private static (TMP_Text Top, TMP_Text Bottom) AddTwoLines(Transform panel)
        {
            var top = AddText("Top", panel, BodySize, TextAlignmentOptions.Left, Paper);
            Place(top.rectTransform, new Vector2(0, 1), new Vector2(8, -3), new Vector2(112, 18));
            var bottom = AddText("Bottom", panel, SmallSize, TextAlignmentOptions.Left, Paper);
            Place(bottom.rectTransform, new Vector2(0, 0), new Vector2(8, 3), new Vector2(112, 16));
            return (top, bottom);
        }

        public static ActionButton AddButton(string name, Transform parent)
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

        public static Image AddImage(string name, Transform parent, Color color, bool isRounded)
        {
            var image = AddRect(name, parent).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = !isRounded;
            if (!isRounded) return image;

            image.sprite = LoadSprite("UISprite");
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 0.6f;
            return image;
        }

        private static Sprite LoadSprite(string name) => AssetDatabase.GetBuiltinExtraResource<Sprite>($"UI/Skin/{name}.psd");

        public static TextMeshProUGUI AddText(string name, Transform parent, float size, TextAlignmentOptions alignment, Color color)
        {
            var text = AddRect(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
            text.fontSize = size;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }

        public static RectTransform AddRect(string name, Transform parent)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            return rect;
        }

        public static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        public static void Stack(RectTransform area, float gap)
        {
            var stack = area.gameObject.AddComponent<VerticalLayoutGroup>();
            stack.spacing = gap;
            stack.childControlWidth = true;
            stack.childControlHeight = true;
            stack.childForceExpandHeight = false;
        }

        public static void Stretch(RectTransform rect, float inset = 0)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.one * inset;
            rect.offsetMax = Vector2.one * -inset;
        }
    }
}
