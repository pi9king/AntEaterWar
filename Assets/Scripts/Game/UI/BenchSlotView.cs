using AntEaterWar.Anteaters;
using AntEaterWar.Localization;
using UnityEngine.UIElements;

namespace AntEaterWar.UI
{
    /// [2026-12-10 생성] 대기석 칸 하나의 임시 그림. 족보의 색 칸에 족보 이름, 계열 표식, 별, 수량을 붙인다. 5단계에 그림으로 바꾼다 (D-48, 작업계획 1단계 '모델이 잡은 것'의 '임시 그림')
    public sealed class BenchSlotView : VisualElement
    {
        /// [2026-12-10 생성] 대기석 칸의 USS 클래스
        public const string UssClassName = "bench-slot";

        /// [2026-12-10 생성] 족보의 색을 고르는 USS 클래스의 앞부분. 뒤에 족보의 번호가 붙는다
        public const string HandUssClassPrefix = "bench-slot--hand-";

        /// [2026-12-10 생성] 별 수(0~3)마다 보이는 별 기호
        private static readonly string[] StarTexts = { string.Empty, "★", "★★", "★★★" };

        private readonly Label _name;
        private readonly AffinityMark _mark;
        private readonly Label _stars;
        private readonly Label _count;
        private string _handClass;

        /// [2026-12-10 생성] 빈 칸을 만든다
        public BenchSlotView()
        {
            AddToClassList(UssClassName);
            pickingMode = PickingMode.Ignore;
            _name = AddLabel(this, "bench-slot-name", "bench-slot__name");
            var line = new VisualElement { pickingMode = PickingMode.Ignore };
            line.AddToClassList("bench-slot__line");
            Add(line);
            _mark = new AffinityMark { name = "bench-slot-mark" };
            _mark.AddToClassList("bench-slot__mark");
            line.Add(_mark);
            _stars = AddLabel(line, "bench-slot-stars", "bench-slot__stars");
            _count = AddLabel(this, "bench-slot-count", "bench-slot__count");
        }

        /// [2026-12-10 생성] 칸의 내용을 지금 언어로 그린다
        public void Show(BenchSlot slot, StringTable table)
        {
            var hand = BasicAnteaters.HandOf(slot.AnteaterId);
            var handClass = HandUssClassPrefix + (int)hand;
            if (_handClass != handClass)
            {
                if (_handClass != null)
                {
                    RemoveFromClassList(_handClass);
                }

                AddToClassList(handClass);
                _handClass = handClass;
            }

            _name.text = table.Get(TextKeys.HandName(hand));
            _mark.Affinity = slot.Affinity;
            _stars.text = StarTexts[slot.Stars];
            _count.text = string.Format(table.Get("bench.count"), slot.Count);
        }

        private static Label AddLabel(VisualElement parent, string name, string className)
        {
            var label = new Label { name = name, pickingMode = PickingMode.Ignore };
            label.AddToClassList(className);
            parent.Add(label);
            return label;
        }
    }
}
