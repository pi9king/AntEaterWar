using AntEaterWar.Data;
using AntEaterWar.Dice;
using UnityEngine;
using UnityEngine.UIElements;

namespace AntEaterWar.UI
{
    /// [2026-12-10 생성, 2026-12-10 변경] 주사위 하나. 몸통은 USS가 그리고, 눈과 문양은 코드로 그린다. 면이 없으면(굴리기 전) 빈 자리로 보인다. 면의 방식은 두 가지다. 가는 눈의 점을 문양 모양과 색으로 찍고, 나는 둥근 점에 문양의 바탕색과 작은 표식을 붙인다 (기획서 7절 '미정', 작업계획 1단계 '모델이 잡은 것'의 '임시 그림')
    public sealed class DieView : VisualElement
    {
        /// [2026-12-10 생성] 주사위의 USS 클래스
        public const string UssClassName = "die";

        /// [2026-12-10 생성] 면이 없는 주사위의 USS 클래스
        public const string EmptyUssClassName = "die--empty";

        /// [2026-12-10 생성] 남긴 주사위의 USS 클래스
        public const string HeldUssClassName = "die--held";

        /// [2026-12-10 생성] 방식 나(색 면)의 USS 클래스
        public const string ColoredUssClassName = "die--colored";

        /// [2026-12-10 생성] 방식 나에서 면의 문양마다 바탕색을 고르는 USS 클래스
        private static readonly string[] AffinityUssClassNames = { "die--lick", "die--scratch", "die--headbutt" };

        /// [2026-12-10 생성] 눈 1~6의 점 자리. 가운데에서 잰 칸 단위(-1, 0, 1)이고 y는 아래로 는다
        private static readonly Vector2[][] PipLayouts =
        {
            new[] { Vector2.zero },
            new[] { new Vector2(-1, -1), new Vector2(1, 1) },
            new[] { new Vector2(-1, -1), Vector2.zero, new Vector2(1, 1) },
            new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(-1, 1), new Vector2(1, 1) },
            new[] { new Vector2(-1, -1), new Vector2(1, -1), Vector2.zero, new Vector2(-1, 1), new Vector2(1, 1) },
            new[] { new Vector2(-1, -1), new Vector2(-1, 0), new Vector2(-1, 1), new Vector2(1, -1), new Vector2(1, 0), new Vector2(1, 1) },
        };

        private readonly AffinityLook _look = new AffinityLook();
        private readonly AffinityMark _mark;

        /// [2026-12-10 생성, 2026-12-10 변경] 빈 주사위. 방식 나의 작은 표식을 품는다
        public DieView()
        {
            AddToClassList(UssClassName);
            AddToClassList(EmptyUssClassName);
            _mark = new AffinityMark { name = "die-mark" };
            _mark.AddToClassList("die__mark");
            Add(_mark);
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
            ApplyLook();
        }

        /// [2026-12-10 생성] 면의 방식
        public DieFaceStyle FaceStyle { get; private set; }

        /// [2026-12-10 생성] 방식 나에서 문양의 바탕색을 고르는 USS 클래스
        public static string AffinityUssClassName(Affinity affinity)
        {
            return AffinityUssClassNames[(int)affinity];
        }

        /// [2026-12-10 생성] 면의 방식을 바꾼다
        public void SetFaceStyle(DieFaceStyle style)
        {
            if (style == FaceStyle)
            {
                return;
            }

            FaceStyle = style;
            ApplyLook();
        }

        /// [2026-12-10 생성] 보이는 면. 눈이 0이면 면이 없다
        public DieFace Face { get; private set; }

        /// [2026-12-10 생성] 면이 없는지(굴리기 전)
        public bool IsEmpty => Face.Pips == 0;

        /// [2026-12-10 생성] 면을 바꾼다. 눈이 0인 면은 빈 자리다
        public void Show(DieFace face)
        {
            if (face.Pips == Face.Pips && face.Affinity == Face.Affinity)
            {
                return;
            }

            Face = face;
            ApplyLook();
        }

        /// [2026-12-10 생성] 면과 방식에 맞춰 빈 자리, 바탕색, 작은 표식의 클래스를 고치고 다시 그린다
        private void ApplyLook()
        {
            var colored = FaceStyle == DieFaceStyle.ColoredFace && !IsEmpty;
            EnableInClassList(EmptyUssClassName, IsEmpty);
            EnableInClassList(ColoredUssClassName, FaceStyle == DieFaceStyle.ColoredFace);
            for (var i = 0; i < AffinityUssClassNames.Length; i++)
            {
                EnableInClassList(AffinityUssClassNames[i], colored && (int)Face.Affinity == i);
            }

            _mark.style.display = colored ? DisplayStyle.Flex : DisplayStyle.None;
            _mark.Affinity = Face.Affinity;
            MarkDirtyRepaint();
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
        {
            _look.Read(evt.customStyle);
            MarkDirtyRepaint();
        }

        /// [2026-12-10 생성, 2026-12-10 변경] 눈의 점을 찍는다. 방식 가는 문양의 모양과 색으로, 방식 나는 둥근 점으로 찍는다
        private void Draw(MeshGenerationContext context)
        {
            if (IsEmpty)
            {
                return;
            }

            var rect = contentRect;
            var size = Mathf.Min(rect.width, rect.height);
            var painter = context.painter2D;
            var layout = PipLayouts[Face.Pips - 1];
            var spacing = size * 0.28f;
            var radius = size * (layout.Length == 6 ? 0.1f : 0.115f);
            if (FaceStyle == DieFaceStyle.ColoredFace)
            {
                painter.fillColor = _look.Pip;
                foreach (var cell in layout)
                {
                    painter.BeginPath();
                    painter.Arc(rect.center + cell * spacing, radius * 0.8f, 0f, 360f);
                    painter.Fill();
                }

                return;
            }

            foreach (var cell in layout)
            {
                AffinityLook.Draw(painter, Face.Affinity, rect.center + cell * spacing, radius, _look.ColorOf(Face.Affinity), _look.Outline, radius * 0.16f);
            }
        }
    }
}
