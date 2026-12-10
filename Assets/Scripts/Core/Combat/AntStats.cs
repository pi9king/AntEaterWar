using System;

namespace AntEaterWar.Combat
{
    /// [2026-12-10 생성] 개미 크기 하나의 능력치. 값은 수치 에셋이 채운다 (기획서 5절 '전투 수치', 개발규칙 6절)
    [Serializable]
    public sealed class AntStats
    {
        /// [2026-12-10 생성] 크기
        public AntSize Size;

        /// [2026-12-10 생성] 웨이브 1의 체력. 웨이브마다 체력의 증가를 곱한다
        public double Health;

        /// [2026-12-10 생성] 초당 걷는 거리(판 좌표의 px)
        public double Speed;

        /// [2026-12-10 생성] 방어력. 받는 피해를 이 비율만큼 줄인다(0 이상 1 미만) (D-94)
        public double Armor;

        /// [2026-12-10 생성] 잡으면 주는 간식
        public int Snacks;

        /// [2026-12-10 생성] 집에 닿으면 깎는 집의 체력
        public int HouseDamage;

        /// [2026-12-10 생성] 웨이브 점수. 웨이브 점수를 이 값으로 나눠 마릿수를 정한다
        public int WaveScore;

        /// [2026-12-10 생성] 직선 공격의 판정 반지름 (작업계획 2단계 '모델이 잡은 것'의 '직선의 판정')
        public double HitRadius;
    }
}
