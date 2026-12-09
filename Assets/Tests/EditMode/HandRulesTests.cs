using System;
using AntEaterWar.Dice;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 족보 판정. 조건은 기획서 5절 족보표, 정확히 그 모양일 때만(D-88), 겹치면 가장 높은 족보(D-96, D-97)
    public sealed class HandRulesTests
    {
        /// [2026-12-09 생성] 족보표의 조건마다 대표 모양을 판정한다
        [TestCase("12356", "LSHLS", Hand.NoHand)]
        [TestCase("11235", "LSHLS", Hand.OnePair)]
        [TestCase("11225", "LSHLS", Hand.TwoPair)]
        [TestCase("33315", "LSHLS", Hand.Triple)]
        [TestCase("12346", "LSHLS", Hand.SmallStraight)]
        [TestCase("22255", "LSHLS", Hand.FullHouse)]
        [TestCase("12345", "LSHLS", Hand.LargeStraight)]
        [TestCase("12356", "SSSSS", Hand.Flush)]
        [TestCase("44442", "LSHLS", Hand.FourDice)]
        [TestCase("66666", "LSHLS", Hand.FiveDice)]
        [TestCase("23456", "HHHHH", Hand.StraightFlush)]
        public void ShouldJudgeHandByItsCondition(string pips, string affinities, Hand expected)
        {
            Assert.That(HandRules.Evaluate(TestFaces.Of(pips, affinities)), Is.EqualTo(expected));
        }

        /// [2026-12-09 생성] 눈의 순서는 판정에 영향이 없다
        [TestCase("53142", "LSHLS", Hand.LargeStraight)]
        [TestCase("52525", "LSHLS", Hand.FullHouse)]
        [TestCase("64135", "LSHLS", Hand.SmallStraight)]
        public void ShouldIgnoreOrderOfDice(string pips, string affinities, Hand expected)
        {
            Assert.That(HandRules.Evaluate(TestFaces.Of(pips, affinities)), Is.EqualTo(expected));
        }

        /// [2026-12-09 생성] 기획서 D-96의 예. 문양이 모두 같은 트리플은 플러시, 1·2·3·4·4는 스몰 스트레이트, 같은 눈 4개에 문양이 모두 같으면 포 다이스
        [TestCase("33315", "LLLLL", Hand.Flush)]
        [TestCase("12344", "LSHLS", Hand.SmallStraight)]
        [TestCase("44442", "HHHHH", Hand.FourDice)]
        public void ShouldTakeHighestHandWhenSeveralConditionsMatch(string pips, string affinities, Hand expected)
        {
            Assert.That(HandRules.Evaluate(TestFaces.Of(pips, affinities)), Is.EqualTo(expected));
        }

        /// [2026-12-09 생성] 높은 족보 안에 든 낮은 족보로 내지 않는다 (D-88). 풀 하우스는 트리플이 아니고, 라지 스트레이트는 스몰 스트레이트가 아니다
        [TestCase("22233", "LSHLS", Hand.FullHouse)]
        [TestCase("23456", "LSHLS", Hand.LargeStraight)]
        [TestCase("55556", "LSHLS", Hand.FourDice)]
        [TestCase("55555", "LLLLL", Hand.FiveDice)]
        public void ShouldNotJudgeLowerHandContainedInHigherHand(string pips, string affinities, Hand expected)
        {
            Assert.That(HandRules.Evaluate(TestFaces.Of(pips, affinities)), Is.EqualTo(expected));
        }

        /// [2026-12-09 생성] 눈 6^5가지와 문양 3^5가지를 모두 판정한 족보별 경우의 수가 작업계획 1단계의 표(주 모델이 구현과 따로 계산한 값)와 같다
        [Test]
        public void ShouldMatchPlannedCountsWhenEveryOutcomeIsJudged()
        {
            var counts = new int[11];
            var faces = new DieFace[HandRules.DiceCount];
            var pips = new int[HandRules.DiceCount];
            var affinities = new int[HandRules.DiceCount];
            for (var pipCode = 0; pipCode < 7776; pipCode++)
            {
                var code = pipCode;
                for (var i = 0; i < pips.Length; i++)
                {
                    pips[i] = code % 6 + 1;
                    code /= 6;
                }

                for (var affinityCode = 0; affinityCode < 243; affinityCode++)
                {
                    code = affinityCode;
                    for (var i = 0; i < affinities.Length; i++)
                    {
                        affinities[i] = code % 3;
                        code /= 3;
                    }

                    for (var i = 0; i < faces.Length; i++)
                    {
                        faces[i] = new DieFace(pips[i], (Affinity)affinities[i]);
                    }

                    counts[(int)HandRules.Evaluate(faces)]++;
                }
            }

            Assert.That(counts, Is.EqualTo(new[]
            {
                57600, 691200, 432000, 288000, 230400, 72000, 57600, 22140, 36450, 1458, 720,
            }));
        }

        /// [2026-12-09 생성] 주사위가 5개가 아니면 판정하지 않는다 (D-99)
        [TestCase(4)]
        [TestCase(6)]
        public void ShouldRejectDiceCountOtherThanFive(int count)
        {
            var faces = new DieFace[count];
            for (var i = 0; i < count; i++)
            {
                faces[i] = new DieFace(1 + i % 6, Affinity.Lick);
            }

            Assert.Throws<ArgumentException>(() => HandRules.Evaluate(faces));
        }

        /// [2026-12-09 생성] 값이 채워지지 않은 면(눈 0)은 판정하지 않는다
        [Test]
        public void ShouldRejectUnsetFace()
        {
            var faces = TestFaces.Of("12345", "LLLLL");
            faces[2] = default;
            Assert.Throws<ArgumentException>(() => HandRules.Evaluate(faces));
        }

        /// [2026-12-09 생성] 1~6 밖의 눈과 정의되지 않은 문양으로 면을 만들 수 없다
        [Test]
        public void ShouldRejectFaceOutsideRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new DieFace(0, Affinity.Lick));
            Assert.Throws<ArgumentOutOfRangeException>(() => new DieFace(7, Affinity.Lick));
            Assert.Throws<ArgumentOutOfRangeException>(() => new DieFace(3, (Affinity)3));
        }
    }
}
