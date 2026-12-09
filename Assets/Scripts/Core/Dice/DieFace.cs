using System;

namespace AntEaterWar.Dice
{
    /// [2026-12-09 생성] 굴린 주사위 하나의 면. 눈(1~6)과 문양이다 (기획서 D-23)
    public readonly struct DieFace
    {
        /// [2026-12-09 생성] 가장 작은 눈
        public const int MinPips = 1;

        /// [2026-12-09 생성] 가장 큰 눈
        public const int MaxPips = 6;

        /// [2026-12-09 생성] 눈(1~6)
        public int Pips { get; }

        /// [2026-12-09 생성] 문양
        public Affinity Affinity { get; }

        /// [2026-12-09 생성] 1~6 밖의 눈과 정의되지 않은 문양을 거절한다
        public DieFace(int pips, Affinity affinity)
        {
            if (pips < MinPips || pips > MaxPips)
            {
                throw new ArgumentOutOfRangeException(nameof(pips), pips, "눈은 1~6이어야 한다");
            }

            if (!Enum.IsDefined(typeof(Affinity), affinity))
            {
                throw new ArgumentOutOfRangeException(nameof(affinity), affinity, "정의되지 않은 문양이다");
            }

            Pips = pips;
            Affinity = affinity;
        }
    }
}
