using System;
using System.Linq;
using AntEaterWar.Combat;
using AntEaterWar.Dice;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 전투 수치의 설정. 족보 11종과 개미 크기 3종의 능력치가 하나씩 다 있어야 하고, 값의 범위를 벗어나면 거절한다 (기획서 5절 '전투 수치', 개발규칙 5절 '오류')
    public sealed class CombatConfigTests
    {
        /// [2026-12-10 생성] 테스트의 전투 설정이 검증을 통과한다
        [Test]
        public void ShouldAcceptValidCombatConfig()
        {
            Assert.DoesNotThrow(() => TestRuns.Combat().Validate());
        }

        /// [2026-12-10 생성] 족보마다 능력치가 정확히 하나 있어야 한다. 빠진 족보, 겹친 족보, 빈 칸, 정의되지 않은 족보를 거절한다
        [Test]
        public void ShouldRequireStatsForEveryHandOnce()
        {
            AssertRejected(c => c.Hands = null);
            AssertRejected(c => c.Hands = c.Hands.Take(10).ToArray());
            AssertRejected(c => c.Hands[3].Hand = Hand.OnePair);
            AssertRejected(c => c.Hands[3] = null);
            AssertRejected(c => c.Hands[3].Hand = (Hand)11);
        }

        /// [2026-12-10 생성] 개미 크기마다 능력치가 정확히 하나 있어야 한다
        [Test]
        public void ShouldRequireStatsForEveryAntSizeOnce()
        {
            AssertRejected(c => c.Ants = null);
            AssertRejected(c => c.Ants = c.Ants.Take(2).ToArray());
            AssertRejected(c => c.Ants[2].Size = AntSize.Small);
            AssertRejected(c => c.Ants[1] = null);
            AssertRejected(c => c.Ants[1].Size = (AntSize)3);
        }

        /// [2026-12-10 생성] 계산 간격, 별 배율, 계열 보정, 상성 배율, 직선의 굵기가 범위 밖이면 거절한다
        [Test]
        public void ShouldRejectOutOfRangeSharedValues()
        {
            AssertRejected(c => c.StepSeconds = 0);
            AssertRejected(c => c.StepSeconds = double.NaN);
            AssertRejected(c => c.StarMultipliers = null);
            AssertRejected(c => c.StarMultipliers = new[] { 1.0, 2.0 });
            AssertRejected(c => c.StarMultipliers[1] = 0);
            AssertRejected(c => c.AffinityPower = new[] { 1.0, 1.0 });
            AssertRejected(c => c.AffinityPower[2] = -0.5);
            AssertRejected(c => c.StrongMultiplier = -1);
            AssertRejected(c => c.WeakMultiplier = double.PositiveInfinity);
            AssertRejected(c => c.LineWidth = -1);
        }

        /// [2026-12-10 생성] 족보의 능력치가 공격 방식에 쓰는 값의 범위를 벗어나면 거절한다. 공격 주기와 지속 시간은 계산 간격으로 한 번 이상이어야 한다
        [Test]
        public void ShouldRejectOutOfRangeHandStats()
        {
            AssertRejected(c => c.StatsOf(Hand.OnePair).Range = 0);
            AssertRejected(c => c.StatsOf(Hand.OnePair).Damage = 0);
            AssertRejected(c => c.StatsOf(Hand.TwoPair).Hits = 0);
            AssertRejected(c => c.StatsOf(Hand.Triple).Targets = 0);
            AssertRejected(c => c.StatsOf(Hand.NoHand).Period = 0);
            AssertRejected(c => c.StatsOf(Hand.NoHand).Period = c.StepSeconds * 0.4);
            AssertRejected(c => c.StatsOf(Hand.FourDice).VulnerabilityRatio = -0.1);
            AssertRejected(c => c.StatsOf(Hand.FourDice).VulnerabilitySeconds = c.StepSeconds * 0.4);
            AssertRejected(c => c.StatsOf(Hand.SmallStraight).LineLength = c.StatsOf(Hand.SmallStraight).Range - 1);
            AssertRejected(c => c.StatsOf(Hand.SmallStraight).Pierce = -1);
            AssertRejected(c => c.StatsOf(Hand.StraightFlush).SlowRatio = 1);
            AssertRejected(c => c.StatsOf(Hand.StraightFlush).SlowSeconds = -1);
            AssertRejected(c => c.StatsOf(Hand.Flush).Damage = 0);
            AssertRejected(c => c.StatsOf(Hand.Flush).SlowRatio = -0.1);
            AssertRejected(c => c.StatsOf(Hand.FiveDice).ChainRange = 0);
            AssertRejected(c => c.StatsOf(Hand.FiveDice).ChainDamageRatio = -0.5);
            AssertRejected(c => c.StatsOf(Hand.FiveDice).ChainArmorCut = 1.5);
            AssertRejected(c => c.StatsOf(Hand.FiveDice).ChainJumps = -1);
        }

        /// [2026-12-10 생성] 개미의 능력치가 범위 밖이면 거절한다. 방어력은 0 이상 1 미만이다 (D-94)
        [Test]
        public void ShouldRejectOutOfRangeAntStats()
        {
            AssertRejected(c => c.AntOf(AntSize.Small).Health = 0);
            AssertRejected(c => c.AntOf(AntSize.Small).Speed = 0);
            AssertRejected(c => c.AntOf(AntSize.Medium).Armor = 1);
            AssertRejected(c => c.AntOf(AntSize.Medium).Armor = -0.1);
            AssertRejected(c => c.AntOf(AntSize.Large).Snacks = -1);
            AssertRejected(c => c.AntOf(AntSize.Large).HouseDamage = -1);
            AssertRejected(c => c.AntOf(AntSize.Large).WaveScore = 0);
            AssertRejected(c => c.AntOf(AntSize.Large).HitRadius = -1);
        }

        /// [2026-12-10 생성] 족보마다 공격 모양이 정해져 있다. 스트레이트 셋은 직선(D-112), 플러시는 범위, 파이브 다이스는 연쇄(D-91), 나머지는 치기다(D-90) (기획서 5절 '족보표')
        [TestCase(Hand.NoHand, AttackShape.Strike)]
        [TestCase(Hand.OnePair, AttackShape.Strike)]
        [TestCase(Hand.TwoPair, AttackShape.Strike)]
        [TestCase(Hand.Triple, AttackShape.Strike)]
        [TestCase(Hand.SmallStraight, AttackShape.Line)]
        [TestCase(Hand.FullHouse, AttackShape.Strike)]
        [TestCase(Hand.LargeStraight, AttackShape.Line)]
        [TestCase(Hand.Flush, AttackShape.Area)]
        [TestCase(Hand.FourDice, AttackShape.Strike)]
        [TestCase(Hand.FiveDice, AttackShape.Chain)]
        [TestCase(Hand.StraightFlush, AttackShape.Line)]
        public void ShouldGiveEachHandItsAttackShape(Hand hand, AttackShape shape)
        {
            Assert.That(HandAttacks.ShapeOf(hand), Is.EqualTo(shape));
        }

        /// [2026-12-10 생성] 족보와 크기로 능력치를 찾는다 (작업계획 2단계 '구조')
        [Test]
        public void ShouldFindStatsByHandAndSize()
        {
            var config = TestRuns.Combat();

            foreach (Hand hand in Enum.GetValues(typeof(Hand)))
            {
                Assert.That(config.StatsOf(hand).Hand, Is.EqualTo(hand));
            }

            foreach (AntSize size in Enum.GetValues(typeof(AntSize)))
            {
                Assert.That(config.AntOf(size).Size, Is.EqualTo(size));
            }
        }

        /// [2026-12-10 생성] 초를 계산 횟수로 바꾼다. 계산 간격으로 나눠 반올림하고 0.5는 올린다 (작업계획 2단계 '모델이 잡은 것'의 '전투의 시간')
        [Test]
        public void ShouldConvertSecondsToWholeSteps()
        {
            var config = TestRuns.Combat();
            config.StepSeconds = 0.02;

            Assert.That(config.StepsOf(1.2), Is.EqualTo(60));
            Assert.That(config.StepsOf(0.2), Is.EqualTo(10));
            Assert.That(config.StepsOf(20), Is.EqualTo(1000));
            Assert.That(config.StepsOf(0.03), Is.EqualTo(2));
            Assert.That(config.StepsOf(0), Is.Zero);
        }

        private static void AssertRejected(Action<CombatConfig> breakConfig)
        {
            var config = TestRuns.Combat();
            breakConfig(config);
            Assert.Throws<ArgumentException>(() => config.Validate());
        }
    }
}
