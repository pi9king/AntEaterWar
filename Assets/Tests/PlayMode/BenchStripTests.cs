using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AntEaterWar.Anteaters;
using AntEaterWar.Dice;
using AntEaterWar.Localization;
using AntEaterWar.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 화면 아래의 대기석 띠. 여닫기, 칸의 순서와 내용, 넘김 (D-68, D-128, D-143)
    public sealed class BenchStripTests
    {
        private BoardFixture _board;

        [TearDown]
        public void DestroyBoard()
        {
            _board?.Dispose();
        }

        private IEnumerator OpenBoard(BenchSlot[] bench, int width = 1920, int height = 1080)
        {
            _board = new BoardFixture();
            yield return _board.Create(BoardFixture.SessionWithBench(bench), width, height);
        }

        private List<BenchSlotView> Slots => _board.Q<VisualElement>("bench-slots").Query<BenchSlotView>().ToList();

        private List<int> ShownSlots => Slots.Select((slot, index) => (slot, index)).Where(s => BoardFixture.IsShown(s.slot)).Select(s => s.index).ToList();

        private static BenchSlot Slot(Hand hand, Affinity affinity, int stars, int count = 1)
        {
            return new BenchSlot { AnteaterId = BasicAnteaters.IdOf(hand), Affinity = affinity, Stars = stars, Count = count };
        }

        /// [2026-12-10 생성] 족보 11종 × 계열 3종의 서로 다른 칸 33개. 한 쪽에 다 들어가지 않는다
        private static BenchSlot[] ManySlots()
        {
            var slots = new List<BenchSlot>();
            foreach (Hand hand in System.Enum.GetValues(typeof(Hand)))
            {
                foreach (Affinity affinity in System.Enum.GetValues(typeof(Affinity)))
                {
                    slots.Add(Slot(hand, affinity, 1));
                }
            }

            return slots.ToArray();
        }

        /// [2026-12-10 생성] 대기석의 칸이 판의 칸 순서대로 놓이고, 칸마다 족보 이름, 계열 표식, 별, 수량이 보인다 (D-48, D-128)
        [UnityTest]
        public IEnumerator ShouldShowSlotsInBenchOrderWithNameMarkStarsAndCount()
        {
            yield return OpenBoard(new[]
            {
                Slot(Hand.Triple, Affinity.Lick, 2, 3),
                Slot(Hand.OnePair, Affinity.Headbutt, 1),
                Slot(Hand.SmallStraight, Affinity.Scratch, 0),
            });

            var slots = Slots;
            Assert.That(slots, Has.Count.EqualTo(3));
            var expected = _board.Session.Bench.Slots;
            for (var i = 0; i < slots.Count; i++)
            {
                var hand = BasicAnteaters.HandOf(expected[i].AnteaterId);
                Assert.That(slots[i].Q<Label>("bench-slot-name").text, Is.EqualTo(_board.Table.Get(TextKeys.HandName(hand))), $"{i}번 칸의 이름");
                Assert.That(slots[i].Q<AffinityMark>("bench-slot-mark").Affinity, Is.EqualTo(expected[i].Affinity), $"{i}번 칸의 표식");
                Assert.That(slots[i].Q<Label>("bench-slot-stars").text, Is.EqualTo(new string('★', expected[i].Stars)), $"{i}번 칸의 별");
                Assert.That(slots[i].Q<Label>("bench-slot-count").text, Is.EqualTo(string.Format(_board.Table.Get("bench.count"), expected[i].Count)), $"{i}번 칸의 수량");
            }

            Assert.That(slots[0].Q<Label>("bench-slot-name").text, Is.EqualTo(_board.Table.Get(TextKeys.HandName(Hand.OnePair))));
        }

        /// [2026-12-10 생성] 확정하면 대기석 띠에 칸이 생기고, 같은 족보·계열·별을 또 확정하면 그 칸의 수량이 는다 (D-48)
        [UnityTest]
        public IEnumerator ShouldAddSlotAndStackCountWhenConfirmed()
        {
            _board = new BoardFixture();
            yield return _board.Create(BoardFixture.RolledSession("11345", "LLSHL", Affinity.Lick, 1, Slot(Hand.Triple, Affinity.Lick, 1)));
            var expected = _board.Session.Preview.Value;
            BoardFixture.Click(_board.Q<Button>("draw-button"));
            yield return null;
            BoardFixture.Click(_board.Q<Button>("confirm-button"));
            yield return null;

            Assert.That(Slots, Has.Count.EqualTo(2));
            Assert.That(Slots[0].Q<Label>("bench-slot-name").text, Is.EqualTo(_board.Table.Get(TextKeys.HandName(expected.Hand))));
            Assert.That(Slots[0].Q<Label>("bench-slot-count").text, Is.EqualTo(string.Format(_board.Table.Get("bench.count"), 1)));

            _board.Dispose();
            _board = new BoardFixture();
            yield return _board.Create(BoardFixture.RolledSession("11345", "LLSHL", Affinity.Lick, 1, Slot(expected.Hand, expected.Affinity, expected.Stars)));
            BoardFixture.Click(_board.Q<Button>("draw-button"));
            yield return null;
            BoardFixture.Click(_board.Q<Button>("confirm-button"));
            yield return null;

            Assert.That(Slots, Has.Count.EqualTo(1));
            Assert.That(Slots[0].Q<Label>("bench-slot-count").text, Is.EqualTo(string.Format(_board.Table.Get("bench.count"), 2)));
        }

        /// [2026-12-10 생성] 여닫는 버튼으로 대기석 띠를 접고 편다. 접어도 여닫는 버튼은 남는다 (D-68)
        [UnityTest]
        public IEnumerator ShouldCollapseAndExpandStripWhenToggleIsPressed()
        {
            yield return OpenBoard(new[] { Slot(Hand.OnePair, Affinity.Lick, 1) });
            var strip = _board.Q<VisualElement>("bench-strip");
            Assert.That(BoardFixture.IsShown(strip), Is.True);

            BoardFixture.Click(_board.Q<Button>("bench-toggle"));
            yield return null;
            Assert.That(BoardFixture.IsShown(strip), Is.False);
            Assert.That(BoardFixture.IsShown(_board.Q<Button>("bench-toggle")), Is.True);

            BoardFixture.Click(_board.Q<Button>("bench-toggle"));
            yield return null;
            Assert.That(BoardFixture.IsShown(strip), Is.True);
        }

        /// [2026-12-10 생성] 칸이 띠에 다 들어가면 넘김 버튼이 둘 다 꺼진다 (D-143)
        [UnityTest]
        public IEnumerator ShouldDisablePageButtonsWhenAllSlotsFit()
        {
            yield return OpenBoard(new[] { Slot(Hand.OnePair, Affinity.Lick, 1), Slot(Hand.Triple, Affinity.Scratch, 2) });

            Assert.That(ShownSlots, Is.EqualTo(new[] { 0, 1 }));
            Assert.That(_board.Q<Button>("bench-prev").enabledSelf, Is.False);
            Assert.That(_board.Q<Button>("bench-next").enabledSelf, Is.False);
        }

        /// [2026-12-10 생성] 칸이 넘치면 한 쪽만 보이고, 양 끝의 버튼으로 한 쪽씩 넘긴다. 첫 쪽에서는 앞 버튼이, 끝 쪽에서는 뒤 버튼이 꺼진다 (D-143)
        [UnityTest]
        public IEnumerator ShouldPageSlotsWithEndButtons()
        {
            var bench = ManySlots();
            yield return OpenBoard(bench);
            var perPage = ShownSlots.Count;
            Assert.That(perPage, Is.GreaterThan(0).And.LessThan(bench.Length));
            Assert.That(ShownSlots, Is.EqualTo(Enumerable.Range(0, perPage)));
            Assert.That(_board.Q<Button>("bench-prev").enabledSelf, Is.False);
            Assert.That(_board.Q<Button>("bench-next").enabledSelf, Is.True);

            BoardFixture.Click(_board.Q<Button>("bench-next"));
            yield return null;
            Assert.That(ShownSlots.First(), Is.EqualTo(perPage));
            Assert.That(_board.Q<Button>("bench-prev").enabledSelf, Is.True);

            var pages = (bench.Length + perPage - 1) / perPage;
            for (var page = 2; page < pages; page++)
            {
                BoardFixture.Click(_board.Q<Button>("bench-next"));
                yield return null;
            }

            Assert.That(ShownSlots.Last(), Is.EqualTo(bench.Length - 1));
            Assert.That(_board.Q<Button>("bench-next").enabledSelf, Is.False);

            BoardFixture.Click(_board.Q<Button>("bench-prev"));
            yield return null;
            Assert.That(ShownSlots.First(), Is.EqualTo((pages - 2) * perPage));
        }

        /// [2026-12-10 생성] 띠 위에서 마우스 휠을 아래로 굴리면 다음 쪽, 위로 굴리면 앞 쪽으로 넘긴다 (D-143)
        [UnityTest]
        public IEnumerator ShouldPageSlotsWithMouseWheel()
        {
            yield return OpenBoard(ManySlots());
            var perPage = ShownSlots.Count;
            var center = _board.Q<VisualElement>("bench-strip").worldBound.center;

            BoardFixture.WheelAt(_board.Root.panel, center, 1f);
            yield return null;
            Assert.That(ShownSlots.First(), Is.EqualTo(perPage));

            BoardFixture.WheelAt(_board.Root.panel, center, -1f);
            yield return null;
            Assert.That(ShownSlots.First(), Is.EqualTo(0));
        }

        /// [2026-12-10 생성] 화면이 넓으면 한 쪽에 칸이 더 들어간다(21:9가 16:9보다 많다)
        [UnityTest]
        public IEnumerator ShouldFitMoreSlotsOnWiderScreen()
        {
            yield return OpenBoard(ManySlots());
            var narrow = ShownSlots.Count;
            _board.Dispose();

            yield return OpenBoard(ManySlots(), 2560, 1080);
            Assert.That(ShownSlots.Count, Is.GreaterThan(narrow));
        }
    }
}
