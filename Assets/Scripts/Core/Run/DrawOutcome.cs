using AntEaterWar.Dice;

namespace AntEaterWar.Run
{
    /// [2026-12-09 생성] 지금 확정하면 얻는 것. 족보, 개미핥기 ID, 계열, 별 수다 (기획서 D-66, D-104)
    public readonly struct DrawOutcome
    {
        /// [2026-12-09 생성] 족보
        public Hand Hand { get; }

        /// [2026-12-09 생성] 개미핥기 ID
        public string AnteaterId { get; }

        /// [2026-12-09 생성] 계열
        public Affinity Affinity { get; }

        /// [2026-12-09 생성] 별 수(0은 별 등급이 없는 족보)
        public int Stars { get; }

        /// [2026-12-09 생성] 값을 모두 받는다
        public DrawOutcome(Hand hand, string anteaterId, Affinity affinity, int stars)
        {
            Hand = hand;
            AnteaterId = anteaterId;
            Affinity = affinity;
            Stars = stars;
        }
    }
}
