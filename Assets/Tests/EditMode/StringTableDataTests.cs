using System;
using AntEaterWar.Anteaters;
using AntEaterWar.Dice;
using AntEaterWar.Localization;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 데이터 검증기. 번역표 CSV가 읽히고(두 언어가 다 있고 끼워 넣는 자리가 같음), 데이터의 모든 족보·계열·개미핥기 ID에 글자가 있는지 본다 (개발규칙 R-05, 6절 '데이터 검증기')
    public sealed class StringTableDataTests
    {
        /// [2026-12-09 생성] 번역표 CSV의 경로
        public const string CsvPath = "Assets/Data/Localization/strings.csv";

        private static StringTable Load()
        {
            var csv = AssetDatabase.LoadAssetAtPath<TextAsset>(CsvPath);
            Assert.That(csv, Is.Not.Null, $"{CsvPath}에 번역표가 없다");
            return StringTable.Parse(csv.text, Language.Korean);
        }

        /// [2026-12-09 생성] 번역표 CSV가 검증(머리줄, 키 규칙, 겹친 키, 빈 칸, 끼워 넣는 자리)을 통과한다
        [Test]
        public void ShouldParseStringTableCsv()
        {
            Assert.DoesNotThrow(() => Load());
        }

        /// [2026-12-09 생성] 족보 11종의 이름과 조건, 계열 3종의 이름, 개미핥기 11종의 이름이 번역표에 있다
        [Test]
        public void ShouldHaveTextForEveryHandAffinityAndAnteater()
        {
            var table = Load();
            foreach (Hand hand in Enum.GetValues(typeof(Hand)))
            {
                Assert.That(table.Contains(TextKeys.HandName(hand)), Is.True, TextKeys.HandName(hand));
                Assert.That(table.Contains(TextKeys.HandRule(hand)), Is.True, TextKeys.HandRule(hand));
            }

            foreach (Affinity affinity in Enum.GetValues(typeof(Affinity)))
            {
                Assert.That(table.Contains(TextKeys.AffinityName(affinity)), Is.True, TextKeys.AffinityName(affinity));
            }

            foreach (var id in BasicAnteaters.Ids)
            {
                Assert.That(table.Contains(TextKeys.AnteaterName(id)), Is.True, TextKeys.AnteaterName(id));
            }
        }
    }
}
