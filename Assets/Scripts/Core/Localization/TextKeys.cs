using System;
using AntEaterWar.Anteaters;
using AntEaterWar.Dice;

namespace AntEaterWar.Localization
{
    /// [2026-12-09 생성] 데이터에서 나오는 글자의 번역표 키. 데이터의 ID로 키를 만든다. 키는 ID라서 한번 쓴 것은 바꾸지 않는다 (작업계획 1단계 '번역표의 키 규칙', 개발규칙 6절 'ID')
    public static class TextKeys
    {
        /// [2026-12-09 생성] 족보 순서(낮은 족보부터)의 족보 ID
        private static readonly string[] HandIds =
        {
            "no_hand",
            "one_pair",
            "two_pair",
            "triple",
            "small_straight",
            "full_house",
            "large_straight",
            "flush",
            "four_dice",
            "five_dice",
            "straight_flush",
        };

        /// [2026-12-09 생성] 계열 순서(핥기, 할퀴기, 박치기)의 계열 ID
        private static readonly string[] AffinityIds = { "lick", "scratch", "headbutt" };

        /// [2026-12-09 생성] 족보 이름의 키. hand.<족보 ID>.name
        public static string HandName(Hand hand)
        {
            return $"hand.{HandId(hand)}.name";
        }

        /// [2026-12-09 생성] 족보 조건의 키. hand.<족보 ID>.rule
        public static string HandRule(Hand hand)
        {
            return $"hand.{HandId(hand)}.rule";
        }

        /// [2026-12-09 생성] 계열 이름의 키. affinity.<계열 ID>.name. 정의되지 않은 계열은 거절한다
        public static string AffinityName(Affinity affinity)
        {
            if (!Enum.IsDefined(typeof(Affinity), affinity))
            {
                throw new ArgumentOutOfRangeException(nameof(affinity), affinity, "정의되지 않은 계열이다");
            }

            return $"affinity.{AffinityIds[(int)affinity]}.name";
        }

        /// [2026-12-09 생성] 개미핥기 이름의 키. anteater.<개미핥기 ID>.name. 모르는 ID는 거절한다
        public static string AnteaterName(string anteaterId)
        {
            BasicAnteaters.HandOf(anteaterId);
            return $"anteater.{anteaterId}.name";
        }

        /// [2026-12-09 생성] 족보 ID. 정의되지 않은 족보는 거절한다
        private static string HandId(Hand hand)
        {
            if (!Enum.IsDefined(typeof(Hand), hand))
            {
                throw new ArgumentOutOfRangeException(nameof(hand), hand, "정의되지 않은 족보다");
            }

            return HandIds[(int)hand];
        }
    }
}
