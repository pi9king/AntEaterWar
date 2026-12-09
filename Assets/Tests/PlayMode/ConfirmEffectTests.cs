using System.Collections;
using AntEaterWar.Dice;
using AntEaterWar.Run;
using AntEaterWar.UI;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 확정 연출과 귀한 족보의 연출(임시). 어느 연출이 났는지를 화면의 상태로 본다 (D-133, D-144). 연출 시간은 테스트가 넣는다
    public sealed class ConfirmEffectTests
    {
        private BoardFixture _board;

        [TearDown]
        public void DestroyBoard()
        {
            _board?.Dispose();
        }

        private IEnumerator ConfirmOn(RunSession session)
        {
            _board = new BoardFixture();
            yield return _board.Create(session);
            _board.Settings.ConfirmDuration = 100f;
            _board.Settings.RareConfirmDuration = 100f;
            BoardFixture.Click(_board.Q<Button>("draw-button"));
            yield return null;
            Assert.That(_board.Screen.CurrentEffect, Is.EqualTo(ConfirmEffect.None));
        }

        /// [2026-12-10 생성] 귀한 족보가 아닌 족보를 확정하면 확정 연출이 난다 (D-133)
        [UnityTest]
        public IEnumerator ShouldPlayConfirmEffectForOrdinaryHand()
        {
            yield return ConfirmOn(BoardFixture.RolledSession("11345", "LLSHL", Affinity.Lick));

            BoardFixture.Click(_board.Q<Button>("confirm-button"));
            yield return null;

            Assert.That(_board.Screen.CurrentEffect, Is.EqualTo(ConfirmEffect.Normal));
            Assert.That(BoardFixture.IsShown(_board.Q<VisualElement>("confirm-effect")), Is.True);
        }

        /// [2026-12-10 생성] 귀한 족보(설정의 기준, 플러시 이상)를 확정하면 귀한 족보의 연출이 난다 (D-133, D-144)
        [UnityTest]
        public IEnumerator ShouldPlayRareEffectForHandFromRareThreshold()
        {
            yield return ConfirmOn(BoardFixture.RolledSession("11235", "LLLLL", Affinity.Lick));
            Assert.That(_board.Session.Preview.Value.Hand, Is.EqualTo(Hand.Flush));

            BoardFixture.Click(_board.Q<Button>("confirm-button"));
            yield return null;

            Assert.That(_board.Screen.CurrentEffect, Is.EqualTo(ConfirmEffect.Rare));
        }

        /// [2026-12-10 생성] 귀한 족보의 기준은 연출 설정을 따른다. 기준을 포 다이스로 올리면 플러시는 보통의 확정 연출이다 (D-144)
        [UnityTest]
        public IEnumerator ShouldFollowRareThresholdFromSettings()
        {
            yield return ConfirmOn(BoardFixture.RolledSession("11235", "LLLLL", Affinity.Lick));
            _board.Settings.RareHandFrom = Hand.FourDice;

            BoardFixture.Click(_board.Q<Button>("confirm-button"));
            yield return null;

            Assert.That(_board.Screen.CurrentEffect, Is.EqualTo(ConfirmEffect.Normal));
        }

        /// [2026-12-10 생성] [기본값] 확정 연출은 다음 조작을 막지 않는다. 연출이 도는 동안에도 다음 뽑기를 굴릴 수 있다 (D-133, 작업계획 1단계 '모델이 잡은 것')
        [UnityTest]
        public IEnumerator ShouldNotBlockNextRollWhileConfirmEffectPlays()
        {
            yield return ConfirmOn(BoardFixture.RolledSession("11235", "LLLLL", Affinity.Lick));
            BoardFixture.Click(_board.Q<Button>("confirm-button"));
            yield return null;
            Assert.That(_board.Screen.CurrentEffect, Is.EqualTo(ConfirmEffect.Rare));

            BoardFixture.Click(_board.Q<Button>("roll-button"));
            yield return null;

            Assert.That(_board.Session.RollCount, Is.EqualTo(1));
        }

        /// [2026-12-10 생성] 확정 연출은 시간이 지나면 스스로 끝나 사라진다. 아주 짧은 시간을 넣고 몇 프레임만 기다린다
        [UnityTest]
        public IEnumerator ShouldEndConfirmEffectWhenDurationPasses()
        {
            yield return ConfirmOn(BoardFixture.RolledSession("11345", "LLSHL", Affinity.Lick));
            _board.Settings.ConfirmDuration = 0.0001f;

            BoardFixture.Click(_board.Q<Button>("confirm-button"));
            for (var frame = 0; frame < 30 && _board.Screen.CurrentEffect != ConfirmEffect.None; frame++)
            {
                yield return null;
            }

            Assert.That(_board.Screen.CurrentEffect, Is.EqualTo(ConfirmEffect.None));
            yield return null;
            Assert.That(BoardFixture.IsShown(_board.Q<VisualElement>("confirm-effect")), Is.False);
        }
    }
}
