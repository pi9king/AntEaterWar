using System;
using AntEaterWar.Combat;
using AntEaterWar.Dice;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 피해 계산. 공격력, 별 배율, 계열 보정, 상성 배율, 방어력, 받는 피해 증가를 모두 곱한다 (기획서 5절 '전투 수치', D-44, D-94, D-114, D-116, D-123). 수치는 TestRuns.Combat()을 주입한다
    public sealed class DamageTests
    {
        /// [2026-12-10 생성] 방어력이 없는 전투 설정
        private static CombatConfig NoArmor()
        {
            var config = TestRuns.Combat();
            foreach (var ant in config.Ants)
            {
                ant.Armor = 0;
            }

            return config;
        }

        /// [2026-12-10 생성] 별 1개, 2개, 3개는 별 배율을 곱하고, 별 등급이 없는 족보(별 0개)는 1을 곱한다
        [TestCase(0, 10.0)]
        [TestCase(1, 10.0)]
        [TestCase(2, 20.0)]
        [TestCase(3, 30.0)]
        public void ShouldMultiplyAttackByStarMultiplier(int stars, double expected)
        {
            Assert.That(Damage.Of(NoArmor(), 10, stars, Affinity.Lick, AntSize.Medium, 0, 0), Is.EqualTo(expected));
        }

        /// [2026-12-10 생성] 계열 보정을 곱한다. 박치기는 다른 계열보다 공격력이 낮다 (D-123)
        [TestCase(Affinity.Lick, 10.0)]
        [TestCase(Affinity.Scratch, 10.0)]
        [TestCase(Affinity.Headbutt, 5.0)]
        public void ShouldMultiplyAffinityPower(Affinity affinity, double expected)
        {
            Assert.That(Damage.Of(NoArmor(), 10, 1, affinity, AntSize.Medium, 0, 0), Is.EqualTo(expected));
        }

        /// [2026-12-10 생성] 핥기는 소형에 강하고 대형에 약하며, 할퀴기는 대형에 강하고 소형에 약하고, 박치기는 고르게 들어간다 (D-44)
        [TestCase(Affinity.Lick, AntSize.Small, 20.0)]
        [TestCase(Affinity.Lick, AntSize.Medium, 10.0)]
        [TestCase(Affinity.Lick, AntSize.Large, 5.0)]
        [TestCase(Affinity.Scratch, AntSize.Small, 5.0)]
        [TestCase(Affinity.Scratch, AntSize.Medium, 10.0)]
        [TestCase(Affinity.Scratch, AntSize.Large, 20.0)]
        [TestCase(Affinity.Headbutt, AntSize.Small, 5.0)]
        [TestCase(Affinity.Headbutt, AntSize.Medium, 5.0)]
        [TestCase(Affinity.Headbutt, AntSize.Large, 5.0)]
        public void ShouldApplyAffinityMatchupBySize(Affinity affinity, AntSize size, double expected)
        {
            Assert.That(Damage.Of(NoArmor(), 10, 1, affinity, size, 0, 0), Is.EqualTo(expected));
        }

        /// [2026-12-10 생성] 방어력은 받는 피해를 비율로 줄인다 (D-94). 상성이 고른 박치기(보정 0.5)로 본다. 소형 0, 중형 0.5, 대형 0.75
        [TestCase(AntSize.Small, 5.0)]
        [TestCase(AntSize.Medium, 2.5)]
        [TestCase(AntSize.Large, 1.25)]
        public void ShouldReduceDamageByArmor(AntSize size, double expected)
        {
            Assert.That(Damage.Of(TestRuns.Combat(), 10, 1, Affinity.Headbutt, size, 0, 0), Is.EqualTo(expected));
        }

        /// [2026-12-10 생성] 방어력 감소는 방어력 값에서 그 비율만큼 깎는다. 방어력 40%가 25% 깎이면 30%가 된다 (D-114)
        [Test]
        public void ShouldCutArmorByRatioOfArmorValue()
        {
            var config = TestRuns.Combat();
            config.AntOf(AntSize.Medium).Armor = 0.4;

            Assert.That(Damage.Of(config, 10, 1, Affinity.Lick, AntSize.Medium, 0.25, 0), Is.EqualTo(7).Within(1e-9));
            Assert.That(Damage.Of(TestRuns.Combat(), 10, 1, Affinity.Lick, AntSize.Medium, 0.5, 0), Is.EqualTo(7.5));
        }

        /// [2026-12-10 생성] 받는 피해 증가에 걸린 개미는 1 + 증가 비율을 곱한다 (D-116)
        [Test]
        public void ShouldIncreaseDamageForVulnerableAnt()
        {
            Assert.That(Damage.Of(NoArmor(), 10, 1, Affinity.Lick, AntSize.Medium, 0, 0.5), Is.EqualTo(15));
        }

        /// [2026-12-10 생성] 모든 값을 한꺼번에 곱한다. 10 × 별 2개(2) × 박치기(0.5) × 대형(1) × 방어력 0.75를 절반 깎아 0.375(0.625) × 증가 0.5(1.5) = 9.375
        [Test]
        public void ShouldMultiplyEveryFactorTogether()
        {
            Assert.That(Damage.Of(TestRuns.Combat(), 10, 2, Affinity.Headbutt, AntSize.Large, 0.5, 0.5), Is.EqualTo(9.375));
        }

        /// [2026-12-10 생성] 별 등급, 계열, 크기가 범위 밖이면 거절한다
        [Test]
        public void ShouldRejectOutOfRangeStarsAffinityOrSize()
        {
            var config = TestRuns.Combat();

            Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Of(config, 10, 4, Affinity.Lick, AntSize.Small, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Of(config, 10, -1, Affinity.Lick, AntSize.Small, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Of(config, 10, 1, (Affinity)3, AntSize.Small, 0, 0));
            Assert.Throws<ArgumentException>(() => Damage.Of(config, 10, 1, Affinity.Lick, (AntSize)3, 0, 0));
        }
    }
}
