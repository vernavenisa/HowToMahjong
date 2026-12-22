using Mahjong.Model;

namespace Mahjong.View
{
    public readonly struct ActionChoice
    {
        public string Label { get; }
        public PlayerAction Action { get; }

        public ActionChoice(string label, PlayerAction action)
        {
            Label = label;
            Action = action;
        }
    }
}
