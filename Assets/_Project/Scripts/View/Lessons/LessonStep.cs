using System;
using UnityEngine;

namespace Mahjong.View
{
    // One screen of a lesson. Tiles are written in the glossary's short codes.
    [Serializable]
    public sealed class LessonStep
    {
        [SerializeField, TextArea] private string _text;
        [SerializeField] private LessonActivity _activity;
        [SerializeField, Tooltip("What the player should do.")] private string _prompt = string.Empty;
        [SerializeField, Tooltip("Shown once the player has done it.")] private string _praise = string.Empty;
        [SerializeField] private string _tiles = string.Empty;
        [SerializeField, Tooltip("The tiles to tap.")] private string _wanted = string.Empty;
        [SerializeField] private LessonTable _table;

        public string Text => _text;
        public LessonActivity Activity => _activity;
        public string Prompt => _prompt;
        public string Praise => _praise;
        public string Tiles => _tiles;
        public string Wanted => _wanted;
        public LessonTable Table => _table;

        private LessonStep(string text, LessonActivity activity)
        {
            _text = text;
            _activity = activity;
        }

        public static LessonStep Read(string text, string tiles = "", LessonTable table = LessonTable.Empty) =>
            new LessonStep(text, LessonActivity.Read) { _tiles = tiles, _table = table };

        public static LessonStep TapTiles(string text, string prompt, string tiles, string wanted, string praise) =>
            new LessonStep(text, LessonActivity.TapTiles) { _prompt = prompt, _tiles = tiles, _wanted = wanted, _praise = praise };

        public static LessonStep TurnOver(string text, string prompt, string tile, string praise) =>
            new LessonStep(text, LessonActivity.TurnOver) { _prompt = prompt, _tiles = tile, _praise = praise };

        public static LessonStep TapHand(string text, string prompt, string praise) =>
            new LessonStep(text, LessonActivity.TapHand) { _prompt = prompt, _praise = praise, _table = LessonTable.Hands };
    }
}
