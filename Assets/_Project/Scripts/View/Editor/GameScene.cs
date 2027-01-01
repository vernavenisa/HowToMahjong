using UnityEngine;

namespace Mahjong.View.Editor
{
    internal static class GameScene
    {
        public static void AddContents(TableView table, TileTheme theme)
        {
            var safeArea = InterfaceBuilder.CreateCanvas();
            var canvas = safeArea.parent;
            var glossary = CardBuilder.AddGlossaryCard(canvas, theme, PlayAssets.LoadGlossary());
            var panels = InterfaceBuilder.AddPlayerPanels(safeArea);
            var actionBar = InterfaceBuilder.AddActionBar(safeArea);
            var message = InterfaceBuilder.AddMessageBanner(safeArea, glossary);
            var round = InterfaceBuilder.AddRoundPanel(safeArea);
            var faanTray = TrayBuilder.AddFaanTray(safeArea, glossary);
            var handSummary = ResultsBuilder.AddHandSummary(canvas, theme, glossary);
            var matchSummary = ResultsBuilder.AddMatchSummary(canvas);
            var settings = CardBuilder.AddSettings(canvas, safeArea);
            glossary.transform.SetAsLastSibling();

            var game = new GameObject("Game");
            var human = game.AddComponent<HumanPlayer>();
            human.Configure(table, actionBar, message);
            game.AddComponent<MatchController>().Configure(
                PlayAssets.CreateOpponents(), PlayAssets.LoadPacing(), table, human, panels, round,
                PlayAssets.LoadPatterns(), handSummary, matchSummary, settings, glossary, faanTray);
        }
    }
}
