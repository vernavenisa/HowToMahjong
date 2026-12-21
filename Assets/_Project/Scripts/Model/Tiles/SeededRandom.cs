using System;

namespace Mahjong.Model
{
    // SplitMix64: unlike System.Random, its sequence is identical on every runtime.
    public sealed class SeededRandom : IRandomSource
    {
        private const ulong Increment = 0x9E3779B97F4A7C15;
        private const ulong FirstMultiplier = 0xBF58476D1CE4E5B9;
        private const ulong SecondMultiplier = 0x94D049BB133111EB;
        private const int FirstShift = 30;
        private const int SecondShift = 27;
        private const int ThirdShift = 31;

        private ulong _state;

        public SeededRandom(ulong seed)
        {
            _state = seed;
        }

        public int Next(int exclusiveMax)
        {
            if (exclusiveMax <= 0) throw new ArgumentOutOfRangeException(nameof(exclusiveMax));

            var range = (ulong)exclusiveMax;
            var unbiasedLimit = ulong.MaxValue - ulong.MaxValue % range;

            ulong value;
            do
            {
                value = NextValue();
            } while (value >= unbiasedLimit);

            return (int)(value % range);
        }

        private ulong NextValue()
        {
            unchecked
            {
                _state += Increment;
                var value = _state;
                value = (value ^ (value >> FirstShift)) * FirstMultiplier;
                value = (value ^ (value >> SecondShift)) * SecondMultiplier;
                return value ^ (value >> ThirdShift);
            }
        }
    }
}
