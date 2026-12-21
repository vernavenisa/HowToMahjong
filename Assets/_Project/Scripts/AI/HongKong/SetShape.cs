using System;

namespace Mahjong.AI.HongKong
{
    [Flags]
    public enum SetShape
    {
        Sequences = 1,
        Groups = 2,
        Any = Sequences | Groups
    }
}
