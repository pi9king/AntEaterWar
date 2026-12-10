using System;
using AntEaterWar.Combat;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 웨이브의 설정. 점수의 식, 크기별 점수 비율(합 100), 체력의 증가, 나오는 시간, 동시 상한이 범위를 벗어나면 거절한다 (기획서 5절 '전투 수치', 개발규칙 5절 '오류')
    public sealed class WaveConfigTests
    {
        /// [2026-12-10 생성] 테스트의 웨이브 설정이 검증을 통과한다. 처음 웨이브들의 비율은 없어도 된다
        [Test]
        public void ShouldAcceptValidWaveConfig()
        {
            var config = TestRuns.Waves();
            Assert.DoesNotThrow(() => config.Validate());

            config.Opening = new WaveMix[0];
            Assert.DoesNotThrow(() => config.Validate());
        }

        /// [2026-12-10 생성] 점수 비율은 크기마다 0 이상이고 합이 100이어야 한다. 도는 비율은 하나 이상이어야 한다
        [Test]
        public void ShouldRejectMixesThatDoNotSumToHundred()
        {
            AssertRejected(c => c.Opening = null);
            AssertRejected(c => c.Cycle = null);
            AssertRejected(c => c.Cycle = new WaveMix[0]);
            AssertRejected(c => c.Opening[0] = new WaveMix { Small = 60, Medium = 30, Large = 0 });
            AssertRejected(c => c.Cycle[0] = new WaveMix { Small = 110, Medium = -10, Large = 0 });
        }

        /// [2026-12-10 생성] 점수, 체력의 증가, 나오는 시간, 동시 상한이 범위 밖이면 거절한다
        [Test]
        public void ShouldRejectOutOfRangeValues()
        {
            AssertRejected(c => c.ScoreBase = -1);
            AssertRejected(c => c.ScorePerWave = -1);
            AssertRejected(c => c.HealthGrowth = 0);
            AssertRejected(c => c.HealthGrowth = double.NaN);
            AssertRejected(c => c.SpawnSeconds = -1);
            AssertRejected(c => c.MaxAntsOnField = 0);
        }

        private static void AssertRejected(Action<WaveConfig> breakConfig)
        {
            var config = TestRuns.Waves();
            breakConfig(config);
            Assert.Throws<ArgumentException>(() => config.Validate());
        }
    }
}
