using System;
using System.Collections.Generic;
using AntEaterWar.Anteaters;
using AntEaterWar.Dice;
using AntEaterWar.Localization;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 데이터에서 나오는 글자의 키. 키는 ID라서 바뀌면 이 테스트가 깨져야 한다 (작업계획 1단계 '번역표의 키 규칙', 개발규칙 6절 'ID')
    public sealed class TextKeysTests
    {
        /// [2026-12-09 생성] 족보의 이름과 조건 키는 hand.<족보 ID>.name, hand.<족보 ID>.rule이다
        [TestCase(Hand.NoHand, "no_hand")]
        [TestCase(Hand.OnePair, "one_pair")]
        [TestCase(Hand.TwoPair, "two_pair")]
        [TestCase(Hand.Triple, "triple")]
        [TestCase(Hand.SmallStraight, "small_straight")]
        [TestCase(Hand.FullHouse, "full_house")]
        [TestCase(Hand.LargeStraight, "large_straight")]
        [TestCase(Hand.Flush, "flush")]
        [TestCase(Hand.FourDice, "four_dice")]
        [TestCase(Hand.FiveDice, "five_dice")]
        [TestCase(Hand.StraightFlush, "straight_flush")]
        public void ShouldBuildHandKeysFromHandId(Hand hand, string id)
        {
            Assert.That(TextKeys.HandName(hand), Is.EqualTo($"hand.{id}.name"));
            Assert.That(TextKeys.HandRule(hand), Is.EqualTo($"hand.{id}.rule"));
        }

        /// [2026-12-09 생성] 계열의 이름 키는 affinity.<계열 ID>.name이다
        [TestCase(Affinity.Lick, "affinity.lick.name")]
        [TestCase(Affinity.Scratch, "affinity.scratch.name")]
        [TestCase(Affinity.Headbutt, "affinity.headbutt.name")]
        public void ShouldBuildAffinityKeyFromAffinityId(Affinity affinity, string key)
        {
            Assert.That(TextKeys.AffinityName(affinity), Is.EqualTo(key));
        }

        /// [2026-12-09 생성] 개미핥기의 이름 키는 anteater.<개미핥기 ID>.name이다
        [Test]
        public void ShouldBuildAnteaterKeyFromAnteaterId()
        {
            Assert.That(TextKeys.AnteaterName("basic_full_house"), Is.EqualTo("anteater.basic_full_house.name"));
        }

        /// [2026-12-09 생성] 만든 키는 모두 키 규칙에 맞아 번역표가 받는다
        [Test]
        public void ShouldBuildKeysThatFollowKeyRule()
        {
            var keys = new List<string>();
            foreach (Hand hand in Enum.GetValues(typeof(Hand)))
            {
                keys.Add(TextKeys.HandName(hand));
                keys.Add(TextKeys.HandRule(hand));
            }

            foreach (Affinity affinity in Enum.GetValues(typeof(Affinity)))
            {
                keys.Add(TextKeys.AffinityName(affinity));
            }

            foreach (var id in BasicAnteaters.Ids)
            {
                keys.Add(TextKeys.AnteaterName(id));
            }

            var csv = "key,ko,en\n" + string.Join("\n", keys.ConvertAll(k => k + ",가,A"));

            Assert.That(StringTable.Parse(csv, Language.Korean).Keys.Count, Is.EqualTo(11 * 2 + 3 + 11));
        }

        /// [2026-12-09 생성] 정의되지 않은 족보·계열과 모르는 개미핥기 ID의 키는 만들지 않는다
        [Test]
        public void ShouldRejectUnknownIds()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => TextKeys.HandName((Hand)11));
            Assert.Throws<ArgumentOutOfRangeException>(() => TextKeys.HandRule((Hand)(-1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => TextKeys.AffinityName((Affinity)3));
            Assert.Throws<ArgumentException>(() => TextKeys.AnteaterName("basic_yacht"));
        }
    }
}
