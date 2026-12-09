using System.Collections;
using System.Linq;
using AntEaterWar.Dice;
using AntEaterWar.UI;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 판 화면의 굴림 연출, 건너뛰기, 빠른 굴림 (D-64, D-65, D-104, D-147). 연출 시간은 테스트가 넣는다. 끝까지 기다리는 대신 건너뛰기로 끝낸다
    public sealed class RollEffectTests
    {
        private BoardFixture _board;

        [UnitySetUp]
        public IEnumerator OpenBoard()
        {
            _board = new BoardFixture();
            yield return _board.Create(BoardFixture.NewSession());
            _board.Settings.RollDuration = 100f;
            _board.Settings.QuickRollDuration = 50f;
            BoardFixture.Click(_board.Q<Button>("draw-button"));
            yield return null;
        }

        [TearDown]
        public void DestroyBoard()
        {
            _board.Dispose();
        }

        private DieView[] Dice => _board.Q<VisualElement>("dice-row").Query<DieView>().ToList().ToArray();

        /// [2026-12-10 생성] 굴리면 결과는 이미 정해져 있지만 연출이 도는 동안 미리보기와 일람의 강조를 드러내지 않고, 굴리기·확정·남기기가 눌리지 않는다 (D-104, 작업계획 1단계 '모델이 잡은 것'의 '연출 중의 조작')
        [UnityTest]
        public IEnumerator ShouldHidePreviewAndLockControlsWhileRolling()
        {
            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;

            Assert.That(_board.Session.Preview, Is.Not.Null, "결과는 굴린 순간 정해진다");
            Assert.That(_board.Screen.IsRolling, Is.True);
            Assert.That(_board.Q<Label>("preview-hand").text, Is.Empty);
            Assert.That(_board.Q<Label>("preview-anteater").text, Is.Empty);
            Assert.That(_board.Root.Query<VisualElement>(className: "hand-row--current").ToList(), Is.Empty);
            Assert.That(_board.Q<Button>("roll-button").enabledSelf, Is.False);
            Assert.That(_board.Q<Button>("confirm-button").enabledSelf, Is.False);
            Assert.That(Dice.Any(die => die.enabledSelf), Is.False);
        }

        /// [2026-12-10 생성] 연출 중에 주사위판의 어느 곳을 눌러도 건너뛰고, 주사위가 제자리에서 정해진 면을 보이며 미리보기와 강조가 나온다 (D-65, D-147)
        [UnityTest]
        public IEnumerator ShouldSkipRollWhenTrayIsPressedAnywhere()
        {
            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;

            BoardFixture.PressAt(_board.Root.panel, _board.Q<VisualElement>("hand-list").worldBound.center);
            yield return null;

            Assert.That(_board.Screen.IsRolling, Is.False);
            for (var i = 0; i < HandRules.DiceCount; i++)
            {
                Assert.That(Dice[i].Face, Is.EqualTo(_board.Session.Faces[i]), $"{i}번 주사위의 면");
                Assert.That(Dice[i].style.translate.keyword, Is.EqualTo(StyleKeyword.Null), $"{i}번 주사위가 제자리가 아니다");
            }

            Assert.That(_board.Q<Label>("preview-hand").text, Is.Not.Empty);
            Assert.That(_board.Root.Query<VisualElement>(className: "hand-row--current").ToList(), Has.Count.EqualTo(1));
            Assert.That(_board.Q<Button>("confirm-button").enabledSelf, Is.True);
        }

        /// [2026-12-10 생성] 건너뛴 누름은 그 자리의 버튼이나 주사위의 조작으로 이어지지 않는다. 굴리기 버튼 자리를 눌러 건너뛰어도 다시 굴리지 않고, 주사위의 제자리를 눌러도 남기지 않고, 닫기 자리를 눌러도 닫히지 않는다 (D-147)
        [UnityTest]
        public IEnumerator ShouldNotTurnSkippingPressIntoControlAction()
        {
            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;

            BoardFixture.PressAt(_board.Root.panel, _board.Q<Button>("roll-button").worldBound.center);
            yield return null;
            Assert.That(_board.Screen.IsRolling, Is.False);
            Assert.That(_board.Session.RollCount, Is.EqualTo(1));

            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;
            BoardFixture.PressAt(_board.Root.panel, Dice[0].parent.LocalToWorld(Dice[0].layout.center));
            yield return null;
            Assert.That(_board.Session.Held[0], Is.False);

            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;
            BoardFixture.PressAt(_board.Root.panel, _board.Q<Button>("close-button").worldBound.center);
            yield return null;
            Assert.That(_board.Screen.IsTrayOpen, Is.True);
            Assert.That(_board.Session.RollCount, Is.EqualTo(3));
        }

        /// [2026-12-10 생성] 다시 굴릴 때 남긴 주사위는 움직이지 않고 제 면을 그대로 보인다
        [UnityTest]
        public IEnumerator ShouldKeepHeldDiceStillWhileRerolling()
        {
            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;
            BoardFixture.PressAt(_board.Root.panel, _board.Q<VisualElement>("hand-list").worldBound.center);
            yield return null;
            BoardFixture.Click(Dice[1]);
            yield return null;
            var held = _board.Session.Faces[1];

            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;
            yield return null;

            Assert.That(_board.Screen.IsRolling, Is.True);
            Assert.That(Dice[1].Face, Is.EqualTo(held));
            Assert.That(Dice[1].style.translate.keyword, Is.EqualTo(StyleKeyword.Null));
            Assert.That(Dice[0].style.translate.keyword, Is.Not.EqualTo(StyleKeyword.Null), "굴리는 주사위는 연출이 움직인다");
        }

        /// [2026-12-10 생성] 연출 시간이 지나면 스스로 끝나고 미리보기가 나온다. 아주 짧은 시간을 넣고 몇 프레임만 기다린다
        [UnityTest]
        public IEnumerator ShouldEndRollByItselfWhenDurationPasses()
        {
            _board.Settings.RollDuration = 0.0001f;
            BoardFixture.Click(_board.Q<Button>("roll-button"));
            for (var frame = 0; frame < 30 && _board.Screen.IsRolling; frame++)
            {
                yield return null;
            }

            Assert.That(_board.Screen.IsRolling, Is.False);
            Assert.That(_board.Q<Label>("preview-hand").text, Is.Not.Empty);
        }

        /// [2026-12-10 생성] 빠른 굴림이 켜져 있으면 연출이 늘 빠른 굴림의 시간으로 나온다. 플레이 중에 켜도 다음 굴림부터 받는다 (D-65)
        [UnityTest]
        public IEnumerator ShouldUseQuickRollDurationWhenQuickRollIsOn()
        {
            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;
            Assert.That(_board.Screen.RollAnimationDuration, Is.EqualTo(100f));
            BoardFixture.PressAt(_board.Root.panel, _board.Q<VisualElement>("hand-list").worldBound.center);
            yield return null;

            _board.Settings.QuickRoll = true;
            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;

            Assert.That(_board.Screen.IsRolling, Is.True);
            Assert.That(_board.Screen.RollAnimationDuration, Is.EqualTo(50f));
        }
    }
}
