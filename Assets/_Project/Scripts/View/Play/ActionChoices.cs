using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    public static class ActionChoices
    {
        private const int KongSize = 4;

        public static IReadOnlyList<ActionChoice> For(IReadOnlyList<PlayerAction> legalActions, Tile? offered)
        {
            var chows = legalActions.OfType<ClaimMeldAction>().Where(claim => claim.Type == MeldType.Sequence).ToArray();
            var groups = legalActions.OfType<ClaimMeldAction>().Where(claim => claim.Type == MeldType.Group).ToArray();
            var kongs = legalActions.OfType<DeclareKongAction>().ToArray();

            return legalActions.OfType<DeclareWinAction>().Select(win => new ActionChoice(GameText.Win, win))
                .Concat(kongs.Select(kong => new ActionChoice(Named(GameText.Kong, kongs.Length, GameText.NameOf(kong.Kind)), kong)))
                .Concat(groups.OrderByDescending(claim => claim.FromHand.Count)
                    .Select(claim => new ActionChoice(claim.FromHand.Count + 1 == KongSize ? GameText.Kong : GameText.Pung, claim)))
                .Concat(chows.Select(claim => new ActionChoice(Named(GameText.Chow, chows.Length, RanksOf(claim, offered)), claim)))
                .Concat(legalActions.OfType<PassAction>().Select(pass => new ActionChoice(GameText.Pass, pass)))
                .ToArray();
        }

        private static string Named(string label, int choices, string detail) => choices > 1 ? $"{label} {detail}" : label;

        private static string RanksOf(ClaimMeldAction claim, Tile? offered)
        {
            var tiles = offered.HasValue ? claim.FromHand.Append(offered.Value) : claim.FromHand;
            return string.Join("-", tiles.Select(tile => tile.Kind.Rank).OrderBy(rank => rank));
        }
    }
}
