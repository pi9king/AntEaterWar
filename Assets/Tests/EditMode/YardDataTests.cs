using System.Collections.Generic;
using System.Linq;
using AntEaterWar.Data;
using AntEaterWar.Yard;
using NUnit.Framework;
using UnityEditor;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 데이터 검증기. 길 시안 에셋이 길과 자리의 영역 안에 있는지, 자리가 길이나 다른 자리와 겹치지 않는지, 자리 16개와 열린 자리 8개인지 본다. 좌표 자체는 못 박지 않는다 (작업계획 2단계 '테스트', 개발규칙 6절 '데이터 검증기')
    public sealed class YardDataTests
    {
        /// [2026-12-10 생성] 길 시안 에셋을 두는 폴더
        public const string Folder = "Assets/Data/Yards";

        /// [2026-12-10 생성] 길과 자리가 놓이는 영역. 왼쪽 위 (198, 116), 크기 1524×778이다 (기획서 6절 '판 화면의 배치')
        private const double AreaLeft = 198;
        private const double AreaTop = 116;
        private const double AreaRight = AreaLeft + 1524;
        private const double AreaBottom = AreaTop + 778;

        /// [2026-12-10 생성] 길을 따라 영역을 보는 간격(판 좌표의 px)
        private const double SampleStep = 1;

        private static List<YardLayout> LoadAll()
        {
            var layouts = AssetDatabase.FindAssets($"t:{nameof(YardLayout)}", new[] { Folder })
                .Select(guid => AssetDatabase.LoadAssetAtPath<YardLayout>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToList();
            Assert.That(layouts, Is.Not.Empty, $"{Folder}에 길 시안 에셋이 없다");
            Assert.That(layouts.All(l => l.Config != null), Is.True, "설정이 빈 길 시안 에셋이 있다");
            return layouts;
        }

        /// [2026-12-10 생성] 길 시안은 S자(yard_s)와 지그재그(yard_zigzag) 둘이고 ID가 겹치지 않는다 (D-150)
        [Test]
        public void ShouldHaveTwoYardDraftsWithDistinctIds()
        {
            var ids = LoadAll().Select(l => l.Config.Id).ToList();

            Assert.That(ids, Is.EquivalentTo(new[] { "yard_s", "yard_zigzag" }));
        }

        /// [2026-12-10 생성] 길 시안마다 설정 검증(바른 길, 길이나 다른 자리와 겹치지 않는 자리)을 통과한다
        [Test]
        public void ShouldPassYardValidation()
        {
            foreach (var layout in LoadAll())
            {
                Assert.DoesNotThrow(() => layout.Config.Validate(), layout.Config.Id);
            }
        }

        /// [2026-12-10 생성] 길(너비 포함)과 자리(지름 포함)가 영역 안에 있다 (기획서 6절 '판 화면의 배치')
        [Test]
        public void ShouldKeepPathAndSpotsInsideYardArea()
        {
            foreach (var layout in LoadAll())
            {
                var config = layout.Config;
                var path = new YardPath(config.Corners, config.CornerRadius);
                for (var walked = 0.0; walked < path.Length + SampleStep; walked += SampleStep)
                {
                    AssertInside(path.Locate(System.Math.Min(walked, path.Length)).Position, config.PathWidth / 2, $"{config.Id}의 길 {walked}");
                }

                for (var i = 0; i < config.Spots.Length; i++)
                {
                    AssertInside(config.Spots[i].Position, config.SpotDiameter / 2, $"{config.Id}의 {i}번 자리");
                }
            }
        }

        /// [2026-12-10 생성] 길가의 자리는 16개이고 판을 시작할 때 8개가 열려 있다 (D-151)
        [Test]
        public void ShouldHaveSixteenSpotsWithEightOpen()
        {
            foreach (var layout in LoadAll())
            {
                Assert.That(layout.Config.Spots.Length, Is.EqualTo(16), layout.Config.Id);
                Assert.That(layout.Config.Spots.Count(s => s.OpenAtStart), Is.EqualTo(8), layout.Config.Id);
            }
        }

        private static void AssertInside(BoardPoint center, double radius, string label)
        {
            Assert.That(center.X - radius, Is.GreaterThanOrEqualTo(AreaLeft), label);
            Assert.That(center.X + radius, Is.LessThanOrEqualTo(AreaRight), label);
            Assert.That(center.Y - radius, Is.GreaterThanOrEqualTo(AreaTop), label);
            Assert.That(center.Y + radius, Is.LessThanOrEqualTo(AreaBottom), label);
        }
    }
}
