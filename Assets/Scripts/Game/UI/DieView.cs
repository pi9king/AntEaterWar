using AntEaterWar.Dice;
using UnityEngine;
using UnityEngine.UIElements;

namespace AntEaterWar.UI
{
    /// [2026-12-10 생성, 2026-12-10 변경] 주사위 하나. 몸통은 USS가 그리고, 눈과 문양은 코드로 그린다. 눈의 점을 문양 모양과 색으로 찍는다. 면이 없으면(굴리기 전) 빈 자리로 보인다 (기획서 D-149, 작업계획 1단계 '모델이 잡은 것'의 '임시 그림')
    public sealed class DieView : VisualElement
    {
        /// [2026-12-10 생성] 주사위의 USS 클래스
        public const string UssClassName = "die";

        /// [2026-12-10 생성] 면이 없는 주사위의 USS 클래스
        public const string EmptyUssClassName = "die--empty";

        /// [2026-12-10 생성] 남긴 주사위의 USS 클래스
        public const string HeldUssClassName = "die--held";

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

        /// [2026-12-10 생성, 2026-12-10 변경] 빈 주사위
        public DieView()
        {
            AddToClassList(UssClassName);
            AddToClassList(EmptyUssClassName);
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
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

        /// [2026-12-10 생성, 2026-12-10 변경] 면에 맞춰 빈 자리의 클래스를 고치고 다시 그린다
        private void ApplyLook()
        {
            EnableInClassList(EmptyUssClassName, IsEmpty);
            MarkDirtyRepaint();
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
        {
            _look.Read(evt.customStyle);
            MarkDirtyRepaint();
        }

        /// [2026-12-10 생성, 2026-12-10 변경] 눈의 점을 문양의 모양과 색으로 찍는다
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
            foreach (var cell in layout)
            {
                AffinityLook.Draw(painter, Face.Affinity, rect.center + cell * spacing, radius, _look.ColorOf(Face.Affinity), _look.Outline, radius * 0.16f);
            }
        }
    }
}
