namespace Mahjong.Model
{
    internal interface IMatchRule
    {
        MatchPosition First(int firstDealer);
        MatchPosition? Next(MatchPosition current, HandOutcome outcome);
    }
}
