using System;
using AntEaterWar.Dice;
using UnityEngine;
using UnityEngine.UIElements;

namespace AntEaterWar.UI
{
    /// [2026-12-10 생성] 확정 연출의 임시 그림. 가운데에서 확정한 계열의 표식이 떠오르고 고리가 퍼진다. 귀한 족보는 금색 빛살과 고리가 더해져 더 크고 길다. 누름을 받지 않아 다음 조작을 막지 않는다. 흐른 시간은 부르는 쪽이 넣는다. 5단계에 그림으로 다듬는다 (D-133, D-144, 작업계획 1단계 '모델이 잡은 것'의 '임시 그림')
    [UxmlElement]
    public partial class ConfirmEffectView : VisualElement
    {
        /// [2026-12-10 생성] 확정 연출의 USS 클래스
        public const string UssClassName = "confirm-effect";

        /// [2026-12-10 생성] 연출이 도는 동안 붙는 USS 클래스
        public const string PlayingUssClassName = "confirm-effect--playing";

        private static readonly CustomStyleProperty<Color> RareColorProperty = new CustomStyleProperty<Color>("--rare-color");
        private static readonly CustomStyleProperty<Color> FlashColorProperty = new CustomStyleProperty<Color>("--flash-color");

        /// [2026-12-10 생성] 귀한 족보의 빛살 수
        private const int RayCount = 12;

        private readonly AffinityLook _look = new AffinityLook();
        private Color _rareColor = Color.yellow;
        private Color _flashColor = Color.white;
        private Affinity _affinity;
        private float _duration;
        private float _elapsed;

        /// [2026-12-10 생성] 연출이 없는 상태로 만든다
        public ConfirmEffectView()
        {
            AddToClassList(UssClassName);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
        }

        /// [2026-12-10 생성] 지금 도는 연출
        public ConfirmEffect Effect { get; private set; }

        /// [2026-12-10 생성] 연출을 처음부터 튼다. 시간이 0이거나 없음이면 바로 멈춘다. 음수이거나 수가 아닌 시간은 거절한다
        public void Play(ConfirmEffect effect, Affinity affinity, float duration)
        {
            if (float.IsNaN(duration) || float.IsInfinity(duration) || duration < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(duration), duration, "연출 시간은 0 이상이어야 한다");
            }

            _affinity = affinity;
            _duration = duration;
            _elapsed = 0f;
            SetEffect(duration > 0f ? effect : ConfirmEffect.None);
        }

        /// [2026-12-10 생성] 시간을 흘린다. 시간이 다 되면 멈춘다
        public void Advance(float deltaTime)
        {
            if (Effect == ConfirmEffect.None)
            {
                return;
            }

            _elapsed += deltaTime;
            SetEffect(_elapsed < _duration ? Effect : ConfirmEffect.None);
        }

        private void SetEffect(ConfirmEffect effect)
        {
            Effect = effect;
            EnableInClassList(PlayingUssClassName, effect != ConfirmEffect.None);
            MarkDirtyRepaint();
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
        {
            _look.Read(evt.customStyle);
            if (evt.customStyle.TryGetValue(RareColorProperty, out var rare))
            {
                _rareColor = rare;
            }

            if (evt.customStyle.TryGetValue(FlashColorProperty, out var flash))
            {
                _flashColor = flash;
            }

            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            if (Effect == ConfirmEffect.None)
            {
                return;
            }

            var painter = context.painter2D;
            var rare = Effect == ConfirmEffect.Rare;
            var t = Mathf.Clamp01(_elapsed / _duration);
            var fade = 1f - t;
            var easeOut = 1f - fade * fade;
            var center = contentRect.center;
            var reach = Mathf.Min(contentRect.width, contentRect.height) * (rare ? 0.7f : 0.45f);
            var affinityColor = _look.ColorOf(_affinity);

            if (rare)
            {
                DrawRays(painter, center, reach * (0.4f + 0.8f * easeOut), t * 40f, WithAlpha(_rareColor, 0.55f * fade));
                DrawRing(painter, center, reach * 0.25f + reach * 0.9f * easeOut, 26f * fade + 2f, WithAlpha(_rareColor, fade));
            }

            DrawRing(painter, center, reach * 0.2f + reach * 0.8f * easeOut, 18f * fade + 2f, WithAlpha(affinityColor, fade));
            painter.fillColor = WithAlpha(_flashColor, 0.5f * fade * fade);
            painter.BeginPath();
            painter.Arc(center, reach * (0.2f + 0.3f * t), 0f, 360f);
            painter.Fill();

            var markAlpha = t < 0.7f ? 1f : (1f - t) / 0.3f;
            var markRadius = (rare ? 110f : 80f) * (0.7f + 0.3f * Mathf.Min(1f, t * 4f));
            AffinityLook.Draw(painter, _affinity, center, markRadius, WithAlpha(affinityColor, markAlpha), WithAlpha(_look.Outline, markAlpha), markRadius * 0.12f);
        }

        private static void DrawRing(Painter2D painter, Vector2 center, float radius, float width, Color color)
        {
            painter.strokeColor = color;
            painter.lineWidth = width;
            painter.BeginPath();
            painter.Arc(center, radius, 0f, 360f);
            painter.ClosePath();
            painter.Stroke();
        }

        private static void DrawRays(Painter2D painter, Vector2 center, float length, float turn, Color color)
        {
            painter.fillColor = color;
            for (var i = 0; i < RayCount; i++)
            {
                var angle = (turn + 360f * i / RayCount) * Mathf.Deg2Rad;
                var spread = 6f * Mathf.Deg2Rad;
                painter.BeginPath();
                painter.MoveTo(center);
                painter.LineTo(center + new Vector2(Mathf.Cos(angle - spread), Mathf.Sin(angle - spread)) * length);
                painter.LineTo(center + new Vector2(Mathf.Cos(angle + spread), Mathf.Sin(angle + spread)) * length);
                painter.ClosePath();
                painter.Fill();
            }
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a *= alpha;
            return color;
        }
    }
}
