using System;

namespace AntEaterWar
{
    /// [2026-12-09 생성] 실제 게임이 쓰는 난수. PCG32(PCG-XSH-RR 64/32)이고 상태를 꺼내고 되돌릴 수 있다
    public sealed class Pcg32Random : IRandom
    {
        private const ulong Multiplier = 6364136223846793005UL;

        private ulong _state;
        private readonly ulong _increment;

        /// [2026-12-09 생성] 씨앗과 수열의 갈래로 시작한다. PCG 공개 구현의 pcg32_srandom_r과 같다
        public Pcg32Random(ulong seed, ulong sequence = 0)
        {
            _increment = (sequence << 1) | 1UL;
            _state = 0;
            NextUInt();
            _state = unchecked(_state + seed);
            NextUInt();
        }

        /// [2026-12-09 생성] 꺼내 둔 상태에서 이어 간다. 증분이 짝수면 거절한다
        public Pcg32Random(RandomState state)
        {
            if ((state.Increment & 1UL) == 0)
            {
                throw new ArgumentException($"난수 상태의 증분은 홀수여야 한다 (값 {state.Increment})", nameof(state));
            }

            _state = state.State;
            _increment = state.Increment;
        }

        /// [2026-12-09 생성] 지금 상태를 값으로 꺼낸다
        public RandomState State => new RandomState { State = _state, Increment = _increment };

        /// [2026-12-09 생성] 32비트 수 하나를 낸다
        public uint NextUInt()
        {
            var old = _state;
            _state = unchecked(old * Multiplier + _increment);
            var xorShifted = (uint)(((old >> 18) ^ old) >> 27);
            var rotation = (int)(old >> 59);
            return (xorShifted >> rotation) | (xorShifted << (-rotation & 31));
        }

        /// [2026-12-09 생성] 0 이상 maxExclusive 미만의 정수를 치우침 없이 낸다. 남는 아래쪽 값을 버리고 다시 뽑는다(pcg32_boundedrand_r)
        public int Next(int maxExclusive)
        {
            if (maxExclusive <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), maxExclusive, "상한은 1 이상이어야 한다");
            }

            var bound = (uint)maxExclusive;
            var threshold = unchecked(0u - bound) % bound;
            while (true)
            {
                var value = NextUInt();
                if (value >= threshold)
                {
                    return (int)(value % bound);
                }
            }
        }
    }
}
