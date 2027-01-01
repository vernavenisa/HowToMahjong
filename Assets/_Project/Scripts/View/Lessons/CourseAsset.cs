using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mahjong.View
{
    [CreateAssetMenu(menuName = "Mahjong/Course")]
    public sealed class CourseAsset : ScriptableObject
    {
        [SerializeField] private LessonPart[] _parts;

        public IReadOnlyList<LessonPart> Parts => _parts;

        internal void Configure(IEnumerable<LessonPart> parts) => _parts = parts.ToArray();
    }
}
