using AntEaterWar.Dice;
using AntEaterWar.UI;
using NUnit.Framework;
using UnityEngine;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 굴림 연출의 시간 흐름. 흐른 시간은 테스트가 넣는다(실제 시간에 기대지 않는다). 연출의 모습(던져져 튀고 구르다 멈춤)은 임시다 (D-64, D-147, 작업계획 1단계 '모델이 잡은 것')
    public sealed class RollAnimationTests
    {
        private static readonly bool[] AllRolled = { true, true, true, true, true };
        private static readonly bool[] TwoRolled = { false, true, false, true, false };

        /// [2026-12-10 생성] 연출은 넣은 시간이 지나면 끝난다. 끝나는 순간의 Advance만 참을 돌려준다
        [Test]
        public void ShouldEndWhenDurationHasPassed()
        {
            var animation = new RollAnimation();
            animation.Start(AllRolled, 1f);

            Assert.That(animation.IsPlaying, Is.True);
            Assert.That(animation.Duration, Is.EqualTo(1f));
            Assert.That(animation.Advance(0.6f), Is.False);
            Assert.That(animation.IsPlaying, Is.True);
            Assert.That(animation.Advance(0.4f), Is.True);
            Assert.That(animation.IsPlaying, Is.False);
            Assert.That(animation.Advance(0.1f), Is.False);
        }

        /// [2026-12-10 생성] 시간이 0이면 시작하자마자 끝나 있다
        [Test]
        public void ShouldNotPlayWhenDurationIsZero()
        {
            var animation = new RollAnimation();
            animation.Start(AllRolled, 0f);

            Assert.That(animation.IsPlaying, Is.False);
            AssertAllAtRest(animation);
        }

        /// [2026-12-10 생성] 건너뛰면 바로 끝나고 모든 주사위가 제자리에서 정해진 면을 보인다 (D-65, D-147)
        [Test]
        public void ShouldRestEveryDieWhenSkipped()
        {
            var animation = new RollAnimation();
            animation.Start(AllRolled, 10f);
            animation.Advance(1f);

            animation.Skip();

            Assert.That(animation.IsPlaying, Is.False);
            AssertAllAtRest(animation);
        }

        /// [2026-12-10 생성] 끝나면 모든 주사위가 제자리(움직임·회전 없음, 크기 1, 보임)에서 정해진 면을 보인다
        [Test]
        public void ShouldRestEveryDieAfterDuration()
        {
            var animation = new RollAnimation();
            animation.Start(AllRolled, 1f);

            animation.Advance(1f);

            AssertAllAtRest(animation);
        }

        /// [2026-12-10 생성] 굴리는 주사위는 도중에 제자리가 아니고 아직 정해진 면에 닿지 않았다. 남긴 주사위는 처음부터 끝까지 제자리다
        [Test]
        public void ShouldMoveOnlyRolledDiceWhilePlaying()
        {
            var animation = new RollAnimation();
            animation.Start(TwoRolled, 1f);
            Assert.That(animation.IsRolled(0), Is.False);
            Assert.That(animation.IsRolled(1), Is.True);

            for (var step = 0; step < 9; step++)
            {
                animation.Advance(0.1f);
                for (var i = 0; i < HandRules.DiceCount; i++)
                {
                    var pose = animation.PoseOf(i);
                    if (!TwoRolled[i])
                    {
                        Assert.That(IsAtRest(pose), Is.True, $"{step}번째 걸음의 남긴 주사위 {i}");
                    }
                }
            }

            animation.Start(TwoRolled, 1f);
            animation.Advance(0.3f);
            var rolled = animation.PoseOf(1);
            Assert.That(IsAtRest(rolled), Is.False);
            Assert.That(rolled.Landed, Is.False);
        }

        /// [2026-12-10 생성] 구르는 동안 보이는 면은 정해진 면과 다른 면으로 바뀌고, 단계가 바뀌면 면도 바뀐다
        [Test]
        public void ShouldTumbleThroughOtherFaces()
        {
            var final = new DieFace(3, Affinity.Scratch);

            var first = RollAnimation.TumbleFace(final, 1);
            var second = RollAnimation.TumbleFace(final, 2);

            Assert.That(first.Pips != final.Pips || first.Affinity != final.Affinity, Is.True);
            Assert.That(first.Pips != second.Pips || first.Affinity != second.Affinity, Is.True);
        }

        private static void AssertAllAtRest(RollAnimation animation)
        {
            for (var i = 0; i < HandRules.DiceCount; i++)
            {
                Assert.That(IsAtRest(animation.PoseOf(i)), Is.True, $"{i}번 주사위");
            }
        }

        private static bool IsAtRest(RollAnimation.DiePose pose)
        {
            return pose.Offset == Vector2.zero && Mathf.Approximately(pose.Angle, 0f) && Mathf.Approximately(pose.Scale, 1f) &&
                   Mathf.Approximately(pose.Opacity, 1f) && pose.Landed;
        }
    }
}
