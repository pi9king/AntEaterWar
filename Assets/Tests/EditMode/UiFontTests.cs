using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.TextCore.Text;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] UI 글꼴(개발규칙 7절 Pretendard)의 FontAsset 에셋이 ttf에서 글자를 그때그때 채우고, 빌드에는 빈 채로 들어가는지 본다
    public sealed class UiFontTests
    {
        /// [2026-12-09 생성] FontAsset은 Pretendard ttf에서 글자를 그때그때 채우고(여러 장의 아틀라스), 커닝 같은 글꼴 기능을 읽지 않으며, 빌드에는 빈 채로 들어간다
        [Test]
        public void ShouldBuildPretendardFontAssetsFromTtfWithDynamicGlyphs()
        {
            var sources = new Dictionary<string, string>
            {
                { UiFontAssetSaveGuard.RegularFontAsset, "Assets/UI/Fonts/Pretendard-Regular.ttf" },
                { UiFontAssetSaveGuard.BoldFontAsset, "Assets/UI/Fonts/Pretendard-Bold.ttf" },
            };
            foreach (var pair in sources)
            {
                var fontAsset = AssetDatabase.LoadAssetAtPath<FontAsset>(pair.Key);
                Assert.That(fontAsset, Is.Not.Null, pair.Key + "에 FontAsset이 있어야 한다");
                Assert.That(AssetDatabase.GetAssetPath(fontAsset.sourceFontFile), Is.EqualTo(pair.Value), pair.Key);
                Assert.That(fontAsset.getFontFeatures, Is.False, pair.Key + "는 글꼴 기능을 읽지 않는다");
                Assert.That(fontAsset.atlasPopulationMode, Is.EqualTo(AtlasPopulationMode.Dynamic), pair.Key);
                Assert.That(fontAsset.isMultiAtlasTexturesEnabled, Is.True, pair.Key);
                Assert.That(new SerializedObject(fontAsset).FindProperty("m_ClearDynamicDataOnBuild").boolValue, Is.True, pair.Key + "는 빌드에 빈 채로 들어간다");
            }
        }

        /// [2026-12-10 생성] USS·TSS·UXML에서 글꼴을 지정하는 곳(-unity-font-definition, -unity-font)은 모두 Pretendard의 FontAsset 에셋을 가리킨다. ttf를 가리키면 플레이할 때마다 새 FontAsset이 만들어진다(anteater에서 겪은 Unity 이슈 UUM-139918)
        [Test]
        public void ShouldPointEveryUiFontAtPretendardFontAsset()
        {
            var pretendard = new[] { UiFontAssetSaveGuard.RegularFontAsset, UiFontAssetSaveGuard.BoldFontAsset };
            var found = 0;
            foreach (var pattern in new[] { "*.uss", "*.tss", "*.uxml" })
            {
                foreach (var file in Directory.GetFiles("Assets", pattern, SearchOption.AllDirectories))
                {
                    var stylePath = file.Replace('\\', '/');
                    foreach (Match match in FontUrl.Matches(File.ReadAllText(stylePath)))
                    {
                        var target = ResolveUrl(stylePath, match.Groups[1].Value);
                        Assert.That(pretendard, Does.Contain(target), stylePath + "의 " + match.Value + "는 Pretendard의 FontAsset 에셋을 가리켜야 한다");
                        found++;
                    }
                }
            }

            Assert.That(found, Is.GreaterThan(0), "화면의 글꼴을 지정한 곳이 없다");
        }

        /// [2026-12-10 생성] USS·TSS·UXML의 글꼴 지정(-unity-font-definition, -unity-font)과 그 url
        private static readonly Regex FontUrl = new Regex(@"-unity-font(?:-definition)?\s*:\s*url\(\s*[""']?([^""')]+?)[""']?\s*\)");

        /// [2026-12-10 생성] 스타일 파일 안의 url을 프로젝트 경로로 바꾼다. 상대 경로는 그 파일의 폴더에서 찾는다
        private static string ResolveUrl(string stylePath, string url)
        {
            const string projectScheme = "project://database/";
            var query = url.IndexOfAny(new[] { '?', '#' });
            if (query >= 0)
            {
                url = url.Substring(0, query);
            }

            url = System.Uri.UnescapeDataString(url);
            if (url.StartsWith(projectScheme))
            {
                url = url.Substring(projectScheme.Length);
            }

            if (url.StartsWith("/"))
            {
                url = url.Substring(1);
            }

            if (url.StartsWith("Assets/"))
            {
                return url;
            }

            var projectRoot = Path.GetFullPath(".").Replace('\\', '/');
            return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(stylePath), url)).Replace('\\', '/').Substring(projectRoot.Length + 1);
        }
    }
}
