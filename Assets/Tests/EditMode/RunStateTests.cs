using System;
using System.Linq;
using AntEaterWar.Anteaters;
using AntEaterWar.Dice;
using AntEaterWar.Run;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 판의 상태 묶음. 묶음을 옮겨 이어 굴리면 같은 결과가 나온다 (작업계획 1단계 '판의 상태', 기획서 D-43, D-131)
    public sealed class RunStateTests
    {
        private static string Describe(RunSession session)
        {
            var faces = string.Join(",", session.Faces.Select(f => $"{f.Pips}{f.Affinity}"));
            var held = string.Join(",", session.Held);
            var preview = session.Preview.HasValue
                ? $"{session.Preview.Value.Hand}/{session.Preview.Value.AnteaterId}/{session.Preview.Value.Affinity}/{session.Preview.Value.Stars}"
                : "none";
            var bench = string.Join(",", session.Bench.Slots.Select(s => $"{s.AnteaterId}/{s.Affinity}/{s.Stars}/{s.Count}"));
            return $"snacks {session.Snacks} draws {session.DrawCount} rolls {session.RollCount} faces {faces} held {held} preview {preview} bench {bench}";
        }

        private static RunSession MidDrawSession()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), new Pcg32Random(2026, 12));
            session.Roll();
            session.SetHeld(0, true);
            session.SetHeld(3, true);
            session.Roll();
            session.Confirm();
            session.Roll();
            session.SetHeld(1, true);
            return session;
        }

        /// [2026-12-09 생성] 굴리는 도중의 묶음을 꺼내 새 판에 넣고 같은 조작을 하면 원래 판과 같은 결과가 나온다
        [Test]
        public void ShouldContinueWithSameResultsAfterMovingStateMidDraw()
        {
            var original = MidDrawSession();
            var moved = RunSession.Restore(TestRuns.Config(), TestYards.Line(), original.Capture());
            Assert.That(Describe(moved), Is.EqualTo(Describe(original)));

            foreach (var session in new[] { original, moved })
            {
                session.Roll();
                session.SetHeld(4, true);
                session.Roll();
                session.Confirm();
                session.Roll();
                session.Confirm();
                session.Roll();
            }

            Assert.That(Describe(moved), Is.EqualTo(Describe(original)));
        }

        /// [2026-12-09 생성] 굴리기 전의 묶음을 옮기면 굴리지 않은 상태로 이어진다
        [Test]
        public void ShouldRestoreStateBeforeFirstRoll()
        {
            var original = new RunSession(TestRuns.Config(), TestYards.Line(), new Pcg32Random(5));
            var moved = RunSession.Restore(TestRuns.Config(), TestYards.Line(), original.Capture());

            Assert.That(moved.HasRolled, Is.False);
            Assert.That(moved.Preview, Is.Null);
            original.Roll();
            moved.Roll();
            Assert.That(Describe(moved), Is.EqualTo(Describe(original)));
        }

        /// [2026-12-09 생성] 묶음에는 간식, 뽑은 횟수, 굴리는 중인 주사위와 남긴 표시, 굴린 횟수, 정해진 계열, 대기석, 난수의 상태가 담긴다
        [Test]
        public void ShouldCaptureEveryPartOfRunInPlainData()
        {
            var random = new Pcg32Random(2026, 12);
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), random);
            session.Roll();
            session.Confirm();
            session.Roll();
            session.SetHeld(2, true);

            var state = session.Capture();

            Assert.That(state.Snacks, Is.EqualTo(session.Snacks));
            Assert.That(state.DrawCount, Is.EqualTo(2));
            Assert.That(state.RollCount, Is.EqualTo(1));
            Assert.That(state.FacePips, Is.EqualTo(session.Faces.Select(f => f.Pips)));
            Assert.That(state.FaceAffinities, Is.EqualTo(session.Faces.Select(f => f.Affinity)));
            Assert.That(state.Held, Is.EqualTo(new[] { false, false, true, false, false }));
            Assert.That(state.Affinity, Is.EqualTo(session.Preview.Value.Affinity));
            Assert.That(state.Bench, Is.EqualTo(session.Bench.Slots));
            Assert.That(state.Random.State, Is.EqualTo(random.State.State));
            Assert.That(state.Random.Increment, Is.EqualTo(random.State.Increment));
        }

        /// [2026-12-09 생성] 꺼낸 묶음은 판과 이어져 있지 않다. 판이 바뀌어도 묶음은 그대로다
        [Test]
        public void ShouldNotShareCapturedStateWithSession()
        {
            var session = MidDrawSession();
            var state = session.Capture();
            var before = RunSession.Restore(TestRuns.Config(), TestYards.Line(), state);
            var description = Describe(before);

            session.SetHeld(2, true);
            session.Roll();
            session.Confirm();

            Assert.That(Describe(RunSession.Restore(TestRuns.Config(), TestYards.Line(), state)), Is.EqualTo(description));
        }

        /// [2026-12-09 생성] 상태를 꺼낼 수 없는 난수로 시작한 판은 묶음을 꺼내지 않고 거절한다
        [Test]
        public void ShouldRefuseCaptureWithRandomWithoutState()
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), new SequenceRandom());

            Assert.Throws<InvalidOperationException>(() => session.Capture());
        }

        /// [2026-12-09 생성] 깨진 묶음은 대체값으로 메우지 않고 거절한다
        [Test]
        public void ShouldRejectBrokenState()
        {
            AssertRejected(s => s.Snacks = -1);
            AssertRejected(s => s.DrawCount = -1);
            AssertRejected(s => s.RollCount = -1);
            AssertRejected(s => s.RollCount = 4);
            AssertRejected(s => s.FacePips = null);
            AssertRejected(s => s.FacePips = new[] { 1, 2, 3, 4 });
            AssertRejected(s => s.FacePips[2] = 0);
            AssertRejected(s => s.FacePips[2] = 7);
            AssertRejected(s => s.FaceAffinities = null);
            AssertRejected(s => s.FaceAffinities[0] = (Affinity)3);
            AssertRejected(s => s.Held = new bool[6]);
            AssertRejected(s => s.Affinity = (Affinity)3);
            AssertRejected(s => s.Bench = null);
            AssertRejected(s => s.Bench = new[] { s.Bench[0], s.Bench[0] });
            AssertRejected(s => s.Random = new RandomState { State = 1, Increment = 2 });
            Assert.Throws<ArgumentNullException>(() => RunSession.Restore(TestRuns.Config(), TestYards.Line(), null));
        }

        /// [2026-12-09 생성] 정해진 계열이 가장 많은 문양이 아니면 거절한다
        [Test]
        public void ShouldRejectAffinityThatIsNotMostCommon()
        {
            var state = MidDrawSession().Capture();
            state.FaceAffinities = new[] { Affinity.Lick, Affinity.Lick, Affinity.Lick, Affinity.Scratch, Affinity.Headbutt };
            state.Affinity = Affinity.Scratch;

            Assert.Throws<ArgumentException>(() => RunSession.Restore(TestRuns.Config(), TestYards.Line(), state));
        }

        /// [2026-12-09 생성] 굴리기 전의 묶음에 눈, 남긴 표시, 계열이 남아 있으면 거절한다
        [Test]
        public void ShouldRejectLeftoverDiceBeforeFirstRoll()
        {
            var fresh = new RunSession(TestRuns.Config(), TestYards.Line(), new Pcg32Random(5));

            var withPips = fresh.Capture();
            withPips.FacePips[0] = 3;
            var withHeld = fresh.Capture();
            withHeld.Held[0] = true;
            var withAffinity = fresh.Capture();
            withAffinity.Affinity = Affinity.Headbutt;

            Assert.Throws<ArgumentException>(() => RunSession.Restore(TestRuns.Config(), TestYards.Line(), withPips));
            Assert.Throws<ArgumentException>(() => RunSession.Restore(TestRuns.Config(), TestYards.Line(), withHeld));
            Assert.Throws<ArgumentException>(() => RunSession.Restore(TestRuns.Config(), TestYards.Line(), withAffinity));
        }

        /// [2026-12-10 생성] 묶음에 자리마다 놓인 개미핥기가 담기고, 옮긴 판에서도 같은 자리에 있다 (작업계획 2단계 '모델이 잡은 것'의 '판의 상태')
        [Test]
        public void ShouldCaptureAndRestorePlacedAnteaters()
        {
            var session = MidDrawSession();
            var placed = new Anteater(session.Bench.Slots[0].AnteaterId, session.Bench.Slots[0].Affinity, session.Bench.Slots[0].Stars);
            session.PlaceFromBench(placed, 1);

            var state = session.Capture();
            var moved = RunSession.Restore(TestRuns.Config(), TestYards.Line(), state);

            Assert.That(state.Spots, Is.EqualTo(new[] { default, placed, default, default }));
            Assert.That(moved.Placement.Occupants, Is.EqualTo(session.Placement.Occupants));
            Assert.That(Describe(moved), Is.EqualTo(Describe(session)));
        }

        /// [2026-12-10 생성] 자리 목록이 없거나 길 시안의 자리 수와 다르거나, 잘못된 개미핥기가 있거나, 잠긴 자리에 개미핥기가 있으면 거절한다
        [Test]
        public void ShouldRejectBrokenSpots()
        {
            var valid = new Anteater("basic_one_pair", Affinity.Lick, 2);
            AssertRejected(s => s.Spots = null);
            AssertRejected(s => s.Spots = new Anteater[3]);
            AssertRejected(s => s.Spots[0] = new Anteater { Id = "basic_yacht", Affinity = Affinity.Lick, Stars = 2 });
            AssertRejected(s => s.Spots[0] = new Anteater { Id = "basic_one_pair", Affinity = Affinity.Lick, Stars = 4 });
            AssertRejected(s => s.Spots[2] = valid);
            Assert.Throws<ArgumentNullException>(() => RunSession.Restore(TestRuns.Config(), null, MidDrawSession().Capture()));
        }

        private static void AssertRejected(Action<RunState> breakState)
        {
            var state = MidDrawSession().Capture();
            breakState(state);
            Assert.Catch<ArgumentException>(() => RunSession.Restore(TestRuns.Config(), TestYards.Line(), state));
        }
    }
}
