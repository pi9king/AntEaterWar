using System;
using System.Linq;
using AntEaterWar.Anteaters;
using AntEaterWar.Dice;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 기본 개미핥기 ID(D-105)와 대기석. 같은 족보·계열·별 등급은 한 칸에 쌓임(D-31), 정렬(D-128), 상한 없음(D-127)
    public sealed class BenchTests
    {
        /// [2026-12-09 생성] 기본 개미핥기는 족보마다 하나, 11종이고 ID는 정해진 문자열이다. ID는 저장에 쓰이므로 바뀌면 이 테스트가 깨져야 한다
        [Test]
        public void ShouldNameOneBasicAnteaterPerHand()
        {
            var expected = new[]
            {
                "basic_no_hand", "basic_one_pair", "basic_two_pair", "basic_triple", "basic_small_straight", "basic_full_house",
                "basic_large_straight", "basic_flush", "basic_four_dice", "basic_five_dice", "basic_straight_flush",
            };

            Assert.That(BasicAnteaters.Ids, Is.EqualTo(expected));
            foreach (Hand hand in Enum.GetValues(typeof(Hand)))
            {
                Assert.That(BasicAnteaters.IdOf(hand), Is.EqualTo(expected[(int)hand]));
                Assert.That(BasicAnteaters.HandOf(expected[(int)hand]), Is.EqualTo(hand));
            }
        }

        /// [2026-12-09 생성] 모르는 족보와 모르는 ID는 거절한다
        [Test]
        public void ShouldRejectUnknownHandOrId()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BasicAnteaters.IdOf((Hand)11));
            Assert.Throws<ArgumentException>(() => BasicAnteaters.HandOf("basic_yacht"));
            Assert.Throws<ArgumentException>(() => BasicAnteaters.HandOf(null));
        }

        /// [2026-12-09 생성] 같은 개미핥기·계열·별은 한 칸에 쌓여 수량이 는다
        [Test]
        public void ShouldStackSameAnteaterAffinityAndStarsInOneSlot()
        {
            var bench = new Bench();

            bench.Add("basic_one_pair", Affinity.Lick, 2);
            bench.Add("basic_one_pair", Affinity.Lick, 2);

            Assert.That(bench.Slots.Count, Is.EqualTo(1));
            Assert.That(bench.Slots[0].AnteaterId, Is.EqualTo("basic_one_pair"));
            Assert.That(bench.Slots[0].Affinity, Is.EqualTo(Affinity.Lick));
            Assert.That(bench.Slots[0].Stars, Is.EqualTo(2));
            Assert.That(bench.Slots[0].Count, Is.EqualTo(2));
        }

        /// [2026-12-09 생성] 계열이나 별이 다르면 다른 칸이다
        [Test]
        public void ShouldSeparateSlotsWhenAffinityOrStarsDiffer()
        {
            var bench = new Bench();

            bench.Add("basic_one_pair", Affinity.Lick, 2);
            bench.Add("basic_one_pair", Affinity.Scratch, 2);
            bench.Add("basic_one_pair", Affinity.Lick, 3);
            bench.Add("basic_two_pair", Affinity.Lick, 2);

            Assert.That(bench.Slots.Count, Is.EqualTo(4));
            Assert.That(bench.Slots.All(s => s.Count == 1), Is.True);
        }

        /// [2026-12-09 생성] 칸은 족보의 높낮이, 그 안에서 계열(핥기, 할퀴기, 박치기), 그 안에서 별 순이다(D-128). [기본값] 낮은 족보부터, 별은 적은 것부터 놓는다 (작업계획 1단계 '정해 둔 것', 기획서에 방향이 없어 족보표의 순서를 따랐다)
        [Test]
        public void ShouldOrderSlotsByHandThenAffinityThenStars()
        {
            var bench = new Bench();
            bench.Add("basic_straight_flush", Affinity.Lick, 0);
            bench.Add("basic_one_pair", Affinity.Headbutt, 1);
            bench.Add("basic_one_pair", Affinity.Lick, 3);
            bench.Add("basic_no_hand", Affinity.Scratch, 0);
            bench.Add("basic_one_pair", Affinity.Lick, 1);
            bench.Add("basic_flush", Affinity.Headbutt, 2);
            bench.Add("basic_one_pair", Affinity.Scratch, 2);
            bench.Add("basic_no_hand", Affinity.Lick, 0);

            var order = bench.Slots.Select(s => $"{s.AnteaterId}/{s.Affinity}/{s.Stars}");

            Assert.That(order, Is.EqualTo(new[]
            {
                "basic_no_hand/Lick/0",
                "basic_no_hand/Scratch/0",
                "basic_one_pair/Lick/1",
                "basic_one_pair/Lick/3",
                "basic_one_pair/Scratch/2",
                "basic_one_pair/Headbutt/1",
                "basic_flush/Headbutt/2",
                "basic_straight_flush/Lick/0",
            }));
        }

        /// [2026-12-09 생성] 칸 수와 수량에 상한이 없다 (D-127)
        [Test]
        public void ShouldHaveNoLimitOnSlotsOrCount()
        {
            var bench = new Bench();
            foreach (var id in BasicAnteaters.Ids)
            {
                foreach (Affinity affinity in Enum.GetValues(typeof(Affinity)))
                {
                    for (var stars = 0; stars <= 3; stars++)
                    {
                        bench.Add(id, affinity, stars);
                    }
                }
            }

            for (var i = 0; i < 999; i++)
            {
                bench.Add("basic_triple", Affinity.Headbutt, 3);
            }

            Assert.That(bench.Slots.Count, Is.EqualTo(11 * 3 * 4));
            Assert.That(bench.Slots.Single(s => s.AnteaterId == "basic_triple" && s.Affinity == Affinity.Headbutt && s.Stars == 3).Count, Is.EqualTo(1000));
        }

        /// [2026-12-09 생성] 꺼내 둔 칸으로 되살리면 같은 칸과 수량이 정렬된 순서로 놓인다
        [Test]
        public void ShouldRestoreSlotsInOrder()
        {
            var bench = new Bench(new[]
            {
                new BenchSlot { AnteaterId = "basic_flush", Affinity = Affinity.Lick, Stars = 1, Count = 2 },
                new BenchSlot { AnteaterId = "basic_no_hand", Affinity = Affinity.Headbutt, Stars = 0, Count = 5 },
            });

            Assert.That(bench.Slots.Select(s => $"{s.AnteaterId}/{s.Affinity}/{s.Stars}/{s.Count}"), Is.EqualTo(new[]
            {
                "basic_no_hand/Headbutt/0/5",
                "basic_flush/Lick/1/2",
            }));
        }

        /// [2026-12-09 생성] 되살릴 칸에 같은 열쇠가 둘이거나, 수량이 1보다 작거나, 잘못된 개미핥기가 있으면 거절한다
        [Test]
        public void ShouldRejectBrokenSlotsWhenRestoring()
        {
            var slot = new BenchSlot { AnteaterId = "basic_one_pair", Affinity = Affinity.Lick, Stars = 2, Count = 1 };
            var empty = slot;
            empty.Count = 0;
            var unknown = slot;
            unknown.AnteaterId = "basic_yacht";
            var tooManyStars = slot;
            tooManyStars.Stars = 4;

            Assert.Throws<ArgumentException>(() => new Bench(new[] { slot, slot }));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Bench(new[] { empty }));
            Assert.Throws<ArgumentException>(() => new Bench(new[] { unknown }));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Bench(new[] { tooManyStars }));
            Assert.Throws<ArgumentNullException>(() => new Bench(null));
        }

        /// [2026-12-09 생성] 모르는 ID, 정의되지 않은 계열, 0~3 밖의 별은 넣지 않는다
        [Test]
        public void ShouldRejectInvalidAnteater()
        {
            var bench = new Bench();

            Assert.Throws<ArgumentException>(() => bench.Add("basic_yacht", Affinity.Lick, 1));
            Assert.Throws<ArgumentException>(() => bench.Add(null, Affinity.Lick, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => bench.Add("basic_one_pair", (Affinity)3, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => bench.Add("basic_one_pair", Affinity.Lick, 4));
            Assert.Throws<ArgumentOutOfRangeException>(() => bench.Add("basic_one_pair", Affinity.Lick, -1));
            Assert.That(bench.Slots, Is.Empty);
        }

        /// [2026-12-10 생성] 대기석에서 한 마리를 꺼내면 그 칸의 수량이 하나 줄고, 마지막 한 마리를 꺼내면 칸이 없어진다. 다른 칸의 순서는 그대로다 (작업계획 2단계 '구조')
        [Test]
        public void ShouldTakeOneAnteaterAndDropEmptySlot()
        {
            var bench = new Bench();
            bench.Add("basic_no_hand", Affinity.Lick, 0);
            bench.Add("basic_one_pair", Affinity.Lick, 2);
            bench.Add("basic_one_pair", Affinity.Lick, 2);
            bench.Add("basic_flush", Affinity.Scratch, 1);

            bench.Take("basic_one_pair", Affinity.Lick, 2);
            Assert.That(bench.Slots.Select(s => $"{s.AnteaterId}/{s.Count}"), Is.EqualTo(new[] { "basic_no_hand/1", "basic_one_pair/1", "basic_flush/1" }));

            bench.Take("basic_one_pair", Affinity.Lick, 2);
            Assert.That(bench.Slots.Select(s => $"{s.AnteaterId}/{s.Count}"), Is.EqualTo(new[] { "basic_no_hand/1", "basic_flush/1" }));
        }

        /// [2026-12-10 생성] 대기석에 없는 개미핥기(계열이나 별이 다른 것 포함)를 꺼내면 거절하고, 잘못된 개미핥기도 거절한다. 거절하면 대기석은 그대로다
        [Test]
        public void ShouldRejectTakingAnteaterNotOnBench()
        {
            var bench = new Bench();
            bench.Add("basic_one_pair", Affinity.Lick, 2);

            Assert.Throws<InvalidOperationException>(() => bench.Take("basic_one_pair", Affinity.Scratch, 2));
            Assert.Throws<InvalidOperationException>(() => bench.Take("basic_one_pair", Affinity.Lick, 3));
            Assert.Throws<InvalidOperationException>(() => bench.Take("basic_triple", Affinity.Lick, 2));
            Assert.Throws<ArgumentException>(() => bench.Take("basic_yacht", Affinity.Lick, 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => bench.Take("basic_one_pair", (Affinity)3, 2));
            Assert.That(bench.Slots.Single().Count, Is.EqualTo(1));
        }
    }
}
