using TMPro;
using UnityEngine;
using static Mahjong.View.Editor.InterfaceBuilder;

namespace Mahjong.View.Editor
{
    internal static class StartScene
    {
        private const float NameSize = 40;
        private const float ChoiceTextSize = 22;

        private static readonly Vector2 NamePlace = new Vector2(0, 92);
        private static readonly Vector2 NameArea = new Vector2(500, 60);
        private static readonly Vector2 ChoiceSize = new Vector2(250, 84);
        private static readonly Vector2 ChoicePlace = new Vector2(138, -6);
        private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        public static void AddContents(TableView table, TileTheme theme)
        {
            var safeArea = CreateCanvas();
            var canvas = safeArea.parent;
            var shade = AddImage("Shade", canvas, CardBuilder.ShadeColor, false);
            Stretch(shade.rectTransform);
            shade.transform.SetAsFirstSibling();

            var title = AddText("Name", safeArea, NameSize, TextAlignmentOptions.Center, Paper);
            title.text = "How To Mahjong";
            Place(title.rectTransform, Middle, NamePlace, NameArea);

            var learn = AddChoice("Learn", safeArea, new Vector2(-ChoicePlace.x, ChoicePlace.y));
            var play = AddChoice("Play", safeArea, ChoicePlace);
            var settings = CardBuilder.AddSettings(canvas, safeArea);

            new GameObject("Start Screen").AddComponent<StartScreen>().Configure(learn, play, settings, PlayAssets.LoadPacing(), table);
        }

        private static ActionButton AddChoice(string name, Transform parent, Vector2 place)
        {
            var button = AddButton(name, parent);
            Place((RectTransform)button.transform, Middle, place, ChoiceSize);
            button.GetComponentInChildren<TMP_Text>().fontSize = ChoiceTextSize;
            return button;
        }
    }
}
