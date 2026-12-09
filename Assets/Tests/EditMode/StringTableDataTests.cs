using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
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

        /// [2026-12-10 생성] Assets/UI의 UXML에 쓴 글자는 비었거나, 번역표에 있는 키(#키)이거나, 글자(문자)가 없는 숫자·기호다. 화면에 보이는 말은 번역표에서만 온다 (D-10, 개발규칙 R-05)
        [Test]
        public void ShouldUseExistingStringKeyForEveryUxmlText()
        {
            var table = Load();
            var paths = Array.ConvertAll(AssetDatabase.FindAssets("t:VisualTreeAsset", new[] { "Assets/UI" }), AssetDatabase.GUIDToAssetPath);
            Assert.That(paths, Is.Not.Empty, "Assets/UI에 UXML이 없다");
            foreach (var path in paths)
            {
                foreach (var element in XDocument.Parse(File.ReadAllText(path)).Descendants())
                {
                    var text = (string)element.Attribute("text");
                    if (string.IsNullOrEmpty(text))
                    {
                        continue;
                    }

                    if (text[0] == '#')
                    {
                        Assert.That(table.Contains(text.Substring(1)), Is.True, $"{path}의 {text}가 번역표에 없다");
                        continue;
                    }

                    Assert.That(text.Any(char.IsLetter), Is.False, $"{path}의 \"{text}\"는 번역표의 키(#키)로 써야 한다");
                }
            }
        }
    }
}
