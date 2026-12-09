using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AntEaterWar.Localization
{
    /// [2026-12-09 생성] 번역표. key,ko,en 세 열의 CSV를 읽고 지금 언어의 글자를 찾아 준다. 없는 키는 대체 글자 없이 거절한다 (개발규칙 R-05, 기획서 D-10, D-108)
    public sealed class StringTable
    {
        private static readonly string[] Header = { "key", "ko", "en" };

        /// [2026-12-09 생성] 키 규칙. 영어 소문자·숫자·밑줄로 쓴 마디를 점으로 나누고 마디는 둘 이상이다 (작업계획 1단계 '번역표의 키 규칙')
        private static readonly Regex KeyRule = new Regex(@"^[a-z0-9_]+(\.[a-z0-9_]+)+$", RegexOptions.CultureInvariant);

        /// [2026-12-09 생성] 끼워 넣는 자리 {0}, {1:N0} 등의 번호
        private static readonly Regex Placeholder = new Regex(@"\{(\d+)[^{}]*\}", RegexOptions.CultureInvariant);

        private readonly Dictionary<string, string[]> _texts;

        private StringTable(Dictionary<string, string[]> texts, Language language)
        {
            _texts = texts;
            Language = language;
        }

        /// [2026-12-09 생성] 언어가 바뀌었을 때. 인자는 새 언어다
        public event Action<Language> LanguageChanged;

        /// [2026-12-09 생성] 지금 언어
        public Language Language { get; private set; }

        /// [2026-12-09 생성] 표에 있는 키
        public IReadOnlyCollection<string> Keys => _texts.Keys;

        /// [2026-12-09 생성] CSV를 읽어 번역표를 만든다. 머리줄이 다름, 칸 수가 다름, 빈 키, 키 규칙 위반, 겹친 키, 빈 글자, 두 언어의 끼워 넣는 자리가 다름을 줄 번호와 함께 거절한다
        public static StringTable Parse(string csv, Language language)
        {
            if (csv == null)
            {
                throw new ArgumentNullException(nameof(csv));
            }

            RequireDefined(language);
            var records = CsvReader.Read(csv);
            if (records.Count == 0 || !IsHeader(records[0].Cells))
            {
                throw new StringTableException(records.Count == 0 ? 1 : records[0].Line, "머리줄은 key,ko,en이어야 한다");
            }

            var texts = new Dictionary<string, string[]>(StringComparer.Ordinal);
            for (var r = 1; r < records.Count; r++)
            {
                var line = records[r].Line;
                var cells = records[r].Cells;
                if (cells.Count != Header.Length)
                {
                    throw new StringTableException(line, $"칸이 {Header.Length}개여야 한다 (값 {cells.Count})");
                }

                var key = cells[0];
                if (key.Length == 0)
                {
                    throw new StringTableException(line, "키가 비었다");
                }

                if (!KeyRule.IsMatch(key))
                {
                    throw new StringTableException(line, $"키 '{key}'가 키 규칙(영어 소문자·숫자·밑줄을 점으로 나눈 두 마디 이상)에 맞지 않는다");
                }

                if (texts.ContainsKey(key))
                {
                    throw new StringTableException(line, $"키 '{key}'가 겹쳤다");
                }

                var korean = cells[1];
                var english = cells[2];
                if (korean.Length == 0 || english.Length == 0)
                {
                    throw new StringTableException(line, $"키 '{key}'의 {(korean.Length == 0 ? "ko" : "en")} 칸이 비었다");
                }

                if (!PlaceholdersOf(korean).SetEquals(PlaceholdersOf(english)))
                {
                    throw new StringTableException(line, $"키 '{key}'의 두 언어에서 끼워 넣는 자리가 다르다");
                }

                texts.Add(key, new[] { korean, english });
            }

            return new StringTable(texts, language);
        }

        /// [2026-12-09 생성] 키가 표에 있는지
        public bool Contains(string key)
        {
            return key != null && _texts.ContainsKey(key);
        }

        /// [2026-12-09 생성] 지금 언어의 글자. 없는 키는 KeyNotFoundException으로 거절한다
        public string Get(string key)
        {
            if (key == null || !_texts.TryGetValue(key, out var texts))
            {
                throw new KeyNotFoundException($"번역표에 없는 키다: {key ?? "(없음)"}");
            }

            return texts[(int)Language];
        }

        /// [2026-12-09 생성] 지금 언어를 바꾼다. 바뀌면 이벤트를 내고, 같은 언어면 아무 일도 없다
        public void SetLanguage(Language language)
        {
            RequireDefined(language);
            if (language == Language)
            {
                return;
            }

            Language = language;
            LanguageChanged?.Invoke(language);
        }

        /// [2026-12-09 생성] 정의되지 않은 언어를 거절한다
        private static void RequireDefined(Language language)
        {
            if (!Enum.IsDefined(typeof(Language), language))
            {
                throw new ArgumentOutOfRangeException(nameof(language), language, "정의되지 않은 언어다");
            }
        }

        /// [2026-12-09 생성] 머리줄이 key,ko,en인지 본다
        private static bool IsHeader(List<string> cells)
        {
            if (cells.Count != Header.Length)
            {
                return false;
            }

            for (var i = 0; i < Header.Length; i++)
            {
                if (cells[i] != Header[i])
                {
                    return false;
                }
            }

            return true;
        }

        /// [2026-12-09 생성] 글자에 든 끼워 넣는 자리의 번호. 겹괄호({{, }})는 글자라서 세지 않는다
        private static HashSet<int> PlaceholdersOf(string text)
        {
            var numbers = new HashSet<int>();
            foreach (Match match in Placeholder.Matches(text.Replace("{{", string.Empty).Replace("}}", string.Empty)))
            {
                numbers.Add(int.Parse(match.Groups[1].Value));
            }

            return numbers;
        }
    }
}
