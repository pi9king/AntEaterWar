using System;

namespace AntEaterWar.Dice
{
    /// [2026-12-09 생성] 족보 하나의 별 등급 구간
    [Serializable]
    public sealed class StarBand
    {
        /// [2026-12-09 생성] 구간을 쓰는 족보
        public Hand Hand;

        /// [2026-12-09 생성] 별 2개가 시작하는 눈의 합. 이보다 작으면 별 1개다
        public int TwoStarsFrom;

        /// [2026-12-09 생성] 별 3개가 시작하는 눈의 합
        public int ThreeStarsFrom;
    }
}
