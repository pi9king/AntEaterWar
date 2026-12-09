using AntEaterWar.Dice;
using UnityEngine.UIElements;

namespace AntEaterWar.UI
{
    /// [2026-12-10 생성] 계열 표식 하나. 문양의 모양과 색으로 그린다. 크기는 USS가 정한다 (D-77, 작업계획 1단계 '모델이 잡은 것'의 '임시 그림')
    [UxmlElement]
    public partial class AffinityMark : VisualElement
    {
        /// [2026-12-10 생성] 계열 표식의 USS 클래스
        public const string UssClassName = "affinity-mark";

        private readonly AffinityLook _look = new AffinityLook();
        private Affinity _affinity;

        /// [2026-12-10 생성] 빈 표식
        public AffinityMark()
        {
            AddToClassList(UssClassName);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
        }

        /// [2026-12-10 생성] 그리는 계열
        public Affinity Affinity
        {
            get => _affinity;
            set
            {
                if (_affinity == value)
                {
                    return;
                }

                _affinity = value;
                MarkDirtyRepaint();
            }
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
        {
            _look.Read(evt.customStyle);
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            var rect = contentRect;
            var radius = UnityEngine.Mathf.Min(rect.width, rect.height) * 0.42f;
            AffinityLook.Draw(context.painter2D, _affinity, rect.center, radius, _look.ColorOf(_affinity), _look.Outline, radius * 0.14f);
        }
    }
}
