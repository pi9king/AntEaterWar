using System.Collections.Generic;
using AntEaterWar.Localization;
using UnityEngine.UIElements;

namespace AntEaterWar.UI
{
    /// [2026-12-10 생성] UXML에 글자 대신 쓴 번역표 키(#키)를 모아 두고, 지금 언어의 글자로 바꿔 넣는다. 언어가 바뀌면 다시 넣는다 (작업계획 1단계 '번역표의 키 규칙', D-108)
    public sealed class UxmlTexts
    {
        /// [2026-12-10 생성] UXML의 글자가 번역표 키임을 나타내는 머리 글자
        public const char KeyPrefix = '#';

        private readonly List<TextElement> _elements = new List<TextElement>();
        private readonly List<string> _keys = new List<string>();

        /// [2026-12-10 생성] root 아래에서 글자가 #으로 시작하는 요소와 그 키를 모은다
        public UxmlTexts(VisualElement root)
        {
            root.Query<TextElement>().ForEach(element =>
            {
                var text = element.text;
                if (!string.IsNullOrEmpty(text) && text[0] == KeyPrefix)
                {
                    _elements.Add(element);
                    _keys.Add(text.Substring(1));
                }
            });
        }

        /// [2026-12-10 생성] 모은 요소에 지금 언어의 글자를 넣는다. 표에 없는 키는 번역표가 거절한다
        public void Apply(StringTable table)
        {
            for (var i = 0; i < _elements.Count; i++)
            {
                _elements[i].text = table.Get(_keys[i]);
            }
        }
    }
}
