using System;
using AntEaterWar.Data;
using AntEaterWar.Dice;
using AntEaterWar.Localization;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 연출 설정 에셋. 값의 검증, 빠른 굴림의 연출 시간(D-65), 귀한 족보의 기준(D-144), 값을 바꾸면 알림이 남(플레이 중 인스펙터 반영)을 본다. 수치는 테스트가 주입한 값이다 (개발규칙 6절 '수치')
    public sealed class PresentationSettingsTests
    {
        /// [2026-12-10 생성] 연출 설정 에셋의 경로
        public const string AssetPath = "Assets/Data/PresentationSettings.asset";

        private PresentationSettings _settings;

        [SetUp]
        public void CreateSettings()
        {
            _settings = ScriptableObject.CreateInstance<PresentationSettings>();
            _settings.RollDuration = 1.5f;
            _settings.QuickRollDuration = 0.25f;
            _settings.ConfirmDuration = 0.5f;
            _settings.RareConfirmDuration = 1.25f;
            _settings.RareHandFrom = Hand.Flush;
        }

        [TearDown]
        public void DestroySettings()
        {
            UnityEngine.Object.DestroyImmediate(_settings);
        }

        /// [2026-12-10 생성] 데이터 검증기. 연출 설정 에셋이 있고 검증(시간이 0 이상, 정의된 언어·면의 방식·족보)을 통과한다
        [Test]
        public void ShouldPassValidationForPresentationAsset()
        {
            var asset = AssetDatabase.LoadAssetAtPath<PresentationSettings>(AssetPath);
            Assert.That(asset, Is.Not.Null, $"{AssetPath}에 연출 설정 에셋이 없다");
            Assert.DoesNotThrow(() => asset.Validate());
        }

        /// [2026-12-10 생성] 음수이거나 수가 아닌 시간, 정의되지 않은 언어·면의 방식·족보를 ArgumentException으로 거절한다
        [Test]
        public void ShouldRejectNegativeDurationsAndUndefinedValues()
        {
            Assert.DoesNotThrow(() => _settings.Validate());
            AssertRejected(s => s.RollDuration = -0.1f);
            AssertRejected(s => s.QuickRollDuration = float.NaN);
            AssertRejected(s => s.ConfirmDuration = -1f);
            AssertRejected(s => s.RareConfirmDuration = float.PositiveInfinity);
            AssertRejected(s => s.Language = (Language)7);
            AssertRejected(s => s.FaceStyle = (DieFaceStyle)7);
            AssertRejected(s => s.RareHandFrom = (Hand)11);
        }

        /// [2026-12-10 생성] 빠른 굴림이 켜져 있으면 굴림 연출은 늘 빠른 굴림의 시간이다. 꺼져 있으면 보통 시간이다 (D-65)
        [Test]
        public void ShouldUseQuickRollDurationOnlyWhenQuickRollIsOn()
        {
            Assert.That(_settings.RollAnimationDuration, Is.EqualTo(1.5f));

            _settings.QuickRoll = true;

            Assert.That(_settings.RollAnimationDuration, Is.EqualTo(0.25f));
        }

        /// [2026-12-10 생성] 귀한 족보는 기준 족보와 그보다 높은 족보다. 기준은 설정이 정한다 (D-144)
        [Test]
        public void ShouldTreatHandsFromRareThresholdAsRare()
        {
            Assert.That(_settings.IsRare(Hand.FullHouse), Is.False);
            Assert.That(_settings.IsRare(Hand.LargeStraight), Is.False);
            Assert.That(_settings.IsRare(Hand.Flush), Is.True);
            Assert.That(_settings.IsRare(Hand.StraightFlush), Is.True);

            _settings.RareHandFrom = Hand.FourDice;

            Assert.That(_settings.IsRare(Hand.Flush), Is.False);
            Assert.That(_settings.IsRare(Hand.FourDice), Is.True);
        }

        /// [2026-12-10 생성] 코드에서 값을 바꾸거나 인스펙터에서 값을 고치면(직렬화된 값을 적용) 바뀌었다는 알림이 난다. 플레이 중에 고친 언어·면의 방식·빠른 굴림을 화면이 바로 받는다 (작업계획 1단계 '모델이 잡은 것'의 '설정값으로 바꾸는 것')
        [Test]
        public void ShouldRaiseChangedWhenValueIsSetInCodeOrInspector()
        {
            var changes = 0;
            _settings.Changed += () => changes++;

            _settings.Language = Language.English;
            _settings.FaceStyle = DieFaceStyle.ColoredFace;
            _settings.QuickRoll = true;
            Assert.That(changes, Is.EqualTo(3));

            var serialized = new SerializedObject(_settings);
            serialized.FindProperty("_language").enumValueIndex = (int)Language.Korean;
            serialized.ApplyModifiedProperties();

            Assert.That(_settings.Language, Is.EqualTo(Language.Korean));
            Assert.That(changes, Is.EqualTo(4));
        }

        private void AssertRejected(Action<PresentationSettings> breakSettings)
        {
            CreateSettings();
            breakSettings(_settings);
            Assert.Throws<ArgumentException>(() => _settings.Validate());
        }
    }
}
