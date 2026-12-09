using AntEaterWar.Dice;
using UnityEngine;
using UnityEngine.UIElements;

namespace AntEaterWar.UI
{
    /// [2026-12-10 생성] 문양(계열)의 임시 그림. 모양은 방울(핥기), 세모(할퀴기), 네모(박치기)이고 색은 USS의 사용자 속성(--lick-color 등)에서 읽는다. 주사위 면, 미리보기, 대기석 칸이 같은 모양과 색을 쓴다. 5단계에 그림으로 바꾼다 (작업계획 1단계 '모델이 잡은 것'의 '임시 그림')
    public sealed class AffinityLook
    {
        private static readonly CustomStyleProperty<Color> LickColor = new CustomStyleProperty<Color>("--lick-color");
        private static readonly CustomStyleProperty<Color> ScratchColor = new CustomStyleProperty<Color>("--scratch-color");
        private static readonly CustomStyleProperty<Color> HeadbuttColor = new CustomStyleProperty<Color>("--headbutt-color");
        private static readonly CustomStyleProperty<Color> OutlineColor = new CustomStyleProperty<Color>("--mark-outline-color");
        private static readonly CustomStyleProperty<Color> PipColor = new CustomStyleProperty<Color>("--pip-color");

        private readonly Color[] _colors = { Color.magenta, Color.magenta, Color.magenta };

        /// [2026-12-10 생성] 표식의 테두리 색
        public Color Outline { get; private set; } = Color.black;

        /// [2026-12-10 생성] 보통의 둥근 점의 색
        public Color Pip { get; private set; } = Color.black;

        /// [2026-12-10 생성] 문양의 색
        public Color ColorOf(Affinity affinity)
        {
            return _colors[(int)affinity];
        }

        /// [2026-12-10 생성] 요소에 풀린 USS 사용자 속성에서 색을 읽는다. 없는 속성은 그대로 둔다
        public void Read(ICustomStyle style)
        {
            if (style.TryGetValue(LickColor, out var lick))
            {
                _colors[(int)Affinity.Lick] = lick;
            }

            if (style.TryGetValue(ScratchColor, out var scratch))
            {
                _colors[(int)Affinity.Scratch] = scratch;
            }

            if (style.TryGetValue(HeadbuttColor, out var headbutt))
            {
                _colors[(int)Affinity.Headbutt] = headbutt;
            }

            if (style.TryGetValue(OutlineColor, out var outline))
            {
                Outline = outline;
            }

            if (style.TryGetValue(PipColor, out var pip))
            {
                Pip = pip;
            }
        }

        /// [2026-12-10 생성] 가운데 center, 반지름 radius 안에 문양의 모양을 채우고 테두리를 긋는다. 화면 좌표라 y가 아래로 는다
        public static void Draw(Painter2D painter, Affinity affinity, Vector2 center, float radius, Color fill, Color outline, float outlineWidth)
        {
            painter.BeginPath();
            switch (affinity)
            {
                case Affinity.Lick:
                    var bulb = new Vector2(center.x, center.y + radius * 0.28f);
                    var bulbRadius = radius * 0.7f;
                    painter.MoveTo(new Vector2(center.x, center.y - radius));
                    painter.LineTo(bulb + new Vector2(Mathf.Cos(-40f * Mathf.Deg2Rad), Mathf.Sin(-40f * Mathf.Deg2Rad)) * bulbRadius);
                    painter.Arc(bulb, bulbRadius, -40f, 220f);
                    break;
                case Affinity.Scratch:
                    painter.MoveTo(new Vector2(center.x, center.y - radius));
                    painter.LineTo(new Vector2(center.x + radius * 0.95f, center.y + radius * 0.75f));
                    painter.LineTo(new Vector2(center.x - radius * 0.95f, center.y + radius * 0.75f));
                    break;
                default:
                    var half = radius * 0.8f;
                    painter.MoveTo(new Vector2(center.x - half, center.y - half));
                    painter.LineTo(new Vector2(center.x + half, center.y - half));
                    painter.LineTo(new Vector2(center.x + half, center.y + half));
                    painter.LineTo(new Vector2(center.x - half, center.y + half));
                    break;
            }

            painter.ClosePath();
            painter.fillColor = fill;
            painter.Fill();
            if (outlineWidth > 0f)
            {
                painter.lineWidth = outlineWidth;
                painter.strokeColor = outline;
                painter.lineJoin = LineJoin.Round;
                painter.Stroke();
            }
        }
    }
}
