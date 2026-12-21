using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.Tests
{
    internal static class TestMelds
    {
        public static List<Meld> Exposed(string notation) =>
            notation.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(set => FromKinds(TileNotation.Kinds(set)))
                .ToList();

        private static Meld FromKinds(IReadOnlyList<TileKind> kinds)
        {
            var type = kinds.Distinct().Count() == 1 ? MeldType.Group : MeldType.Sequence;
            return new Meld(type, kinds[0], kinds.Select((kind, index) => new Tile(index, kind)).ToArray(), true, null);
        }
    }
}
