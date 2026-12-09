using System;
using AntEaterWar.Data;
using AntEaterWar.Localization;
using AntEaterWar.Run;
using UnityEngine;
using UnityEngine.UIElements;

namespace AntEaterWar.UI
{
    /// [2026-12-10 생성] 판 화면 컨트롤러. 화면의 입력을 한 곳에서 받아 판(RunSession)에 넘기고, 판의 상태를 화면에 그린다 (개발규칙 4절 '입력', 기획서 6절 '판 화면의 UI 요소')
    [RequireComponent(typeof(UIDocument))]
    public sealed class BoardScreen : MonoBehaviour
    {
        private UIDocument _document;
        private StringTable _table;
        private PresentationSettings _settings;
        private UxmlTexts _uxmlTexts;
        private Label _snacks;
        private Label _drawCost;
        private Button _drawButton;
        private VisualElement _overlay;
        private Button _closeButton;

        /// [2026-12-10 생성] 화면이 보이는 판. Init 전에는 null
        public RunSession Session { get; private set; }

        /// [2026-12-10 생성] 주사위판이 떠 있는지. 화면의 상태다
        public bool IsTrayOpen { get; private set; }

        /// [2026-12-10 생성] UIDocument를 캐시한다
        private void Awake()
        {
            _document = GetComponent<UIDocument>();
        }

        /// [2026-12-10 생성] 판, 번역표, 연출 설정을 받아 화면을 잇는다. UIDocument가 요소를 만든 뒤(Start 이후)에 부른다. 화면에 필요한 요소가 없으면 거절한다
        public void Init(RunSession session, StringTable table, PresentationSettings settings)
        {
            Session = session ?? throw new ArgumentNullException(nameof(session));
            _table = table ?? throw new ArgumentNullException(nameof(table));
            _settings = settings ? settings : throw new ArgumentNullException(nameof(settings));

            var root = _document.rootVisualElement;
            _snacks = Find<Label>(root, "snacks");
            _drawCost = Find<Label>(root, "draw-cost");
            _drawButton = Find<Button>(root, "draw-button");
            _overlay = Find<VisualElement>(root, "dice-overlay");
            _closeButton = Find<Button>(root, "close-button");
            _uxmlTexts = new UxmlTexts(root);

            _drawButton.clicked += OpenTray;
            _closeButton.clicked += CloseTray;
            Session.Changed += Refresh;

            _uxmlTexts.Apply(_table);
            SetTrayOpen(false);
            Refresh();
        }

        /// [2026-12-10 생성] 판에 건 구독을 푼다
        private void OnDestroy()
        {
            if (Session != null)
            {
                Session.Changed -= Refresh;
            }
        }

        /// [2026-12-10 생성] 뽑기 버튼. 주사위판을 띄운다. 뽑기 값은 처음 굴릴 때 낸다 (뽑기 순서 1)
        private void OpenTray()
        {
            SetTrayOpen(true);
        }

        /// [2026-12-10 생성] 닫기 버튼. 주사위판을 닫는다. 굴린 상태는 판에 남는다 (뽑기 순서 8)
        private void CloseTray()
        {
            SetTrayOpen(false);
        }

        /// [2026-12-10 생성] 주사위판을 띄우거나 닫는다
        private void SetTrayOpen(bool open)
        {
            IsTrayOpen = open;
            _overlay.EnableInClassList("dice-overlay--open", open);
        }

        /// [2026-12-10 생성] 판의 상태(간식, 다음 뽑기 값)를 화면에 그린다
        private void Refresh()
        {
            _snacks.text = string.Format(_table.Get("hud.snacks"), Session.Snacks);
            _drawCost.text = string.Format(_table.Get("hud.draw_cost"), Session.NextDrawCost);
        }

        /// [2026-12-10 생성] 이름으로 요소를 찾는다. 없으면 거절한다
        private static T Find<T>(VisualElement root, string name) where T : VisualElement
        {
            return root.Q<T>(name) ?? throw new InvalidOperationException($"판 화면의 UXML에 {name} 요소가 없다");
        }
    }
}
