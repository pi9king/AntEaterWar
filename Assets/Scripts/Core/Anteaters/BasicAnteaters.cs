using System;
using System.Collections.Generic;
using AntEaterWar.Dice;

namespace AntEaterWar.Anteaters
{
    /// [2026-12-09 생성] 족보마다 하나인 기본 개미핥기의 ID 11종. 한번 쓴 ID는 바꾸거나 재사용하지 않는다 (기획서 D-105, 개발규칙 6절)
    public static class BasicAnteaters
    {
        private static readonly string[] IdsByHand =
        {
            "basic_no_hand",
            "basic_one_pair",
            "basic_two_pair",
            "basic_triple",
            "basic_small_straight",
            "basic_full_house",
            "basic_large_straight",
            "basic_flush",
            "basic_four_dice",
            "basic_five_dice",
            "basic_straight_flush",
        };

        /// [2026-12-09 생성] 족보 순서(낮은 족보부터)의 ID
        public static IReadOnlyList<string> Ids => IdsByHand;

        /// [2026-12-09 생성] 족보의 개미핥기 ID. 정의되지 않은 족보는 거절한다
        public static string IdOf(Hand hand)
        {
            if (!Enum.IsDefined(typeof(Hand), hand))
            {
                throw new ArgumentOutOfRangeException(nameof(hand), hand, "정의되지 않은 족보다");
            }

            return IdsByHand[(int)hand];
        }

        /// [2026-12-09 생성] 개미핥기 ID의 족보. 모르는 ID는 거절한다
        public static Hand HandOf(string anteaterId)
        {
            var index = Array.IndexOf(IdsByHand, anteaterId);
            if (index < 0)
            {
                throw new ArgumentException($"모르는 개미핥기 ID다: {anteaterId ?? "(없음)"}", nameof(anteaterId));
            }

            return (Hand)index;
        }
    }
}
