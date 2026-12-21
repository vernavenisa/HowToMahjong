namespace Mahjong.AI
{
    public sealed class HandMemory
    {
        public bool RespectsMinimum { get; }
        public string CommittedPlan { get; set; }

        public HandMemory(bool respectsMinimum)
        {
            RespectsMinimum = respectsMinimum;
        }
    }
}
