using System;
using System.Linq;
using AntEaterWar.Anteaters;
using AntEaterWar.Dice;
using AntEaterWar.Run;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 길가의 자리와 배치. 대기석에서 꺼내 열린 자리에 놓기, 잠긴 자리와 찬 자리의 처리, 옮기기, 맞바꾸기, 대기석으로 내리기 (작업계획 2단계 '테스트', 기획서 D-30, D-32, D-151). 자리는 TestYards.Line(0번·1번 열림, 2번·3번 잠김)이다
    public sealed class PlacementTests
    {
        private static readonly Anteater PairLick = new Anteater("basic_one_pair", Affinity.Lick, 2);
        private static readonly Anteater TripleScratch = new Anteater("basic_triple", Affinity.Scratch, 1);
        private static readonly Anteater Flush = new Anteater("basic_flush", Affinity.Headbutt, 3);

        private static RunSession SessionWith(params Anteater[] bench)
        {
            var session = new RunSession(TestRuns.Config(), TestYards.Line(), new SequenceRandom());
            foreach (var anteater in bench)
            {
                session.Bench.Add(anteater.Id, anteater.Affinity, anteater.Stars);
            }

            return session;
        }

        private static int CountOnBench(RunSession session, Anteater anteater)
        {
            return session.Bench.Slots
                .Where(s => s.AnteaterId == anteater.Id && s.Affinity == anteater.Affinity && s.Stars == anteater.Stars)
                .Sum(s => s.Count);
        }

        private static string Describe(RunSession session)
        {
            var spots = string.Join(",", session.Placement.Occupants.Select(a => a.IsEmpty ? "-" : $"{a.Id}/{a.Affinity}/{a.Stars}"));
            var bench = string.Join(",", session.Bench.Slots.Select(s => $"{s.AnteaterId}/{s.Affinity}/{s.Stars}/{s.Count}"));
            return $"spots {spots} bench {bench}";
        }

        /// [2026-12-10 생성] 자리는 길 시안의 자리 수만큼 있고 처음에는 모두 비었다. 열림 여부는 시안을 따른다 (D-151)
        [Test]
        public void ShouldStartWithEmptySpotsOpenAsInYard()
        {
            var session = SessionWith();

            Assert.That(session.Placement.Count, Is.EqualTo(4));
            Assert.That(session.Placement.Occupants.All(a => a.IsEmpty), Is.True);
            Assert.That(Enumerable.Range(0, 4).Select(session.Placement.IsOpen), Is.EqualTo(new[] { true, true, false, false }));
        }

        /// [2026-12-10 생성] 대기석에서 한 마리를 꺼내 열린 빈 자리에 놓는다. 겹쳐 쌓인 칸에서는 한 마리만 나온다 (작업계획 2단계 '모델이 잡은 것'의 '끌어 놓기')
        [Test]
        public void ShouldPlaceOneAnteaterFromBenchOnOpenEmptySpot()
        {
            var session = SessionWith(PairLick, PairLick);
            var changes = 0;
            session.Changed += () => changes++;

            session.PlaceFromBench(PairLick, 1);

            Assert.That(session.Placement.Occupants[1], Is.EqualTo(PairLick));
            Assert.That(CountOnBench(session, PairLick), Is.EqualTo(1));
            Assert.That(changes, Is.EqualTo(1));
        }

        /// [2026-12-10 생성] [기본값] 대기석에서 끌어 온 개미핥기를 찬 자리에 놓으면 있던 개미핥기가 대기석으로 내려간다 (작업계획 2단계 '모델이 잡은 것'의 '끌어 놓기')
        [Test]
        public void ShouldSendOccupantToBenchWhenPlacingFromBenchOnOccupiedSpot()
        {
            var session = SessionWith(PairLick, TripleScratch);
            session.PlaceFromBench(PairLick, 0);

            session.PlaceFromBench(TripleScratch, 0);

            Assert.That(session.Placement.Occupants[0], Is.EqualTo(TripleScratch));
            Assert.That(CountOnBench(session, PairLick), Is.EqualTo(1));
            Assert.That(CountOnBench(session, TripleScratch), Is.Zero);
        }

        /// [2026-12-10 생성] [기본값] 잠긴 자리에는 놓을 수 없고, 대기석에 없는 개미핥기는 놓을 수 없다. 거절하면 아무것도 바뀌지 않는다 (작업계획 2단계 '모델이 잡은 것'의 '잠긴 자리')
        [Test]
        public void ShouldRejectPlacingOnLockedSpotOrWithoutBenchAnteater()
        {
            var session = SessionWith(PairLick);
            var before = Describe(session);
            var changes = 0;
            session.Changed += () => changes++;

            Assert.Throws<InvalidOperationException>(() => session.PlaceFromBench(PairLick, 2));
            Assert.Throws<InvalidOperationException>(() => session.PlaceFromBench(TripleScratch, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => session.PlaceFromBench(PairLick, 4));
            Assert.Throws<ArgumentOutOfRangeException>(() => session.PlaceFromBench(PairLick, -1));
            Assert.Throws<ArgumentException>(() => session.PlaceFromBench(default, 0));

            Assert.That(Describe(session), Is.EqualTo(before));
            Assert.That(changes, Is.Zero);
        }

        /// [2026-12-10 생성] 자리의 개미핥기를 열린 빈 자리로 옮긴다 (D-32)
        [Test]
        public void ShouldMoveAnteaterToOpenEmptySpot()
        {
            var session = SessionWith(PairLick);
            session.PlaceFromBench(PairLick, 0);
            var changes = 0;
            session.Changed += () => changes++;

            session.MoveSpot(0, 1);

            Assert.That(session.Placement.Occupants[0].IsEmpty, Is.True);
            Assert.That(session.Placement.Occupants[1], Is.EqualTo(PairLick));
            Assert.That(changes, Is.EqualTo(1));
        }

        /// [2026-12-10 생성] 개미핥기가 있는 자리로 옮기면 둘이 자리를 바꾼다 (D-32, 작업계획 2단계 '모델이 잡은 것'의 '끌어 놓기')
        [Test]
        public void ShouldSwapAnteatersWhenMovingOntoOccupiedSpot()
        {
            var session = SessionWith(PairLick, Flush);
            session.PlaceFromBench(PairLick, 0);
            session.PlaceFromBench(Flush, 1);

            session.MoveSpot(1, 0);

            Assert.That(session.Placement.Occupants[0], Is.EqualTo(Flush));
            Assert.That(session.Placement.Occupants[1], Is.EqualTo(PairLick));
            Assert.That(session.Bench.Slots, Is.Empty);
        }

        /// [2026-12-10 생성] 빈 자리에서는 옮길 것이 없고, 잠긴 자리로는 옮길 수 없다. 같은 자리로 옮기면 아무 일도 없다
        [Test]
        public void ShouldRejectMoveFromEmptyOrToLockedSpotAndIgnoreSameSpot()
        {
            var session = SessionWith(PairLick);
            session.PlaceFromBench(PairLick, 0);
            var before = Describe(session);
            var changes = 0;
            session.Changed += () => changes++;

            Assert.Throws<InvalidOperationException>(() => session.MoveSpot(1, 0));
            Assert.Throws<InvalidOperationException>(() => session.MoveSpot(0, 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => session.MoveSpot(0, 4));
            Assert.Throws<ArgumentOutOfRangeException>(() => session.MoveSpot(-1, 0));
            session.MoveSpot(0, 0);

            Assert.That(Describe(session), Is.EqualTo(before));
            Assert.That(changes, Is.Zero);
        }

        /// [2026-12-10 생성] 자리의 개미핥기를 대기석으로 내리면 같은 족보·계열·별 등급의 칸에 다시 쌓인다 (D-31, 작업계획 2단계 '모델이 잡은 것'의 '대기석으로 내리기')
        [Test]
        public void ShouldReturnAnteaterToBenchAndStackWithSameKind()
        {
            var session = SessionWith(PairLick, PairLick);
            session.PlaceFromBench(PairLick, 1);
            var changes = 0;
            session.Changed += () => changes++;

            session.ReturnToBench(1);

            Assert.That(session.Placement.Occupants[1].IsEmpty, Is.True);
            Assert.That(session.Bench.Slots.Count, Is.EqualTo(1));
            Assert.That(CountOnBench(session, PairLick), Is.EqualTo(2));
            Assert.That(changes, Is.EqualTo(1));
        }

        /// [2026-12-10 생성] 빈 자리는 내릴 것이 없어 거절한다
        [Test]
        public void ShouldRejectReturningFromEmptySpot()
        {
            var session = SessionWith();

            Assert.Throws<InvalidOperationException>(() => session.ReturnToBench(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => session.ReturnToBench(4));
        }
    }
}
