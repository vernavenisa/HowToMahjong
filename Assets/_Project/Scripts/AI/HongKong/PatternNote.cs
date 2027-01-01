namespace Mahjong.AI.HongKong
{
    // Why a pattern has its status, or what it still needs.
    public enum PatternNote
    {
        None,
        PartOfAnother,
        TilesNeeded,
        KindNeeded,
        LostByCalling,
        LostByFlower,
        DrawTheFlower,
        MoreFlowers,
        DependsOnTheWin,
        CalledASet,
        HasChow,
        HasPung,
        HasOtherSet,
        HasAnySet,
        TilesGone,
        DrewFlower,
        TakenByAnother,
        TooLate
    }
}
