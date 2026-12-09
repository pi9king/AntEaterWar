using NUnit.Framework;
using UnityEditor;
using UnityEngine.UIElements;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 판 화면의 패널 설정. 화면 크기에 맞추고, 기준보다 넓거나 좁은 쪽이 더 보이게(Expand) 한다(D-121). 기준 해상도의 값은 [기본값]이라 못 박지 않는다 (개발규칙 6절 '수치')
    public sealed class BoardPanelSettingsTests
    {
        /// [2026-12-10 생성] 판 화면의 패널 설정 경로
        public const string AssetPath = "Assets/UI/BoardPanelSettings.asset";

        /// [2026-12-10 생성] 패널 설정이 있고, 화면 크기에 맞추며 맞춤 방식이 Expand이고, 테마가 있다
        [Test]
        public void ShouldScaleWithScreenSizeAndExpandToShowMoreOnWiderOrTallerScreens()
        {
            var settings = AssetDatabase.LoadAssetAtPath<PanelSettings>(AssetPath);

            Assert.That(settings, Is.Not.Null, $"{AssetPath}에 패널 설정이 없다");
            Assert.That(settings.scaleMode, Is.EqualTo(PanelScaleMode.ScaleWithScreenSize));
            Assert.That(settings.screenMatchMode, Is.EqualTo(PanelScreenMatchMode.Expand));
            Assert.That(settings.referenceResolution.x, Is.GreaterThan(settings.referenceResolution.y), "가로 화면이 기준이다 (D-04)");
            Assert.That(settings.themeStyleSheet, Is.Not.Null, "테마가 없다");
        }
    }
}
