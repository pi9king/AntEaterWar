using System;
using AntEaterWar.Dice;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 계열 정하기. 가장 많은 문양(D-47), 수가 같으면 주입한 난수로 하나(D-145)
    public sealed class AffinityRulesTests
    {
        /// [2026-12-09 생성] 가장 많은 문양이 하나면 그 문양이 계열이고 난수를 쓰지 않는다
        [TestCase("LLLSH", Affinity.Lick)]
        [TestCase("SHSSS", Affinity.Scratch)]
        [TestCase("HHHLL", Affinity.Headbutt)]
        [TestCase("HHHHH", Affinity.Headbutt)]
        public void ShouldTakeMostCommonAffinityWithoutRandom(string affinities, Affinity expected)
        {
            var random = new SequenceRandom();
            var faces = TestFaces.Of("12345", affinities);

            Assert.That(AffinityRules.Decide(faces, random), Is.EqualTo(expected));
            Assert.That(AffinityRules.IsTied(faces), Is.False);
            Assert.That(random.Requests, Is.Empty);
        }

        /// [2026-12-09 생성] 가장 많은 문양의 수가 같으면 그 문양들을 계열 순서(핥기, 할퀴기, 박치기)로 놓고 난수를 한 번 뽑아 고른다. [기본값] 후보의 순서 (작업계획 1단계 '모델이 잡은 것')
        [TestCase("LLSSH", 0, Affinity.Lick)]
        [TestCase("LLSSH", 1, Affinity.Scratch)]
        [TestCase("HSHSL", 0, Affinity.Scratch)]
        [TestCase("HSHSL", 1, Affinity.Headbutt)]
        [TestCase("LHSHL", 0, Affinity.Lick)]
        [TestCase("LHSHL", 1, Affinity.Headbutt)]
        public void ShouldPickAmongTiedAffinitiesByInjectedRandom(string affinities, int draw, Affinity expected)
        {
            var random = new SequenceRandom(draw);
            var faces = TestFaces.Of("12345", affinities);

            Assert.That(AffinityRules.Decide(faces, random), Is.EqualTo(expected));
            Assert.That(AffinityRules.IsTied(faces), Is.True);
            Assert.That(random.Requests, Is.EqualTo(new[] { 2 }));
        }

        /// [2026-12-09 생성] 눈 6^5가지와 문양 3^5가지 가운데 가장 많은 문양의 수가 같은 경우가 작업계획 1단계의 값(699,840가지)과 같다
        [Test]
        public void ShouldMatchPlannedTieCountWhenEveryOutcomeIsChecked()
        {
            var faces = new DieFace[5];
            var ties = 0;
            for (var pipCode = 0; pipCode < 7776; pipCode++)
            {
                for (var affinityCode = 0; affinityCode < 243; affinityCode++)
                {
                    int pipRest = pipCode, affinityRest = affinityCode;
                    for (var i = 0; i < faces.Length; i++)
                    {
                        faces[i] = new DieFace(pipRest % 6 + 1, (Affinity)(affinityRest % 3));
                        pipRest /= 6;
                        affinityRest /= 3;
                    }

                    if (AffinityRules.IsTied(faces))
                    {
                        ties++;
                    }
                }
            }

            Assert.That(ties, Is.EqualTo(699840));
        }

        /// [2026-12-09 생성] 문양이 가장 많은 문양 가운데 하나인지 알려 준다. 수가 같은 문양은 모두 가장 많은 문양이다
        [TestCase("LLLSH", Affinity.Lick, true)]
        [TestCase("LLLSH", Affinity.Scratch, false)]
        [TestCase("LLSSH", Affinity.Lick, true)]
        [TestCase("LLSSH", Affinity.Scratch, true)]
        [TestCase("LLSSH", Affinity.Headbutt, false)]
        public void ShouldTellWhetherAffinityIsMostCommon(string affinities, Affinity affinity, bool expected)
        {
            Assert.That(AffinityRules.IsMostCommon(TestFaces.Of("12345", affinities), affinity), Is.EqualTo(expected));
        }

        /// [2026-12-09 생성] 주사위가 5개가 아니면 계열을 정하지 않는다 (D-99)
        [Test]
        public void ShouldRejectDiceCountOtherThanFive()
        {
            var faces = TestFaces.Of("1234", "LLSS");
            Assert.Throws<ArgumentException>(() => AffinityRules.Decide(faces, new SequenceRandom(0)));
            Assert.Throws<ArgumentException>(() => AffinityRules.IsTied(faces));
        }
    }
}
