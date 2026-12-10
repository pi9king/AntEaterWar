using System;
using AntEaterWar.Dice;

namespace AntEaterWar.Combat
{
    /// [2026-12-10 생성] 족보마다의 공격 방식. 전투와 화면이 같은 갈래를 쓴다 (기획서 D-45, D-90, D-91, D-112, 5절 '족보표', 개발규칙 4절 '상태')
    public static class HandAttacks
    {
        /// [2026-12-10 생성] 족보의 공격 모양. 스트레이트 셋은 직선, 플러시는 범위, 파이브 다이스는 연쇄, 나머지는 치기다. 정의되지 않은 족보는 거절한다
        public static AttackShape ShapeOf(Hand hand)
        {
            switch (hand)
            {
                case Hand.NoHand:
                case Hand.OnePair:
                case Hand.TwoPair:
                case Hand.Triple:
                case Hand.FullHouse:
                case Hand.FourDice:
                    return AttackShape.Strike;
                case Hand.SmallStraight:
                case Hand.LargeStraight:
                case Hand.StraightFlush:
                    return AttackShape.Line;
                case Hand.Flush:
                    return AttackShape.Area;
                case Hand.FiveDice:
                    return AttackShape.Chain;
                default:
                    throw new ArgumentOutOfRangeException(nameof(hand), hand, "정의되지 않은 족보다");
            }
        }
    }
}
