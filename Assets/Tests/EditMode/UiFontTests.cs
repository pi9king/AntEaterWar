using System.Collections.Generic;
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
    }
}
