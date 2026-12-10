using System;
using AntEaterWar.Dice;

namespace AntEaterWar.Combat
{
    /// [2026-12-10 생성] 족보 하나의 능력치. 어느 값을 쓰는지는 족보의 공격 방식(HandAttacks.ShapeOf)이 정하고, 쓰지 않는 값은 보지 않는다. 값은 수치 에셋이 채운다 (기획서 5절 '족보표', '전투 수치', 개발규칙 6절)
    [Serializable]
    public sealed class HandStats
    {
        /// [2026-12-10 생성] 족보
        public Hand Hand;

        /// [2026-12-10 생성] 타격 한 번의 공격력. 범위 공격(플러시)은 초당 피해다
        public double Damage;

        /// [2026-12-10 생성] 대상 하나에 연달아 치는 횟수. 범위 공격은 쓰지 않는다
        public int Hits;

        /// [2026-12-10 생성] 한 번에 치는 대상의 수. 치기 공격만 쓴다
        public int Targets;

        /// [2026-12-10 생성] 공격 주기(초). 범위 공격은 끊이지 않아 쓰지 않는다
        public double Period;

        /// [2026-12-10 생성] 사거리. 범위 공격은 범위의 반지름이다
        public double Range;

        /// [2026-12-10 생성] 직선의 길이. 직선 공격만 쓴다 (D-112)
        public double LineLength;

        /// [2026-12-10 생성] 직선이 꿰뚫는 개미의 최대 수. 0이면 직선 위의 개미를 모두 꿰뚫는다. 직선 공격만 쓴다
        public int Pierce;

        /// [2026-12-10 생성] 느려지는 비율(0 이상 1 미만). 범위 공격은 범위 안에 있는 동안, 직선 공격은 SlowSeconds 동안이다 (D-113)
        public double SlowRatio;

        /// [2026-12-10 생성] 직선 공격의 감속이 가는 시간(초). 0이면 감속이 없다
        public double SlowSeconds;

        /// [2026-12-10 생성] 맞은 개미의 받는 피해가 느는 비율. 치기 공격만 쓴다 (D-116)
        public double VulnerabilityRatio;

        /// [2026-12-10 생성] 받는 피해 증가가 가는 시간(초). 0이면 걸지 않는다 (D-116)
        public double VulnerabilitySeconds;

        /// [2026-12-10 생성] 연쇄가 옮겨 가는 거리. 연쇄 공격만 쓴다 (D-91)
        public double ChainRange;

        /// [2026-12-10 생성] 옮겨 간 개미가 받는 공격력의 비율 (D-91)
        public double ChainDamageRatio;

        /// [2026-12-10 생성] 연쇄를 받은 개미의 방어력을 깎는 비율. 방어력 값에서 이 비율만큼 깎는다 (D-114)
        public double ChainArmorCut;

        /// [2026-12-10 생성] 연쇄가 옮겨 가는 개미의 최대 수(첫 대상은 세지 않는다) (D-91)
        public int ChainJumps;
    }
}
