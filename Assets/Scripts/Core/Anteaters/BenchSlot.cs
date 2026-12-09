using System;
using AntEaterWar.Dice;

namespace AntEaterWar.Anteaters
{
    /// [2026-12-09 생성] 대기석의 칸 하나. 열쇠는 (개미핥기 ID, 계열, 별)이고 같은 열쇠는 수량으로 쌓인다 (기획서 D-31, D-48)
    [Serializable]
    public struct BenchSlot
    {
        /// [2026-12-09 생성] 개미핥기 ID
        public string AnteaterId;

        /// [2026-12-09 생성] 계열
        public Affinity Affinity;

        /// [2026-12-09 생성] 별 수(0은 별 등급이 없는 족보)
        public int Stars;

        /// [2026-12-09 생성] 쌓인 수량
        public int Count;
    }
}
