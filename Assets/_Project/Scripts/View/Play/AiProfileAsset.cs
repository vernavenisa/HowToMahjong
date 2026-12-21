using Mahjong.AI;
using UnityEngine;

namespace Mahjong.View
{
    [CreateAssetMenu(menuName = "Mahjong/AI Profile")]
    public sealed class AiProfileAsset : ScriptableObject
    {
        [SerializeField] private string _displayName;
        [SerializeField] private bool _countsVisibleTiles;
        [SerializeField, Range(0, 1), Tooltip("Chance per hand of remembering the faan minimum.")] private float _minimumAwareness;
        [SerializeField, Range(0, 1)] private float _slipChance;
        [SerializeField, Range(0, 1), Tooltip("How much worse than the best discard a slip may be.")] private float _slipTolerance;
        [SerializeField, Range(0.5f, 2), Tooltip("Above 1 claims tiles too readily.")] private float _claimEagerness;
        [SerializeField, Range(0, 2), Tooltip("How reluctant it is to change plans.")] private float _planLoyalty;
        [SerializeField, Range(0, 1), Tooltip("How much bigger hands are worth chasing.")] private float _valueWeight;
        [SerializeField, Range(0, 1), Tooltip("How threatening an opponent must look before it defends.")] private float _defenceThreshold;
        [SerializeField, Range(0, 3)] private float _defenceWeight;
        [SerializeField, Range(0, 2), Tooltip("Extra care when ahead in the last round.")] private float _scoreCaution;

        public string DisplayName => _displayName;

        internal void Configure(string displayName, AiProfile profile)
        {
            _displayName = displayName;
            _countsVisibleTiles = profile.CountsVisibleTiles;
            _minimumAwareness = (float)profile.MinimumAwareness;
            _slipChance = (float)profile.SlipChance;
            _slipTolerance = (float)profile.SlipTolerance;
            _claimEagerness = (float)profile.ClaimEagerness;
            _planLoyalty = (float)profile.PlanLoyalty;
            _valueWeight = (float)profile.ValueWeight;
            _defenceThreshold = (float)profile.DefenceThreshold;
            _defenceWeight = (float)profile.DefenceWeight;
            _scoreCaution = (float)profile.ScoreCaution;
        }

        public AiProfile ToProfile() => new AiProfile(
            _countsVisibleTiles, _minimumAwareness, _slipChance, _slipTolerance, _claimEagerness,
            _planLoyalty, _valueWeight, _defenceThreshold, _defenceWeight, _scoreCaution);
    }
}
