using Mahjong.Model;

namespace Mahjong.AI.HongKong
{
    public sealed class HandPlan
    {
        public const string AnyHand = "hk.any-hand";

        public string Id { get; }
        public HandForm Form { get; }
        public SetShape Shape { get; }
        public int Suits { get; }
        public bool AllowsHonors { get; }
        public int RequiredHonors { get; }
        public int Faan { get; }
        public string Key => $"{Id}/{Suits}";

        public HandPlan(string id, HandForm form, SetShape shape, int suits, bool allowsHonors, int requiredHonors, int faan)
        {
            Id = id;
            Form = form;
            Shape = shape;
            Suits = suits;
            AllowsHonors = allowsHonors;
            RequiredHonors = requiredHonors;
            Faan = faan;
        }
    }
}
