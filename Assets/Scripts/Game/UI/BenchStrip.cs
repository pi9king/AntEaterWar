using System;
using System.Collections.Generic;
using AntEaterWar.Anteaters;
using AntEaterWar.Localization;
using UnityEngine;
using UnityEngine.UIElements;

namespace AntEaterWar.UI
{
    /// [2026-12-10 생성] 화면 아래의 대기석 띠. 칸을 판의 순서대로 놓고, 띠에 다 들어가지 않으면 한 쪽씩 보인다. 한 쪽의 칸 수는 띠의 너비와 USS의 칸 너비(--slot-width)·칸 사이(--slot-gap)로 셈한다. 입력은 판 화면이 받아 여기에 넘긴다 (D-68, D-128, D-143)
    public sealed class BenchStrip
    {
        /// [2026-12-10 생성] 띠를 접었을 때 붙는 USS 클래스
        public const string ClosedUssClassName = "bench--closed";

        private static readonly CustomStyleProperty<float> SlotWidthProperty = new CustomStyleProperty<float>("--slot-width");
        private static readonly CustomStyleProperty<float> SlotGapProperty = new CustomStyleProperty<float>("--slot-gap");

        private readonly VisualElement _bench;
        private readonly Button _prev;
        private readonly Button _next;
        private readonly VisualElement _viewport;
        private readonly VisualElement _slotsRow;
        private readonly List<BenchSlotView> _slots = new List<BenchSlotView>();
        private int _slotCount;
        private float _slotWidth = 176f;
        private float _slotGap = 12f;

        /// [2026-12-10 생성] 띠의 요소를 받는다
        public BenchStrip(VisualElement bench, Button prev, Button next, VisualElement viewport, VisualElement slotsRow)
        {
            _bench = bench ?? throw new ArgumentNullException(nameof(bench));
            _prev = prev ?? throw new ArgumentNullException(nameof(prev));
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _viewport = viewport ?? throw new ArgumentNullException(nameof(viewport));
            _slotsRow = slotsRow ?? throw new ArgumentNullException(nameof(slotsRow));
            _viewport.RegisterCallback<GeometryChangedEvent>(_ => Repage());
            _viewport.RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
        }

        /// [2026-12-10 생성] 띠가 펴져 있는지
        public bool IsOpen => !_bench.ClassListContains(ClosedUssClassName);

        /// [2026-12-10 생성] 지금 쪽(0부터)
        public int Page { get; private set; }

        /// [2026-12-10 생성] 한 쪽에 들어가는 칸 수. 1 이상이다
        public int PerPage { get; private set; } = 1;

        /// [2026-12-10 생성] 쪽 수. 칸이 없어도 1이다
        public int PageCount => Math.Max(1, (_slotCount + PerPage - 1) / PerPage);

        /// [2026-12-10 생성] 띠를 접거나 편다 (D-68)
        public void Toggle()
        {
            _bench.EnableInClassList(ClosedUssClassName, IsOpen);
        }

        /// [2026-12-10 생성] 쪽을 step만큼 넘긴다. 처음과 끝에서 멈춘다 (D-143)
        public void TurnPage(int step)
        {
            Page += step;
            Repage();
        }

        /// [2026-12-10 생성] 판의 대기석 칸을 순서대로 그린다. 쪽은 그대로 두되 끝 쪽을 넘지 않는다
        public void Show(IReadOnlyList<BenchSlot> slots, StringTable table)
        {
            while (_slots.Count < slots.Count)
            {
                var view = new BenchSlotView();
                _slots.Add(view);
                _slotsRow.Add(view);
            }

            _slotCount = slots.Count;
            for (var i = 0; i < _slots.Count; i++)
            {
                if (i < slots.Count)
                {
                    _slots[i].Show(slots[i], table);
                }
            }

            Repage();
        }

        /// [2026-12-10 생성] 띠의 너비에 들어가는 칸 수. 칸 사이는 칸과 칸 사이에만 있다. 너비를 아직 모르거나 한 칸도 안 들어가면 1이다
        public static int SlotsPerPage(float viewportWidth, float slotWidth, float slotGap)
        {
            if (float.IsNaN(viewportWidth) || slotWidth <= 0f)
            {
                return 1;
            }

            return Math.Max(1, Mathf.FloorToInt((viewportWidth + slotGap) / (slotWidth + slotGap)));
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
        {
            if (evt.customStyle.TryGetValue(SlotWidthProperty, out var width))
            {
                _slotWidth = width;
            }

            if (evt.customStyle.TryGetValue(SlotGapProperty, out var gap))
            {
                _slotGap = gap;
            }

            Repage();
        }

        /// [2026-12-10 생성] 지금 쪽의 칸만 보이고 넘김 버튼을 켜고 끈다
        private void Repage()
        {
            PerPage = SlotsPerPage(_viewport.contentRect.width, _slotWidth, _slotGap);
            Page = Mathf.Clamp(Page, 0, PageCount - 1);
            var first = Page * PerPage;
            for (var i = 0; i < _slots.Count; i++)
            {
                var slot = _slots[i];
                var shown = i < _slotCount && i >= first && i < first + PerPage;
                slot.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
                slot.style.width = _slotWidth;
                slot.style.marginRight = i < first + PerPage - 1 ? _slotGap : 0f;
            }

            _prev.SetEnabled(Page > 0);
            _next.SetEnabled(Page < PageCount - 1);
        }
    }
}
