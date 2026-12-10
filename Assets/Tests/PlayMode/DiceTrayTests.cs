using System.Collections;
using System.Linq;
using AntEaterWar.Dice;
using AntEaterWar.Localization;
using AntEaterWar.Run;
using AntEaterWar.UI;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 주사위판의 조작. 굴리기, 남기기, 남은 굴림, 확정, 미리보기, 족보 일람 (기획서 3절 '뽑기 한 번의 순서', D-21, D-102, D-104, D-146). 연출 시간은 0이다
    public sealed class DiceTrayTests
    {
        private BoardFixture _board;

        [TearDown]
        public void DestroyBoard()
        {
            _board?.Dispose();
        }

        private IEnumerator OpenBoard(RunSession session)
        {
            _board = new BoardFixture();
            yield return _board.Create(session);
            BoardFixture.Click(_board.Q<Button>("draw-button"));
            yield return null;
        }

        private DieView[] Dice => _board.Q<VisualElement>("dice-row").Query<DieView>().ToList().ToArray();

        /// [2026-12-10 생성] 굴리기 전에는 주사위 자리가 비고(면이 없음), 미리보기가 비고, 일람에 강조가 없다. 굴리기는 켜지고 남은 굴림 3이 보이며, 확정은 꺼지고, 주사위는 눌리지 않는다
        [UnityTest]
        public IEnumerator ShouldShowEmptyTrayBeforeRolling()
        {
            yield return OpenBoard(BoardFixture.NewSession());

            Assert.That(Dice, Has.Length.EqualTo(HandRules.DiceCount));
            Assert.That(Dice.All(die => die.IsEmpty), Is.True);
            Assert.That(Dice.Any(die => die.enabledSelf), Is.False);
            AssertPreviewEmpty();
            Assert.That(_board.Q<Button>("roll-button").enabledSelf, Is.True);
            Assert.That(_board.Q<Label>("rolls-left").text, Is.EqualTo(string.Format(_board.Table.Get("dice.rolls_left"), 3)));
            Assert.That(_board.Q<Button>("confirm-button").enabledSelf, Is.False);
        }

        /// [2026-12-10 생성] 간식이 뽑기 값보다 적으면 처음 굴리기가 꺼진다 (D-22, 작업계획 1단계 '모델이 잡은 것'의 '굴리기가 꺼지는 때')
        [UnityTest]
        public IEnumerator ShouldDisableRollWhenSnacksAreShortOfDrawCost()
        {
            yield return OpenBoard(BoardFixture.NewSession(startingSnacks: 9));

            Assert.That(_board.Q<Button>("roll-button").enabledSelf, Is.False);
        }

        /// [2026-12-10 생성] 굴리기를 처음 누르면 뽑기 값을 내고 주사위 5개가 판의 면으로 보이며, 남은 굴림이 줄고 확정이 켜진다 (뽑기 순서 2, 4)
        [UnityTest]
        public IEnumerator ShouldPayDrawCostAndShowRolledFacesWhenRollIsPressed()
        {
            yield return OpenBoard(BoardFixture.NewSession());

            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;

            Assert.That(_board.Session.Snacks, Is.EqualTo(90));
            Assert.That(_board.Session.RollCount, Is.EqualTo(1));
            Assert.That(_board.Q<Label>("snacks").text, Is.EqualTo(string.Format(_board.Table.Get("hud.snacks"), 90)));
            for (var i = 0; i < HandRules.DiceCount; i++)
            {
                Assert.That(Dice[i].IsEmpty, Is.False);
                Assert.That(Dice[i].Face, Is.EqualTo(_board.Session.Faces[i]), $"{i}번 주사위");
            }

            Assert.That(_board.Q<Label>("rolls-left").text, Is.EqualTo(string.Format(_board.Table.Get("dice.rolls_left"), 2)));
            Assert.That(_board.Q<Button>("confirm-button").enabledSelf, Is.True);
        }

        /// [2026-12-10 생성] 굴린 뒤 미리보기에 족보, 개미핥기, 계열(표식과 이름), 별이 보이고 일람에서 그 족보만 강조된다 (D-104, D-146)
        [UnityTest]
        public IEnumerator ShouldShowPreviewAndHighlightHandAfterRolling()
        {
            yield return OpenBoard(BoardFixture.RolledSession("11345", "LLSHL", Affinity.Lick));

            var preview = _board.Session.Preview.Value;
            Assert.That(preview.Hand, Is.EqualTo(Hand.OnePair));
            Assert.That(preview.Stars, Is.EqualTo(1));
            Assert.That(_board.Q<Label>("preview-hand").text, Is.EqualTo(_board.Table.Get(TextKeys.HandName(Hand.OnePair))));
            Assert.That(_board.Q<Label>("preview-anteater").text, Is.EqualTo(_board.Table.Get(TextKeys.AnteaterName(preview.AnteaterId))));
            Assert.That(_board.Q<Label>("preview-affinity-name").text, Is.EqualTo(_board.Table.Get(TextKeys.AffinityName(Affinity.Lick))));
            var mark = _board.Q<AffinityMark>("preview-affinity-mark");
            Assert.That(BoardFixture.IsShown(mark), Is.True);
            Assert.That(mark.Affinity, Is.EqualTo(Affinity.Lick));
            Assert.That(_board.Q<Label>("preview-stars").text, Is.EqualTo("★"));
            AssertOnlyHighlighted(Hand.OnePair);
        }

        /// [2026-12-10 생성] 별 등급이 없는 족보는 미리보기에 별이 보이지 않는다 (D-66, D-104)
        [UnityTest]
        public IEnumerator ShouldShowNoStarsForHandWithoutStarGrades()
        {
            yield return OpenBoard(BoardFixture.RolledSession("12346", "LSHLS", Affinity.Lick));

            Assert.That(_board.Session.Preview.Value.Hand, Is.EqualTo(Hand.SmallStraight));
            Assert.That(_board.Q<Label>("preview-stars").text, Is.Empty);
            AssertOnlyHighlighted(Hand.SmallStraight);
        }

        /// [2026-12-10 생성] 족보 일람은 낮은 족보부터 11줄이고, 줄마다 족보의 이름과 조건이 있다 (D-146). [기본값] 낮은 족보부터 놓는다 (작업계획 1단계 '모델이 잡은 것'의 '늘어놓는 방향')
        [UnityTest]
        public IEnumerator ShouldListElevenHandsFromLowestWithNameAndRule()
        {
            yield return OpenBoard(BoardFixture.NewSession());

            var rows = _board.Q<VisualElement>("hand-list").Query<VisualElement>(className: "hand-row").ToList();
            Assert.That(rows, Has.Count.EqualTo(11));
            for (var i = 0; i < rows.Count; i++)
            {
                var labels = rows[i].Query<Label>().ToList();
                Assert.That(labels[0].text, Is.EqualTo(_board.Table.Get(TextKeys.HandName((Hand)i))), $"{i}번째 줄의 이름");
                Assert.That(labels[1].text, Is.EqualTo(_board.Table.Get(TextKeys.HandRule((Hand)i))), $"{i}번째 줄의 조건");
            }
        }

        /// [2026-12-10 생성] 족보 일람의 머리에 "가장 높은 족보가 된다"는 안내 한 줄이 보이고, 글자는 번역표의 값이며, 첫 족보 줄보다 위에 겹치지 않게 있다 (기획서 D-148)
        [UnityTest]
        public IEnumerator ShouldShowHighestHandNoteAboveFirstHandRow()
        {
            yield return OpenBoard(BoardFixture.NewSession());

            var list = _board.Q<VisualElement>("hand-list");
            var note = _board.Q<Label>("hand-note");
            var firstRow = list.Query<VisualElement>(className: "hand-row").First();
            Assert.That(list.Contains(note), Is.True, "안내는 족보 일람 안에 있다");
            Assert.That(BoardFixture.IsShown(note), Is.True);
            Assert.That(note.worldBound.height, Is.GreaterThan(0f));
            Assert.That(note.text, Is.EqualTo(_board.Table.Get("dice.highest_hand")));
            Assert.That(note.worldBound.yMax, Is.LessThanOrEqualTo(firstRow.worldBound.yMin), "안내가 첫 족보 줄보다 위에 있다");
        }

        /// [2026-12-10 생성] 굴린 뒤 주사위를 누르면 남긴 표시가 켜지고 다시 누르면 꺼진다. 남긴 주사위에는 표시가 보인다 (뽑기 순서 3)
        [UnityTest]
        public IEnumerator ShouldToggleHeldMarkWhenDieIsPressedAfterRolling()
        {
            yield return OpenBoard(BoardFixture.RolledSession("11345", "LLSHL", Affinity.Lick));

            BoardFixture.Click(Dice[2]);
            yield return null;
            Assert.That(_board.Session.Held[2], Is.True);
            Assert.That(Dice[2].ClassListContains("die--held"), Is.True);
            Assert.That(Dice.Count(die => die.ClassListContains("die--held")), Is.EqualTo(1));

            BoardFixture.Click(Dice[2]);
            yield return null;
            Assert.That(_board.Session.Held[2], Is.False);
            Assert.That(Dice[2].ClassListContains("die--held"), Is.False);
        }

        /// [2026-12-10 생성] 3번을 다 굴리면 굴리기와 남기기가 꺼지고 확정만 남는다 (뽑기 순서 4)
        [UnityTest]
        public IEnumerator ShouldLeaveOnlyConfirmAfterMaxRolls()
        {
            yield return OpenBoard(BoardFixture.RolledSession("11345", "LLSHL", Affinity.Lick, rollCount: 3));

            Assert.That(_board.Q<Button>("roll-button").enabledSelf, Is.False);
            Assert.That(_board.Q<Label>("rolls-left").text, Is.EqualTo(string.Format(_board.Table.Get("dice.rolls_left"), 0)));
            Assert.That(Dice.Any(die => die.enabledSelf), Is.False);
            Assert.That(_board.Q<Button>("confirm-button").enabledSelf, Is.True);
        }

        /// [2026-12-10 생성] 확정하면 개미핥기가 대기석에 들어가고, 주사위판은 열린 채 굴리기 전 모습으로 돌아간다 (뽑기 순서 6, 7). [기본값] 확정한 뒤 (작업계획 1단계 '모델이 잡은 것')
        [UnityTest]
        public IEnumerator ShouldBenchAnteaterAndResetOpenTrayWhenConfirmIsPressed()
        {
            yield return OpenBoard(BoardFixture.RolledSession("11345", "LLSHL", Affinity.Lick));

            BoardFixture.Click(_board.Q<Button>("confirm-button"));
            yield return null;

            Assert.That(_board.Session.Bench.Slots, Has.Count.EqualTo(1));
            Assert.That(_board.Screen.IsTrayOpen, Is.True);
            Assert.That(Dice.All(die => die.IsEmpty), Is.True);
            AssertPreviewEmpty();
            Assert.That(_board.Q<Button>("roll-button").enabledSelf, Is.True);
            Assert.That(_board.Q<Button>("confirm-button").enabledSelf, Is.False);
        }

        /// [2026-12-10 생성] 굴리는 도중에 주사위판을 닫았다 열어도 굴린 면, 남긴 표시, 미리보기가 그대로다 (뽑기 순서 8, D-103)
        [UnityTest]
        public IEnumerator ShouldKeepRolledStateWhenTrayIsClosedAndReopened()
        {
            yield return OpenBoard(BoardFixture.NewSession());
            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;
            BoardFixture.Click(Dice[0]);
            yield return null;
            var faces = _board.Session.Faces.ToArray();
            var hand = _board.Q<Label>("preview-hand").text;

            BoardFixture.Click(_board.Q<Button>("close-button"));
            yield return null;
            Assert.That(_board.Screen.IsTrayOpen, Is.False);
            BoardFixture.Click(_board.Q<Button>("draw-button"));
            yield return null;

            Assert.That(_board.Session.RollCount, Is.EqualTo(1));
            Assert.That(Dice.Select(die => die.Face), Is.EqualTo(faces));
            Assert.That(Dice[0].ClassListContains("die--held"), Is.True);
            Assert.That(_board.Q<Label>("preview-hand").text, Is.EqualTo(hand).And.Not.Empty);
        }

        private void AssertPreviewEmpty()
        {
            Assert.That(_board.Q<Label>("preview-hand").text, Is.Empty);
            Assert.That(_board.Q<Label>("preview-anteater").text, Is.Empty);
            Assert.That(_board.Q<Label>("preview-affinity-name").text, Is.Empty);
            Assert.That(_board.Q<Label>("preview-stars").text, Is.Empty);
            Assert.That(BoardFixture.IsShown(_board.Q<AffinityMark>("preview-affinity-mark")), Is.False);
            Assert.That(_board.Root.Query<VisualElement>(className: "hand-row--current").ToList(), Is.Empty);
        }

        private void AssertOnlyHighlighted(Hand hand)
        {
            var rows = _board.Q<VisualElement>("hand-list").Query<VisualElement>(className: "hand-row").ToList();
            for (var i = 0; i < rows.Count; i++)
            {
                Assert.That(rows[i].ClassListContains("hand-row--current"), Is.EqualTo(i == (int)hand), $"{(Hand)i} 줄의 강조");
            }
        }
    }
}
