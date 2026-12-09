using System.Collections;
using System.Linq;
using AntEaterWar.Data;
using AntEaterWar.Dice;
using AntEaterWar.UI;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 주사위 면의 두 방식. 연출 설정의 값으로 고르고 플레이 중에 바꿔도 바로 받는다. 어느 방식을 쓸지는 사용자가 화면을 보고 고른다 (기획서 7절 '미정', 작업계획 1단계 끝나는 기준 9)
    public sealed class DieFaceStyleTests
    {
        private BoardFixture _board;

        [UnitySetUp]
        public IEnumerator OpenBoard()
        {
            _board = new BoardFixture();
            yield return _board.Create(BoardFixture.RolledSession("11345", "LLSHL", Affinity.Lick));
            BoardFixture.Click(_board.Q<Button>("draw-button"));
            yield return null;
        }

        [TearDown]
        public void DestroyBoard()
        {
            _board.Dispose();
        }

        private DieView[] Dice => _board.Q<VisualElement>("dice-row").Query<DieView>().ToList().ToArray();

        /// [2026-12-10 생성] 방식 가(문양 모양의 점)에서는 면의 바탕에 색을 입히지 않고 작은 표식도 없다
        [UnityTest]
        public IEnumerator ShouldDrawPlainFaceWithoutCornerMarkInSymbolPipsStyle()
        {
            yield return null;

            foreach (var die in Dice)
            {
                Assert.That(die.FaceStyle, Is.EqualTo(DieFaceStyle.SymbolPips));
                Assert.That(die.ClassListContains(DieView.ColoredUssClassName), Is.False);
                Assert.That(BoardFixture.IsShown(die.Q<AffinityMark>("die-mark")), Is.False);
            }
        }

        /// [2026-12-10 생성] 방식 나(색 면)로 바꾸면 면마다 문양의 바탕색 클래스가 붙고, 작은 표식이 그 면의 문양을 보인다. 플레이 중에 설정을 바꿔도 바로 받는다
        [UnityTest]
        public IEnumerator ShouldTintFaceAndShowCornerMarkInColoredFaceStyle()
        {
            _board.Settings.FaceStyle = DieFaceStyle.ColoredFace;
            yield return null;

            var dice = Dice;
            for (var i = 0; i < dice.Length; i++)
            {
                var affinity = _board.Session.Faces[i].Affinity;
                Assert.That(dice[i].FaceStyle, Is.EqualTo(DieFaceStyle.ColoredFace));
                Assert.That(dice[i].ClassListContains(DieView.ColoredUssClassName), Is.True);
                Assert.That(dice[i].ClassListContains(DieView.AffinityUssClassName(affinity)), Is.True, $"{i}번 주사위의 바탕색");
                Assert.That(dice[i].ClassListContains(DieView.AffinityUssClassName(affinity == Affinity.Lick ? Affinity.Scratch : Affinity.Lick)), Is.False);
                var mark = dice[i].Q<AffinityMark>("die-mark");
                Assert.That(BoardFixture.IsShown(mark), Is.True, $"{i}번 주사위의 작은 표식");
                Assert.That(mark.Affinity, Is.EqualTo(affinity));
            }

            _board.Settings.FaceStyle = DieFaceStyle.SymbolPips;
            yield return null;
            Assert.That(Dice.Any(die => die.ClassListContains(DieView.ColoredUssClassName)), Is.False);
        }

        /// [2026-12-10 생성] 굴리기 전의 빈 자리는 방식 나에서도 바탕색과 작은 표식이 없다
        [UnityTest]
        public IEnumerator ShouldKeepEmptyDiePlainInColoredFaceStyle()
        {
            _board.Settings.FaceStyle = DieFaceStyle.ColoredFace;
            BoardFixture.Click(_board.Q<Button>("confirm-button"));
            yield return null;

            foreach (var die in Dice)
            {
                Assert.That(die.IsEmpty, Is.True);
                Assert.That(BoardFixture.IsShown(die.Q<AffinityMark>("die-mark")), Is.False);
                foreach (Affinity affinity in System.Enum.GetValues(typeof(Affinity)))
                {
                    Assert.That(die.ClassListContains(DieView.AffinityUssClassName(affinity)), Is.False);
                }
            }
        }
    }
}
