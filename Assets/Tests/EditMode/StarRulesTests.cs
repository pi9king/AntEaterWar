using System;
using AntEaterWar.Dice;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 별 등급. 주입한 구간으로 별 1~3개(D-48, D-141), 구간이 없는 족보는 별이 없다(D-57). 구간의 값은 테스트가 정한 것이고 에셋의 값이 아니다
    public sealed class StarRulesTests
    {
        private static StarConfig Config(params StarBand[] bands)
        {
            return new StarConfig { Bands = bands };
        }

        private static StarBand Band(Hand hand, int twoStarsFrom, int threeStarsFrom)
        {
            return new StarBand { Hand = hand, TwoStarsFrom = twoStarsFrom, ThreeStarsFrom = threeStarsFrom };
        }

        /// [2026-12-09 생성] 별 2개가 시작하는 합보다 작으면 별 1개, 별 3개가 시작하는 합보다 작으면 별 2개, 그 이상이면 별 3개다
        [TestCase(Hand.OnePair, 12, 1)]
        [TestCase(Hand.OnePair, 16, 1)]
        [TestCase(Hand.OnePair, 17, 2)]
        [TestCase(Hand.OnePair, 19, 2)]
        [TestCase(Hand.OnePair, 20, 3)]
        [TestCase(Hand.OnePair, 23, 3)]
        [TestCase(Hand.FourDice, 13, 1)]
        [TestCase(Hand.FourDice, 14, 2)]
        [TestCase(Hand.FourDice, 22, 3)]
        public void ShouldGradeStarsByInjectedBandsOfTheHand(Hand hand, int pipSum, int expected)
        {
            var config = Config(Band(Hand.OnePair, 17, 20), Band(Hand.FourDice, 14, 22));

            Assert.That(StarRules.Stars(config, hand, pipSum), Is.EqualTo(expected));
        }

        /// [2026-12-09 생성] 구간이 없는 족보는 눈의 합과 상관없이 별이 없다 (D-57)
        [TestCase(Hand.NoHand, 17)]
        [TestCase(Hand.LargeStraight, 30)]
        [TestCase(Hand.FiveDice, 5)]
        public void ShouldGiveNoStarsToHandWithoutBand(Hand hand, int pipSum)
        {
            var config = Config(Band(Hand.OnePair, 17, 20));

            Assert.That(StarRules.Stars(config, hand, pipSum), Is.EqualTo(StarRules.NoStars));
        }

        /// [2026-12-09 생성] [기본값] 눈의 합은 주사위 다섯 개를 모두 더한다 (기획서 5절 '별 등급')
        [TestCase("11111", 5)]
        [TestCase("12345", 15)]
        [TestCase("66665", 29)]
        public void ShouldSumAllFiveDice(string pips, int expected)
        {
            Assert.That(StarRules.PipSum(TestFaces.Of(pips, "LSHLS")), Is.EqualTo(expected));
        }

        /// [2026-12-09 생성] 별 2개가 시작하는 합이 별 3개가 시작하는 합보다 작지 않으면 거절한다
        [TestCase(20, 20)]
        [TestCase(21, 20)]
        public void ShouldRejectBandWhoseTwoStarsDoNotStartBeforeThreeStars(int twoStarsFrom, int threeStarsFrom)
        {
            var config = Config(Band(Hand.OnePair, twoStarsFrom, threeStarsFrom));

            Assert.Throws<ArgumentException>(() => config.Validate());
        }

        /// [2026-12-09 생성] 구간이 눈의 합으로 나올 수 있는 범위(5~30)에서 세 등급을 모두 낼 수 없으면 거절한다
        [TestCase(5, 20)]
        [TestCase(17, 31)]
        public void ShouldRejectBandOutsidePipSumRange(int twoStarsFrom, int threeStarsFrom)
        {
            var config = Config(Band(Hand.OnePair, twoStarsFrom, threeStarsFrom));

            Assert.Throws<ArgumentException>(() => config.Validate());
        }

        /// [2026-12-09 생성] 같은 족보의 구간이 둘이면 거절한다
        [Test]
        public void ShouldRejectTwoBandsForOneHand()
        {
            var config = Config(Band(Hand.OnePair, 17, 20), Band(Hand.OnePair, 16, 19));

            Assert.Throws<ArgumentException>(() => config.Validate());
        }

        /// [2026-12-09 생성] 구간 목록이 없거나, 빈 구간이 있거나, 정의되지 않은 족보면 거절한다
        [Test]
        public void ShouldRejectMissingOrUndefinedBands()
        {
            Assert.Throws<ArgumentException>(() => Config(null).Validate());
            Assert.Throws<ArgumentException>(() => Config(new StarBand[] { null }).Validate());
            Assert.Throws<ArgumentException>(() => Config(Band((Hand)11, 17, 20)).Validate());
        }

        /// [2026-12-09 생성] 바른 구간은 통과한다
        [Test]
        public void ShouldAcceptOrderedBandsInRange()
        {
            var config = Config(Band(Hand.OnePair, 17, 20), Band(Hand.FourDice, 6, 30));

            Assert.DoesNotThrow(() => config.Validate());
        }
    }
}
