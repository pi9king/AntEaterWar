using System;

namespace AntEaterWar.Localization
{
    /// [2026-12-09 생성] 번역표 CSV를 거절할 때 낸다. 문제가 있는 줄(1부터 셈)을 담는다
    public sealed class StringTableException : FormatException
    {
        /// [2026-12-09 생성] 줄 번호와 까닭을 받는다
        public StringTableException(int line, string reason)
            : base($"번역표 {line}번째 줄: {reason}")
        {
            Line = line;
        }

        /// [2026-12-09 생성] 문제가 있는 줄. 1부터 센다
        public int Line { get; }
    }
}
