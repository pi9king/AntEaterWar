using System.Collections.Generic;
using System.Text;

namespace AntEaterWar.Localization
{
    /// [2026-12-09 생성] CSV를 줄 단위 칸으로 나눈다. 큰따옴표로 감싼 칸(쉼표, 줄바꿈, 겹따옴표 "")을 읽고, 맨 앞의 UTF-8 BOM과 빈 줄은 건너뛴다. 깨진 따옴표는 줄 번호와 함께 거절한다
    internal static class CsvReader
    {
        /// [2026-12-09 생성] CSV 한 줄. 시작한 줄 번호(1부터)와 칸이다
        internal readonly struct Record
        {
            /// [2026-12-09 생성] 줄 번호와 칸을 받는다
            public Record(int line, List<string> cells)
            {
                Line = line;
                Cells = cells;
            }

            /// [2026-12-09 생성] 이 줄이 시작한 줄 번호. 1부터 센다
            public int Line { get; }

            /// [2026-12-09 생성] 칸
            public List<string> Cells { get; }
        }

        /// [2026-12-09 생성] CSV 글을 줄 목록으로 읽는다
        public static List<Record> Read(string text)
        {
            var records = new List<Record>();
            var cells = new List<string>();
            var cell = new StringBuilder();
            var line = 1;
            var recordLine = 1;
            var hasContent = false;
            var inQuotes = false;
            var quoted = false;
            var afterQuote = false;
            var i = text.Length > 0 && text[0] == '﻿' ? 1 : 0;

            void EndCell()
            {
                cells.Add(cell.ToString());
                cell.Clear();
                quoted = false;
                afterQuote = false;
            }

            void EndRecord()
            {
                if (hasContent)
                {
                    EndCell();
                    records.Add(new Record(recordLine, cells));
                    cells = new List<string>();
                }

                hasContent = false;
            }

            while (i < text.Length)
            {
                var c = text[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            cell.Append('"');
                            i += 2;
                            continue;
                        }

                        inQuotes = false;
                        afterQuote = true;
                        i++;
                        continue;
                    }

                    if (c == '\n')
                    {
                        line++;
                    }

                    cell.Append(c);
                    i++;
                    continue;
                }

                if (c == '\r' || c == '\n')
                {
                    EndRecord();
                    i += c == '\r' && i + 1 < text.Length && text[i + 1] == '\n' ? 2 : 1;
                    line++;
                    recordLine = line;
                    continue;
                }

                hasContent = true;
                if (c == ',')
                {
                    EndCell();
                    i++;
                    continue;
                }

                if (afterQuote)
                {
                    throw new StringTableException(line, "닫는 따옴표 뒤에 쉼표나 줄바꿈이 아닌 글자가 있다");
                }

                if (c == '"')
                {
                    if (cell.Length > 0 || quoted)
                    {
                        throw new StringTableException(line, "따옴표가 칸의 가운데에 있다. 칸 전체를 따옴표로 감싸고 안의 따옴표는 두 번 쓴다");
                    }

                    inQuotes = true;
                    quoted = true;
                    i++;
                    continue;
                }

                cell.Append(c);
                i++;
            }

            if (inQuotes)
            {
                throw new StringTableException(recordLine, "따옴표가 닫히지 않았다");
            }

            EndRecord();
            return records;
        }
    }
}
