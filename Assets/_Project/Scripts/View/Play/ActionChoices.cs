using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    public static class ActionChoices
    {
        public static IReadOnlyList<ActionChoice> For(IReadOnlyList<PlayerAction> legalActions, Tile? offered)
        {
            var chows = legalActions.OfType<ClaimMeldAction>().Where(claim => claim.Type == MeldType.Sequence).ToArray();
            var groups = legalActions.OfType<ClaimMeldAction>().Where(claim => claim.Type == MeldType.Group).ToArray();
            var kongs = legalActions.OfType<DeclareKongAction>().ToArray();

            return legalActions.OfType<DeclareWinAction>().Select(win => new ActionChoice(GameText.Win, win))
                .Concat(kongs.Select(kong => new ActionChoice(Named(GameText.Kong, kongs.Length, GameText.NameOf(kong.Kind)), kong)))
                .Concat(groups.OrderByDescending(claim => claim.FromHand.Count)
                    .Select(claim => new ActionChoice(claim.FromHand.Count + 1 == MeldSizes.Kong ? GameText.Kong : GameText.Pung, claim)))
                .Concat(chows.Select(claim => new ActionChoice(Named(GameText.Chow, chows.Length, RanksOf(claim, offered)), claim)))
                .Concat(legalActions.OfType<PassAction>().Select(pass => new ActionChoice(GameText.Pass, pass)))
                .ToArray();
        }

        // The kinds of call on offer, each named once.
        public static IEnumerable<string> CallsIn(IReadOnlyList<PlayerAction> legalActions)
        {
            var groups = legalActions.OfType<ClaimMeldAction>().ToArray();
            if (legalActions.OfType<DeclareWinAction>().Any()) yield return GameText.Win;
            if (groups.Any(claim => claim.Type == MeldType.Group && claim.FromHand.Count + 1 == MeldSizes.Kong)) yield return GameText.Kong;
            if (groups.Any(claim => claim.Type == MeldType.Group && claim.FromHand.Count + 1 < MeldSizes.Kong)) yield return GameText.Pung;
            if (groups.Any(claim => claim.Type == MeldType.Sequence)) yield return GameText.Chow;
        }

        private static string Named(string label, int choices, string detail) => choices > 1 ? $"{label} {detail}" : label;

        private static string RanksOf(ClaimMeldAction claim, Tile? offered)
        {
            var tiles = offered.HasValue ? claim.FromHand.Append(offered.Value) : claim.FromHand;
            return string.Join("-", tiles.Select(tile => tile.Kind.Rank).OrderBy(rank => rank));
        }
    }
}
