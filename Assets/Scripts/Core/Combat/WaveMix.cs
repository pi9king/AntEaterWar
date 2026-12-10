using System;

namespace AntEaterWar.Combat
{
    /// [2026-12-10 생성] 한 웨이브의 점수를 크기마다 나누는 비율(%). 합이 100이다 (기획서 5절 '전투 수치')
    [Serializable]
    public struct WaveMix
    {
        /// [2026-12-10 생성] 소형의 비율
        public int Small;

        /// [2026-12-10 생성] 중형의 비율
        public int Medium;

        /// [2026-12-10 생성] 대형의 비율
        public int Large;

        /// [2026-12-10 생성] 크기의 비율. 정의되지 않은 크기는 거절한다
        public int PercentOf(AntSize size)
        {
            switch (size)
            {
                case AntSize.Small:
                    return Small;
                case AntSize.Medium:
                    return Medium;
                case AntSize.Large:
                    return Large;
                default:
                    throw new ArgumentOutOfRangeException(nameof(size), size, "정의되지 않은 크기다");
            }
        }
    }
}
