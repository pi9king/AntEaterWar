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

        /// [2026-12-10 생성] 화면이 보이는 판. Init 전에는 null
        public RunSession Session { get; private set; }

        /// [2026-12-10 생성] UIDocument를 캐시한다
        private void Awake()
        {
            _document = GetComponent<UIDocument>();
        }

        /// [2026-12-10 생성] 판, 번역표, 연출 설정을 받아 화면을 잇는다. UIDocument가 요소를 만든 뒤(Start 이후)에 부른다
        public void Init(RunSession session, StringTable table, PresentationSettings settings)
        {
            Session = session ?? throw new ArgumentNullException(nameof(session));
            if (table == null)
            {
                throw new ArgumentNullException(nameof(table));
            }

            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (_document.rootVisualElement.Q("board") == null)
            {
                throw new InvalidOperationException("판 화면의 UXML에 board 요소가 없다");
            }
        }
    }
}
