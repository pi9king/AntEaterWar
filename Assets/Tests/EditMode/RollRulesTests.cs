using System;
using System.Linq;
using AntEaterWar.Dice;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 굴림과 남기기. 남긴 주사위는 그대로, 난수를 쓰는 순서, 가중치가 0인 눈과 문양은 나오지 않음 (D-21, D-23, D-35, D-99, D-145)
    public sealed class RollRulesTests
    {
        private static readonly bool[] NoneHeld = new bool[5];

        private static RollConfig EvenConfig()
        {
            return new RollConfig
            {
                MaxRolls = 3,
                PipWeights = new[] { 1, 1, 1, 1, 1, 1 },
                AffinityWeights = new[] { 1, 1, 1 },
            };
        }

        /// [2026-12-09 생성] 굴리는 주사위를 번호 순으로, 주사위마다 눈을 먼저 뽑고 문양을 뽑는다
        [Test]
        public void ShouldDrawPipsThenAffinityForEachDieInOrder()
        {
            var faces = new DieFace[5];
            var random = new SequenceRandom(0, 0, 1, 0, 2, 1, 3, 2, 5, 2, 0);

            var affinity = RollRules.Roll(faces, NoneHeld, EvenConfig(), random);

            Assert.That(faces.Select(f => f.Pips), Is.EqualTo(new[] { 1, 2, 3, 4, 6 }));
            Assert.That(faces.Select(f => f.Affinity), Is.EqualTo(new[] { Affinity.Lick, Affinity.Lick, Affinity.Scratch, Affinity.Headbutt, Affinity.Headbutt }));
            Assert.That(random.Requests, Is.EqualTo(new[] { 6, 3, 6, 3, 6, 3, 6, 3, 6, 3, 2 }));
            Assert.That(affinity, Is.EqualTo(Affinity.Lick));
        }

        /// [2026-12-09 생성] 문양의 수가 갈리지 않으면 계열을 뽑지 않는다
        [Test]
        public void ShouldNotDrawAffinityWhenMostCommonIsSingle()
        {
            var faces = new DieFace[5];
            var random = new SequenceRandom(0, 1, 1, 1, 2, 1, 3, 0, 5, 2);

            var affinity = RollRules.Roll(faces, NoneHeld, EvenConfig(), random);

            Assert.That(affinity, Is.EqualTo(Affinity.Scratch));
            Assert.That(random.Requests.Count, Is.EqualTo(10));
        }

        /// [2026-12-09 생성] 문양의 수가 갈리면 다 굴린 뒤에 계열을 한 번 뽑는다
        [Test]
        public void ShouldDrawAffinityOnceAfterAllDiceWhenTied()
        {
            var faces = new DieFace[5];
            var random = new SequenceRandom(0, 0, 1, 0, 2, 1, 3, 2, 5, 2, 1);

            var affinity = RollRules.Roll(faces, NoneHeld, EvenConfig(), random);

            Assert.That(affinity, Is.EqualTo(Affinity.Headbutt));
            Assert.That(random.Remaining, Is.Zero);
        }

        /// [2026-12-09 생성] 남긴 주사위는 굴리지 않고 그대로 두며 난수도 쓰지 않는다
        [Test]
        public void ShouldKeepHeldDiceAndRollOnlyTheRest()
        {
            var faces = TestFaces.Of("62345", "HLSLS");
            var held = new[] { true, false, true, false, true };
            var random = new SequenceRandom(5, 2, 0, 1);

            RollRules.Roll(faces, held, EvenConfig(), random);

            Assert.That(faces.Select(f => f.Pips), Is.EqualTo(new[] { 6, 6, 3, 1, 5 }));
            Assert.That(faces.Select(f => f.Affinity), Is.EqualTo(new[] { Affinity.Headbutt, Affinity.Headbutt, Affinity.Scratch, Affinity.Scratch, Affinity.Scratch }));
            Assert.That(random.Requests, Is.EqualTo(new[] { 6, 3, 6, 3 }));
        }

        /// [2026-12-09 생성] 가중치를 앞에서부터 쌓아 뽑은 수가 들어가는 칸의 눈과 문양이 나온다
        [TestCase(0, 1)]
        [TestCase(1, 3)]
        [TestCase(2, 3)]
        [TestCase(3, 6)]
        public void ShouldMapDrawToPipByCumulativeWeights(int draw, int expectedPips)
        {
            var config = EvenConfig();
            config.PipWeights = new[] { 1, 0, 2, 0, 0, 1 };
            config.AffinityWeights = new[] { 0, 0, 1 };
            var faces = TestFaces.Of("1111", "LLLL").Append(default).ToArray();
            var held = new[] { true, true, true, true, false };
            var random = new SequenceRandom(draw, 0);

            RollRules.Roll(faces, held, config, random);

            Assert.That(faces[4].Pips, Is.EqualTo(expectedPips));
            Assert.That(faces[4].Affinity, Is.EqualTo(Affinity.Headbutt));
            Assert.That(random.Requests, Is.EqualTo(new[] { 4, 1 }));
        }

        /// [2026-12-09 생성] 가중치가 0인 눈과 문양은 실제 난수로 여러 번 굴려도 나오지 않는다
        [Test]
        public void ShouldNeverRollZeroWeightPipsOrAffinities()
        {
            var config = EvenConfig();
            config.PipWeights = new[] { 1, 0, 1, 0, 1, 0 };
            config.AffinityWeights = new[] { 2, 0, 1 };
            var random = new Pcg32Random(1209);
            var faces = new DieFace[5];
            for (var i = 0; i < 1000; i++)
            {
                RollRules.Roll(faces, NoneHeld, config, random);
                Assert.That(faces.All(f => f.Pips % 2 == 1), Is.True);
                Assert.That(faces.All(f => f.Affinity != Affinity.Scratch), Is.True);
            }
        }

        /// [2026-12-09 생성] 주사위나 남긴 표시가 5개가 아니면 굴리지 않는다 (D-99)
        [Test]
        public void ShouldRejectDiceOrHeldCountOtherThanFive()
        {
            Assert.Throws<ArgumentException>(() => RollRules.Roll(new DieFace[4], NoneHeld, EvenConfig(), new SequenceRandom()));
            Assert.Throws<ArgumentException>(() => RollRules.Roll(new DieFace[5], new bool[4], EvenConfig(), new SequenceRandom()));
        }

        /// [2026-12-09 생성] 최대 굴림이 1보다 작거나, 가중치의 개수가 다르거나, 음수이거나, 합이 0이면 거절한다
        [Test]
        public void ShouldRejectInvalidConfig()
        {
            AssertRejected(c => c.MaxRolls = 0);
            AssertRejected(c => c.PipWeights = null);
            AssertRejected(c => c.PipWeights = new[] { 1, 1, 1, 1, 1 });
            AssertRejected(c => c.PipWeights = new[] { 1, 1, 1, 1, 1, -1 });
            AssertRejected(c => c.PipWeights = new int[6]);
            AssertRejected(c => c.PipWeights = new[] { int.MaxValue, 1, 0, 0, 0, 0 });
            AssertRejected(c => c.AffinityWeights = null);
            AssertRejected(c => c.AffinityWeights = new[] { 1, 1 });
            AssertRejected(c => c.AffinityWeights = new[] { 1, -1, 1 });
            AssertRejected(c => c.AffinityWeights = new int[3]);
            Assert.DoesNotThrow(() => EvenConfig().Validate());
        }

        private static void AssertRejected(Action<RollConfig> breakConfig)
        {
            var config = EvenConfig();
            breakConfig(config);
            Assert.Throws<ArgumentException>(() => config.Validate());
            Assert.Throws<ArgumentException>(() => RollRules.Roll(new DieFace[5], NoneHeld, config, new Pcg32Random(1)));
        }
    }
}
