using System;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class Opponent
    {
        [SerializeField] private string _name;
        [SerializeField] private AiProfileAsset _profile;

        public string Name => _name;
        public AiProfileAsset Profile => _profile;

        public Opponent(string name, AiProfileAsset profile)
        {
            _name = name;
            _profile = profile;
        }
    }
}
