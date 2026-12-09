using System;
using System.Collections.Generic;
using AntEaterWar.Dice;
using UnityEngine;

namespace AntEaterWar.UI
{
    /// [2026-12-10 생성] 굴림 연출의 시간 흐름과 주사위마다의 자세. 굴린 주사위가 판 아래 왼쪽에서 던져져 튀고 구르다 제자리에 멈춘다. 결과는 판이 먼저 정했고 연출은 그 면에서 멈춘다. 남긴 주사위는 움직이지 않는다. 흐른 시간은 부르는 쪽이 넣는다. 모습은 임시이고 5단계에 그림으로 다듬는다 (D-64, 개발규칙 6절 '저장 시점', 작업계획 1단계 '모델이 잡은 것'의 '임시 그림')
    public sealed class RollAnimation
    {
        /// [2026-12-10 생성] 굴린 주사위들이 차례로 출발하는 데 쓰는 몫. 연출 시간의 이 몫 안에서 출발 시각이 고르게 벌어진다
        private const float StaggerShare = 0.25f;

        /// [2026-12-10 생성] 자기 이동의 이 몫이 지나면 정해진 면에 닿는다
        private const float LandShare = 0.85f;

        /// [2026-12-10 생성] 자기 이동 동안 면이 바뀌는 횟수
        private const int TumbleSteps = 14;

        /// [2026-12-10 생성] 던지기 시작하는 자리. 제자리에서 잰 픽셀이다(왼쪽 아래)
        private static readonly Vector2 ThrowFrom = new Vector2(-760f, 280f);

        /// [2026-12-10 생성] 튀는 높이(픽셀), 튀는 횟수, 구르는 각도(도), 공중에서 커지는 몫
        private const float BounceHeight = 150f;
        private const float Bounces = 3f;
        private const float SpinDegrees = 720f;
        private const float AirScale = 0.3f;

        private readonly bool[] _rolled = new bool[HandRules.DiceCount];
        private readonly int[] _rank = new int[HandRules.DiceCount];
        private int _rolledCount;

        /// [2026-12-10 생성] 연출이 도는 중인지
        public bool IsPlaying { get; private set; }

        /// [2026-12-10 생성] 지금(또는 마지막) 연출의 시간(초)
        public float Duration { get; private set; }

        /// [2026-12-10 생성] 흐른 시간(초)
        public float Elapsed { get; private set; }

        /// [2026-12-10 생성] 주사위 하나의 자세. 제자리에서 잰 자리(픽셀, y는 아래로), 회전(도), 크기, 불투명도, 정해진 면에 닿았는지, 구르는 동안의 면 단계다
        public readonly struct DiePose
        {
            /// [2026-12-10 생성] 값을 모두 받는다
            public DiePose(Vector2 offset, float angle, float scale, float opacity, bool landed, int tumbleStep)
            {
                Offset = offset;
                Angle = angle;
                Scale = scale;
                Opacity = opacity;
                Landed = landed;
                TumbleStep = tumbleStep;
            }

            /// [2026-12-10 생성] 제자리의 자세
            public static DiePose Rest => new DiePose(Vector2.zero, 0f, 1f, 1f, true, 0);

            /// [2026-12-10 생성] 제자리에서 잰 자리(픽셀)
            public Vector2 Offset { get; }

            /// [2026-12-10 생성] 회전(도)
            public float Angle { get; }

            /// [2026-12-10 생성] 크기 배율
            public float Scale { get; }

            /// [2026-12-10 생성] 불투명도
            public float Opacity { get; }

            /// [2026-12-10 생성] 정해진 면을 보이는지
            public bool Landed { get; }

            /// [2026-12-10 생성] 구르는 동안 보이는 면의 단계
            public int TumbleStep { get; }
        }

        /// [2026-12-10 생성] 연출을 시작한다. rolled는 이번에 굴린 주사위의 표시다. 시간이 0이면 바로 끝나 있다. 음수이거나 수가 아닌 시간은 거절한다
        public void Start(IReadOnlyList<bool> rolled, float duration)
        {
            if (rolled == null || rolled.Count != HandRules.DiceCount)
            {
                throw new ArgumentException($"굴린 표시는 {HandRules.DiceCount}개여야 한다", nameof(rolled));
            }

            if (float.IsNaN(duration) || float.IsInfinity(duration) || duration < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(duration), duration, "연출 시간은 0 이상이어야 한다");
            }

            _rolledCount = 0;
            for (var i = 0; i < _rolled.Length; i++)
            {
                _rolled[i] = rolled[i];
                _rank[i] = rolled[i] ? _rolledCount++ : 0;
            }

            Duration = duration;
            Elapsed = 0f;
            IsPlaying = duration > 0f;
        }

        /// [2026-12-10 생성] 시간을 흘린다. 이번에 끝났으면 참이다
        public bool Advance(float deltaTime)
        {
            if (!IsPlaying)
            {
                return false;
            }

            Elapsed += deltaTime;
            if (Elapsed < Duration)
            {
                return false;
            }

            IsPlaying = false;
            return true;
        }

        /// [2026-12-10 생성] 연출을 건너뛰어 바로 끝낸다 (D-65, D-147)
        public void Skip()
        {
            Elapsed = Duration;
            IsPlaying = false;
        }

        /// [2026-12-10 생성] 이번에 굴린 주사위인지
        public bool IsRolled(int index)
        {
            return _rolled[index];
        }

        /// [2026-12-10 생성] 주사위 하나의 지금 자세. 남긴 주사위와 끝난 연출은 제자리다
        public DiePose PoseOf(int index)
        {
            if (!IsPlaying || !_rolled[index])
            {
                return DiePose.Rest;
            }

            var rank = _rank[index];
            var delay = Duration * StaggerShare * (_rolledCount > 1 ? (float)rank / (_rolledCount - 1) : 0f);
            if (Elapsed < delay)
            {
                return new DiePose(ThrowFrom, 0f, 1f + AirScale, 0f, false, rank);
            }

            var progress = Mathf.Clamp01((Elapsed - delay) / (Duration - delay));
            var remaining = 1f - progress;
            var travel = 1f - remaining * remaining * remaining;
            var bounce = Mathf.Abs(Mathf.Sin(progress * Mathf.PI * Bounces)) * BounceHeight * remaining * remaining;
            var offset = new Vector2(ThrowFrom.x * (1f - travel), ThrowFrom.y * (1f - travel) - bounce);
            var spin = SpinDegrees * remaining * remaining * (rank % 2 == 0 ? 1f : -1f);
            return new DiePose(offset, spin, 1f + AirScale * remaining * remaining, 1f, progress >= LandShare, (int)(progress * TumbleSteps) + rank);
        }

        /// [2026-12-10 생성] 구르는 동안 보이는 면. 정해진 면에서 단계만큼 눈과 문양을 돌린다. 단계가 6의 배수가 아니면 정해진 면과 다르다
        public static DieFace TumbleFace(DieFace final, int step)
        {
            var pips = (final.Pips - DieFace.MinPips + step) % DieFace.MaxPips + DieFace.MinPips;
            var affinity = (Affinity)(((int)final.Affinity + step) % AffinityRules.AffinityCount);
            return new DieFace(pips, affinity);
        }
    }
}
