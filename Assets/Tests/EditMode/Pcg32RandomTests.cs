using System;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 난수. 같은 씨앗이면 같은 수열, 상태를 되돌리면 같은 수열로 이어짐, 나오는 수의 범위. 분포의 수치는 못 박지 않는다
    public sealed class Pcg32RandomTests
    {
        /// [2026-12-09 생성] PCG의 공개 예제(pcg32-demo, 씨앗 42, 갈래 54)와 같은 수열을 낸다
        [Test]
        public void ShouldMatchPcgReferenceSequence()
        {
            var random = new Pcg32Random(42, 54);
            var expected = new uint[] { 0xa15c02b7, 0x7b47f409, 0xba1d3330, 0x83d2f293, 0xbfa4784b, 0xcbed606e };
            foreach (var value in expected)
            {
                Assert.That(random.NextUInt(), Is.EqualTo(value));
            }
        }

        /// [2026-12-09 생성] 같은 씨앗으로 만든 두 난수는 같은 수열을 낸다
        [Test]
        public void ShouldRepeatSequenceForSameSeed()
        {
            var first = new Pcg32Random(20261209);
            var second = new Pcg32Random(20261209);
            for (var i = 0; i < 100; i++)
            {
                Assert.That(second.Next(1000), Is.EqualTo(first.Next(1000)));
            }
        }

        /// [2026-12-09 생성] 꺼낸 상태로 새 난수를 만들면 원래 난수와 같은 수열로 이어진다
        [Test]
        public void ShouldContinueSameSequenceFromCapturedState()
        {
            var original = new Pcg32Random(7, 3);
            for (var i = 0; i < 17; i++)
            {
                original.Next(6);
            }

            var restored = new Pcg32Random(original.State);
            for (var i = 0; i < 100; i++)
            {
                Assert.That(restored.Next(6), Is.EqualTo(original.Next(6)));
            }
        }

        /// [2026-12-09 생성] 상태는 값으로 꺼낸다. 꺼낸 뒤에 원래 난수를 돌려도 꺼낸 상태는 그대로다
        [Test]
        public void ShouldKeepCapturedStateWhenOriginalMovesOn()
        {
            var original = new Pcg32Random(11);
            var captured = original.State;
            var first = original.Next(1000);
            original.Next(1000);

            Assert.That(new Pcg32Random(captured).Next(1000), Is.EqualTo(first));
        }

        /// [2026-12-09 생성] 나오는 수는 0 이상 상한 미만이고, 상한 1이면 늘 0이다
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(6)]
        [TestCase(int.MaxValue)]
        public void ShouldStayWithinRange(int maxExclusive)
        {
            var random = new Pcg32Random(99);
            for (var i = 0; i < 10000; i++)
            {
                var value = random.Next(maxExclusive);
                Assert.That(value, Is.GreaterThanOrEqualTo(0).And.LessThan(maxExclusive));
            }
        }

        /// [2026-12-09 생성] 상한 아래의 모든 수가 나온다
        [Test]
        public void ShouldProduceEveryValueBelowBound()
        {
            var random = new Pcg32Random(5);
            var seen = new bool[6];
            for (var i = 0; i < 1000; i++)
            {
                seen[random.Next(6)] = true;
            }

            Assert.That(seen, Is.All.True);
        }

        /// [2026-12-09 생성] 상한이 0 이하면 거절한다
        [TestCase(0)]
        [TestCase(-1)]
        public void ShouldRejectNonPositiveBound(int maxExclusive)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Pcg32Random(1).Next(maxExclusive));
        }

        /// [2026-12-09 생성] 증분이 짝수인 상태는 PCG의 상태가 아니라서 거절한다
        [Test]
        public void ShouldRejectStateWithEvenIncrement()
        {
            Assert.Throws<ArgumentException>(() => new Pcg32Random(new RandomState { State = 1, Increment = 2 }));
        }
    }
}
