using System;
using System.Collections.Generic;
using System.Linq;
using AntEaterWar.Dice;
using AntEaterWar.Run;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 뽑기 진행. 처음 굴릴 때 값을 냄, 간식이 모자라면 못 굴림, 남긴 주사위는 그대로, 최대 굴림 횟수, 굴린 뒤에만 확정, 확정하면 대기석에 들어가고 굴리기 전으로 돌아감, 뽑기 값이 뽑을 때마다 오름 (기획서 3절 '뽑기 한 번의 순서', D-102, D-109, D-142). 수치는 테스트가 주입한 값이다
    public sealed class RunSessionTests
    {
        private static SequenceRandom Random(params int[][] rolls)
        {
            return new SequenceRandom(rolls.SelectMany(r => r).ToArray());
        }

        private static void HoldAll(RunSession session, params int[] indices)
        {
            foreach (var index in indices)
            {
                session.SetHeld(index, true);
            }
        }

        /// [2026-12-09 생성] 판을 시작하면 간식은 시작 간식, 뽑은 횟수 0, 굴리지 않은 상태다 (D-109)
        [Test]
        public void ShouldStartRunWithStartingSnacksAndNoRoll()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), new SequenceRandom());

            Assert.That(session.Snacks, Is.EqualTo(100));
            Assert.That(session.DrawCount, Is.Zero);
            Assert.That(session.NextDrawCost, Is.EqualTo(7));
            Assert.That(session.RollCount, Is.Zero);
            Assert.That(session.RollsLeft, Is.EqualTo(3));
            Assert.That(session.HasRolled, Is.False);
            Assert.That(session.Preview, Is.Null);
            Assert.That(session.Held, Is.EqualTo(new bool[5]));
            Assert.That(session.Bench.Slots, Is.Empty);
            Assert.That(session.CanRoll, Is.True);
            Assert.That(session.CanHold, Is.False);
            Assert.That(session.CanConfirm, Is.False);
        }

        /// [2026-12-09 생성] 처음 굴릴 때만 뽑기 값을 내고 뽑은 횟수가 는다. 다시 굴릴 때는 내지 않는다 (기획서 3절 뽑기 순서 2). [기본값] 뽑은 횟수가 느는 때 (작업계획 1단계 '모델이 잡은 것')
        [Test]
        public void ShouldPayDrawCostAndCountDrawOnFirstRollOnly()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), Random(TestFaces.Draws("66512", "LLLSH"), TestFaces.Draws("3", "L")));

            session.Roll();
            Assert.That(session.Snacks, Is.EqualTo(93));
            Assert.That(session.DrawCount, Is.EqualTo(1));
            Assert.That(session.NextDrawCost, Is.EqualTo(10));
            Assert.That(session.RollCount, Is.EqualTo(1));
            Assert.That(session.RollsLeft, Is.EqualTo(2));

            HoldAll(session, 0, 1, 2, 3);
            session.Roll();
            Assert.That(session.Snacks, Is.EqualTo(93));
            Assert.That(session.DrawCount, Is.EqualTo(1));
            Assert.That(session.RollCount, Is.EqualTo(2));
        }

        /// [2026-12-09 생성] 다음 뽑기 값은 처음 값 + 더하는 값 × 뽑은 횟수다 (D-142)
        [Test]
        public void ShouldRaiseDrawCostByStepEachDraw()
        {
            var draws = TestFaces.Draws("12356", "LLLSH");
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), Random(draws, draws, draws));

            for (var i = 0; i < 3; i++)
            {
                session.Roll();
                session.Confirm();
            }

            Assert.That(session.Snacks, Is.EqualTo(100 - 7 - 10 - 13));
            Assert.That(session.DrawCount, Is.EqualTo(3));
            Assert.That(session.NextDrawCost, Is.EqualTo(16));
        }

        /// [2026-12-09 생성] [기본값] 간식이 뽑기 값보다 적으면 처음 굴릴 수 없고, 굴리려 하면 예외다 (작업계획 1단계 '모델이 잡은 것')
        [TestCase(6, false)]
        [TestCase(7, true)]
        public void ShouldRollOnlyWhenSnacksCoverDrawCost(int startingSnacks, bool canRoll)
        {
            var random = new SequenceRandom(TestFaces.Draws("12356", "LLLSH"));
            var session = new RunSession(TestRuns.Config(startingSnacks), TestYards.Line(), random);

            Assert.That(session.CanRoll, Is.EqualTo(canRoll));
            if (canRoll)
            {
                session.Roll();
                Assert.That(session.Snacks, Is.Zero);
                return;
            }

            Assert.Throws<InvalidOperationException>(() => session.Roll());
            Assert.That(session.Snacks, Is.EqualTo(startingSnacks));
            Assert.That(session.DrawCount, Is.Zero);
            Assert.That(random.Requests, Is.Empty);
        }

        /// [2026-12-09 생성] 최대 굴림 횟수를 다 굴리면 더 굴릴 수 없다 (D-21)
        [Test]
        public void ShouldNotRollBeyondMaxRolls()
        {
            var draws = TestFaces.Draws("12356", "LLLSH");
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), Random(draws, draws, draws));

            session.Roll();
            session.Roll();
            session.Roll();

            Assert.That(session.RollsLeft, Is.Zero);
            Assert.That(session.CanRoll, Is.False);
            Assert.Throws<InvalidOperationException>(() => session.Roll());
            Assert.That(session.CanConfirm, Is.True);
        }

        /// [2026-12-09 생성] [기본값] 다시 굴릴 때 주사위 5개를 모두 남겼으면 굴릴 수 없다 (작업계획 1단계 '모델이 잡은 것')
        [Test]
        public void ShouldNotRerollWhenAllDiceAreHeld()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), Random(TestFaces.Draws("12356", "LLLSH")));
            session.Roll();

            HoldAll(session, 0, 1, 2, 3, 4);

            Assert.That(session.CanRoll, Is.False);
            Assert.Throws<InvalidOperationException>(() => session.Roll());
            session.SetHeld(2, false);
            Assert.That(session.CanRoll, Is.True);
        }

        /// [2026-12-09 생성] 남긴 주사위는 다시 굴려도 그대로이고, 남긴 표시는 다시 굴린 뒤에도 남는다
        [Test]
        public void ShouldKeepHeldDiceAndMarksWhenRerolling()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), Random(TestFaces.Draws("66512", "LLLSH"), TestFaces.Draws("234", "LLH")));
            session.Roll();
            HoldAll(session, 0, 1);

            session.Roll();

            Assert.That(session.Faces.Select(f => f.Pips), Is.EqualTo(new[] { 6, 6, 2, 3, 4 }));
            Assert.That(session.Faces.Select(f => f.Affinity), Is.EqualTo(new[] { Affinity.Lick, Affinity.Lick, Affinity.Lick, Affinity.Lick, Affinity.Headbutt }));
            Assert.That(session.Held, Is.EqualTo(new[] { true, true, false, false, false }));
        }

        /// [2026-12-09 생성] 남긴 표시는 한 번 이상 굴렸고 굴림이 남았을 때만 바꿀 수 있다
        [Test]
        public void ShouldChangeHoldOnlyAfterRollingWhileRollsRemain()
        {
            var draws = TestFaces.Draws("12356", "LLLSH");
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), Random(draws, draws, draws));

            Assert.Throws<InvalidOperationException>(() => session.SetHeld(0, true));
            session.Roll();
            Assert.That(session.CanHold, Is.True);
            Assert.Throws<ArgumentOutOfRangeException>(() => session.SetHeld(5, true));
            Assert.Throws<ArgumentOutOfRangeException>(() => session.SetHeld(-1, true));
            session.Roll();
            session.Roll();

            Assert.That(session.CanHold, Is.False);
            Assert.Throws<InvalidOperationException>(() => session.SetHeld(0, true));
            Assert.That(session.Held, Is.EqualTo(new bool[5]));
        }

        /// [2026-12-09 생성] 굴릴 때마다 족보, 개미핥기 ID, 계열, 별 등급이 미리보기로 정해지고, 계열은 굴릴 때마다 새로 정한다 (D-104, D-145)
        [Test]
        public void ShouldDecidePreviewOnEveryRoll()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), Random(TestFaces.Draws("66512", "LLSSH", 0), TestFaces.Draws("1", "H", 1)));

            session.Roll();
            var first = session.Preview.Value;
            Assert.That(first.Hand, Is.EqualTo(Hand.OnePair));
            Assert.That(first.AnteaterId, Is.EqualTo("basic_one_pair"));
            Assert.That(first.Affinity, Is.EqualTo(Affinity.Lick));
            Assert.That(first.Stars, Is.EqualTo(3));

            HoldAll(session, 0, 1, 2, 3);
            session.Roll();
            var second = session.Preview.Value;
            Assert.That(second.Hand, Is.EqualTo(Hand.TwoPair));
            Assert.That(second.AnteaterId, Is.EqualTo("basic_two_pair"));
            Assert.That(second.Affinity, Is.EqualTo(Affinity.Scratch));
            Assert.That(second.Stars, Is.EqualTo(StarRules.NoStars));
        }

        /// [2026-12-09 생성] 확정하면 그 개미핥기가 대기석에 들어가고 뽑기는 굴리기 전으로 돌아간다 (D-101, D-102). [기본값] 확정한 뒤 (작업계획 1단계 '모델이 잡은 것')
        [Test]
        public void ShouldPutConfirmedAnteaterOnBenchAndResetDraw()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), Random(TestFaces.Draws("66512", "LLSSH", 0)));
            session.Roll();
            HoldAll(session, 1, 3);

            var outcome = session.Confirm();

            Assert.That(outcome.AnteaterId, Is.EqualTo("basic_one_pair"));
            Assert.That(outcome.Affinity, Is.EqualTo(Affinity.Lick));
            Assert.That(outcome.Stars, Is.EqualTo(3));
            var slot = session.Bench.Slots.Single();
            Assert.That((slot.AnteaterId, slot.Affinity, slot.Stars, slot.Count), Is.EqualTo(("basic_one_pair", Affinity.Lick, 3, 1)));
            Assert.That(session.HasRolled, Is.False);
            Assert.That(session.RollCount, Is.Zero);
            Assert.That(session.Held, Is.EqualTo(new bool[5]));
            Assert.That(session.Preview, Is.Null);
            Assert.That(session.Snacks, Is.EqualTo(93));
            Assert.That(session.DrawCount, Is.EqualTo(1));
            Assert.That(session.CanRoll, Is.True);
        }

        /// [2026-12-09 생성] 굴리지 않고 확정하면 예외다 (D-102)
        [Test]
        public void ShouldNotConfirmBeforeRolling()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), new SequenceRandom());

            Assert.That(session.CanConfirm, Is.False);
            Assert.Throws<InvalidOperationException>(() => session.Confirm());
            Assert.That(session.Bench.Slots, Is.Empty);
        }

        /// [2026-12-09 생성] 굴렸을 때의 이벤트는 이번에 굴린 주사위를 알리고, 상태를 다 바꾼 뒤에 난다 (개발규칙 6절 '저장 시점')
        [Test]
        public void ShouldRaiseRolledWithRolledDiceAfterStateIsUpdated()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), Random(TestFaces.Draws("66512", "LLLSH"), TestFaces.Draws("23", "LL")));
            var rolled = new List<bool[]>();
            var seen = new List<(int Snacks, int RollCount, Hand Hand)>();
            session.Rolled += dice =>
            {
                rolled.Add(dice.ToArray());
                seen.Add((session.Snacks, session.RollCount, session.Preview.Value.Hand));
            };

            session.Roll();
            HoldAll(session, 0, 2, 4);
            session.Roll();

            Assert.That(rolled, Is.EqualTo(new[]
            {
                new[] { true, true, true, true, true },
                new[] { false, true, false, true, false },
            }));
            Assert.That(seen, Is.EqualTo(new[] { (93, 1, Hand.OnePair), (93, 2, Hand.OnePair) }));
        }

        /// [2026-12-09 생성] 확정했을 때의 이벤트는 얻은 것을 알리고, 대기석에 넣고 뽑기를 되돌린 뒤에 난다
        [Test]
        public void ShouldRaiseConfirmedAfterBenchIsUpdated()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), Random(TestFaces.Draws("66512", "LLLSH")));
            var outcomes = new List<DrawOutcome>();
            var benchCounts = new List<int>();
            var hasRolled = new List<bool>();
            session.Confirmed += outcome =>
            {
                outcomes.Add(outcome);
                benchCounts.Add(session.Bench.Slots.Sum(s => s.Count));
                hasRolled.Add(session.HasRolled);
            };
            session.Roll();

            session.Confirm();

            Assert.That(outcomes.Single().AnteaterId, Is.EqualTo("basic_one_pair"));
            Assert.That(benchCounts, Is.EqualTo(new[] { 1 }));
            Assert.That(hasRolled, Is.EqualTo(new[] { false }));
        }

        /// [2026-12-09 생성] 굴림, 남긴 표시의 바뀜, 확정마다 상태가 바뀌었다는 이벤트가 난다. 같은 값으로 남긴 표시를 바꾸면 나지 않는다
        [Test]
        public void ShouldRaiseChangedOnRollHoldAndConfirm()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), Random(TestFaces.Draws("66512", "LLLSH")));
            var changes = 0;
            session.Changed += () => changes++;

            session.Roll();
            Assert.That(changes, Is.EqualTo(1));
            session.SetHeld(0, true);
            Assert.That(changes, Is.EqualTo(2));
            session.SetHeld(0, true);
            Assert.That(changes, Is.EqualTo(2));
            session.Confirm();
            Assert.That(changes, Is.EqualTo(3));
        }

        /// [2026-12-09 생성, 2026-12-10 변경] 음수인 간식·뽑기 값, 1보다 작은 집의 체력, 빠진 굴림·별·전투·웨이브 설정, 잘못된 하위 설정, 빠진 난수, 빠지거나 잘못된 길 시안은 판을 시작하지 않는다
        [Test]
        public void ShouldRejectInvalidConfigOrRandom()
        {
            var badYard = TestYards.Line();
            badYard.PathWidth = 0;
            Assert.Throws<ArgumentNullException>(() => new RunSession(TestRuns.Config(), null, new SequenceRandom()));
            Assert.Throws<ArgumentException>(() => new RunSession(TestRuns.Config(), badYard, new SequenceRandom()));
            AssertRejected(c => c.StartingSnacks = -1);
            AssertRejected(c => c.DrawBaseCost = -1);
            AssertRejected(c => c.DrawCostStep = -1);
            AssertRejected(c => c.Roll = null);
            AssertRejected(c => c.Stars = null);
            AssertRejected(c => c.Roll.MaxRolls = 0);
            AssertRejected(c => c.Stars.Bands = null);
            AssertRejected(c => c.HouseHealth = 0);
            AssertRejected(c => c.Combat = null);
            AssertRejected(c => c.Waves = null);
            AssertRejected(c => c.Combat.StepSeconds = 0);
            AssertRejected(c => c.Waves.Cycle = null);
            Assert.Throws<ArgumentNullException>(() => new RunSession(TestRuns.Config(), TestYards.Line(), null));
            Assert.Throws<ArgumentNullException>(() => new RunSession(null, TestYards.Line(), new SequenceRandom()));
        }

        /// [2026-12-09 생성] 판을 시작한 뒤 설정이 잘못되면(플레이 중에 인스펙터에서 고친 경우) 굴림을 거절하고 간식, 뽑은 횟수, 굴린 횟수, 면, 난수를 건드리지 않는다. 처음 굴릴 때와 다시 굴릴 때 모두 그렇다 (작업계획 1단계 '모델이 잡은 것'의 '수치 에셋과 판', 개발규칙 5절 '오류')
        [TestCase(false)]
        [TestCase(true)]
        public void ShouldRejectRollWithoutChangingStateWhenConfigBecomesInvalid(bool rolledBefore)
        {
            foreach (var breakConfig in new Action<RunConfig>[]
                     {
                         c => c.Roll.PipWeights = new[] { 0, 0, 0, 0, 0, 0 },
                         c => c.Roll.AffinityWeights = null,
                         c => c.Stars.Bands = null,
                         c => c.DrawBaseCost = -1,
                     })
            {
                var config = TestRuns.Config();
                var random = Random(TestFaces.Draws("66512", "LLLSH"));
                var session = new RunSession(config, TestYards.Line(), random);
                if (rolledBefore)
                {
                    session.Roll();
                }

                var snacks = session.Snacks;
                var draws = session.DrawCount;
                var rolls = session.RollCount;
                var faces = session.Faces.ToArray();
                var requests = random.Requests.Count;
                breakConfig(config);

                Assert.Throws<ArgumentException>(() => session.Roll());
                Assert.That(session.Snacks, Is.EqualTo(snacks));
                Assert.That(session.DrawCount, Is.EqualTo(draws));
                Assert.That(session.RollCount, Is.EqualTo(rolls));
                Assert.That(session.Faces, Is.EqualTo(faces));
                Assert.That(random.Requests.Count, Is.EqualTo(requests));
            }
        }

        private static void AssertRejected(Action<RunConfig> breakConfig)
        {
            var config = TestRuns.Config();
            breakConfig(config);
            Assert.Throws<ArgumentException>(() => config.Validate());
            Assert.Throws<ArgumentException>(() => new RunSession(config, TestYards.Line(), new SequenceRandom()));
        }
    }
}
