using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 판 화면의 간식, 뽑기 버튼, 주사위판 여닫기 (기획서 3절 '뽑기 한 번의 순서' 1, D-22, D-63, D-103)
    public sealed class BoardHudTests
    {
        private BoardFixture _board;

        [UnitySetUp]
        public IEnumerator CreateBoard()
        {
            _board = new BoardFixture();
            yield return _board.Create(BoardFixture.NewSession());
        }

        [TearDown]
        public void DestroyBoard()
        {
            _board.Dispose();
        }

        /// [2026-12-10 생성] UXML에 키(#키)로 쓴 글자는 번역표의 지금 언어 글자로 바뀌어 보인다 (D-108)
        [Test]
        public void ShouldReplaceEveryUxmlKeyWithTextFromStringTable()
        {
            _board.Root.Query<TextElement>().ForEach(element =>
                Assert.That(element.text, Does.Not.StartWith("#"), element.name + "의 글자가 키 그대로다"));
            Assert.That(_board.Root.Q<Button>("draw-button").Q<Label>(className: "draw-button__title").text, Is.EqualTo(_board.Table.Get("hud.draw")));
        }

        /// [2026-12-10 생성] 가진 간식과 다음 뽑기 값이 보인다 (D-22, 판 화면의 UI 요소 '재화'와 '뽑기 버튼')
        [Test]
        public void ShouldShowSnacksAndNextDrawCost()
        {
            Assert.That(_board.Q<Label>("snacks").text, Is.EqualTo(string.Format(_board.Table.Get("hud.snacks"), 100)));
            Assert.That(_board.Q<Label>("draw-cost").text, Is.EqualTo(string.Format(_board.Table.Get("hud.draw_cost"), 10)));
        }

        /// [2026-12-10 생성] 주사위판은 처음에 닫혀 있고, 뽑기 버튼을 누르면 뜬다. 뜰 때는 뽑기 값을 내지 않는다 (뽑기 순서 1)
        [UnityTest]
        public IEnumerator ShouldOpenDiceTrayWithoutPayingWhenDrawButtonIsPressed()
        {
            var overlay = _board.Q<VisualElement>("dice-overlay");
            Assert.That(_board.Screen.IsTrayOpen, Is.False);
            Assert.That(BoardFixture.IsShown(overlay), Is.False);

            BoardFixture.Click(_board.Q<Button>("draw-button"));
            yield return null;

            Assert.That(_board.Screen.IsTrayOpen, Is.True);
            Assert.That(BoardFixture.IsShown(overlay), Is.True);
            Assert.That(_board.Session.Snacks, Is.EqualTo(100));
            Assert.That(_board.Session.DrawCount, Is.Zero);
        }

        /// [2026-12-10 생성] 굴리기 전에는 닫기 버튼으로 그냥 닫는다 (뽑기 순서 1)
        [UnityTest]
        public IEnumerator ShouldCloseDiceTrayBeforeRolling()
        {
            BoardFixture.Click(_board.Q<Button>("draw-button"));
            yield return null;

            BoardFixture.Click(_board.Q<Button>("close-button"));
            yield return null;

            Assert.That(_board.Screen.IsTrayOpen, Is.False);
            Assert.That(BoardFixture.IsShown(_board.Q<VisualElement>("dice-overlay")), Is.False);
            Assert.That(_board.Session.Snacks, Is.EqualTo(100));
        }

        /// [2026-12-10 생성] [기본값] 주사위판이 떠 있는 동안 그 아래의 뽑기 버튼은 가려져 눌리지 않는다. 주사위판은 화면을 덮어도 된다 (D-103, 작업계획 1단계 '모델이 잡은 것'의 '화면 배치')
        [UnityTest]
        public IEnumerator ShouldCoverBoardBehindOpenDiceTray()
        {
            BoardFixture.Click(_board.Q<Button>("draw-button"));
            yield return null;

            var drawButton = _board.Q<Button>("draw-button");
            var picked = _board.Root.panel.Pick(drawButton.worldBound.center);
            Assert.That(picked == drawButton || drawButton.Contains(picked), Is.False, "주사위판이 뜬 동안 뽑기 버튼이 눌린다");
        }
    }
}
