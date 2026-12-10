using System;
using System.Collections.Generic;
using System.Linq;
using AntEaterWar.Combat;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 웨이브 만들기. 점수, 크기별 마릿수, 체력의 증가, 나오는 시각 (기획서 5절 '전투 수치', 작업계획 2단계 '테스트')
    public sealed class WaveRulesTests
    {
        /// [2026-12-10 생성] 기획서 5절의 웨이브 수치. 테스트 안에서 넣어 작업계획의 표와 맞대어 본다. 에셋의 값은 못 박지 않는다 (개발규칙 6절)
        private static WaveConfig DesignWaves()
        {
            return new WaveConfig
            {
                ScoreBase = 20,
                ScorePerWave = 10,
                Opening = new[]
                {
                    new WaveMix { Small = 100 },
                    new WaveMix { Small = 100 },
                    new WaveMix { Small = 60, Medium = 40 },
                    new WaveMix { Small = 60, Medium = 40 },
                },
                Cycle = new[]
                {
                    new WaveMix { Small = 40, Medium = 40, Large = 20 },
                    new WaveMix { Small = 20, Medium = 60, Large = 20 },
                    new WaveMix { Small = 20, Medium = 30, Large = 50 },
                    new WaveMix { Small = 80, Medium = 20 },
                },
                HealthGrowth = 1.12,
                SpawnSeconds = 20,
                MaxAntsOnField = 80,
            };
        }

        /// [2026-12-10 생성] 기획서 5절의 수치를 넣으면 작업계획 2단계 '테스트'의 웨이브 표와 같다. 웨이브 점수는 소형 1, 중형 3, 대형 10이다
        [TestCase(1, 30, 30, 0, 0, 1.0)]
        [TestCase(3, 50, 30, 7, 0, 1.2544)]
        [TestCase(5, 70, 28, 9, 1, 1.5735)]
        [TestCase(7, 90, 18, 9, 5, 1.9738)]
        [TestCase(8, 100, 80, 7, 0, 2.2107)]
        [TestCase(10, 120, 24, 24, 2, 2.7731)]
        [TestCase(15, 170, 34, 17, 9, 4.8871)]
        [TestCase(20, 220, 176, 15, 0, 8.6128)]
        public void ShouldReproducePlannedWaveTable(int wave, int score, int small, int medium, int large, double healthScale)
        {
            var waves = DesignWaves();
            var combat = TestRuns.Combat();

            Assert.That(WaveRules.ScoreOf(waves, wave), Is.EqualTo(score));
            Assert.That(WaveRules.CountOf(waves, combat, wave, AntSize.Small), Is.EqualTo(small));
            Assert.That(WaveRules.CountOf(waves, combat, wave, AntSize.Medium), Is.EqualTo(medium));
            Assert.That(WaveRules.CountOf(waves, combat, wave, AntSize.Large), Is.EqualTo(large));
            foreach (AntSize size in Enum.GetValues(typeof(AntSize)))
            {
                var expected = combat.AntOf(size).Health * healthScale;
                Assert.That(WaveRules.HealthOf(waves, combat, wave, size), Is.EqualTo(expected).Within(expected * 5e-5), size.ToString());
            }
        }

        /// [2026-12-10 생성] [기본값] 마릿수는 반올림하고 0.5는 올린다. 2.5는 3, 0.5는 1이다 (작업계획 2단계 '모델이 잡은 것'의 '마릿수와 체력의 셈')
        [TestCase(5, 3)]
        [TestCase(1, 1)]
        [TestCase(3, 2)]
        public void ShouldRoundHalfCountUp(int score, int expected)
        {
            var waves = TestRuns.Waves();
            waves.ScoreBase = score;
            waves.ScorePerWave = 0;
            waves.Opening = new WaveMix[0];
            waves.Cycle = new[] { new WaveMix { Small = 50, Medium = 50 } };

            Assert.That(WaveRules.CountOf(waves, TestRuns.Combat(), 1, AntSize.Small), Is.EqualTo(expected));
        }

        /// [2026-12-10 생성] [기본값] 체력은 웨이브마다 체력의 증가를 곱하고 반올림하지 않는다 (작업계획 2단계 '모델이 잡은 것'의 '마릿수와 체력의 셈')
        [Test]
        public void ShouldGrowHealthEveryWaveWithoutRounding()
        {
            var waves = TestRuns.Waves();
            waves.HealthGrowth = 1.12;
            var combat = TestRuns.Combat();

            Assert.That(WaveRules.HealthOf(waves, combat, 1, AntSize.Small), Is.EqualTo(10));
            Assert.That(WaveRules.HealthOf(waves, combat, 2, AntSize.Small), Is.EqualTo(11.2).Within(1e-9));
            Assert.That(WaveRules.HealthOf(waves, combat, 3, AntSize.Medium), Is.EqualTo(40 * 1.2544).Within(1e-9));
        }

        /// [2026-12-10 생성] 처음 웨이브들은 처음 비율을 하나씩 쓰고, 그 뒤로는 도는 비율을 차례로 되풀이한다 (기획서 5절 '전투 수치')
        [Test]
        public void ShouldUseOpeningMixesThenRepeatCycle()
        {
            var waves = TestRuns.Waves();
            var combat = TestRuns.Combat();

            var sizes = Enumerable.Range(1, 5).Select(wave => WaveRules.MixOf(waves, wave)).ToArray();

            Assert.That(sizes.Select(m => (m.Small, m.Medium, m.Large)), Is.EqualTo(new[] { (100, 0, 0), (0, 100, 0), (0, 0, 100), (0, 100, 0), (0, 0, 100) }));
            Assert.That(WaveRules.CountOf(waves, combat, 1, AntSize.Small), Is.EqualTo(3));
            Assert.That(WaveRules.CountOf(waves, combat, 2, AntSize.Medium), Is.EqualTo(1));
            Assert.That(WaveRules.CountOf(waves, combat, 2, AntSize.Small), Is.Zero);
        }

        /// [2026-12-10 생성] [기본값] 크기마다 나오는 시간을 그 크기의 마릿수로 고르게 나눠 나오고, 크기끼리 섞인다. 같은 때에 나오면 소형, 중형, 대형 순이다. 2초는 0.25초 간격으로 8번이라, 소형 4마리는 0·2·4·6번째, 중형 2마리는 0·4번째 계산에 나온다 (작업계획 2단계 '모델이 잡은 것'의 '개미가 나오는 순서')
        [Test]
        public void ShouldSpreadEachSizeEvenlyOverSpawnTime()
        {
            var waves = TestRuns.Waves();
            waves.ScoreBase = 10;
            waves.ScorePerWave = 0;
            waves.Opening = new WaveMix[0];
            waves.Cycle = new[] { new WaveMix { Small = 40, Medium = 60 } };
            var spawns = new List<AntSpawn>();

            WaveRules.FillSpawns(waves, TestRuns.Combat(), 1, spawns);

            Assert.That(spawns.Select(s => (s.Tick, s.Size)), Is.EqualTo(new[]
            {
                (0, AntSize.Small), (0, AntSize.Medium), (2, AntSize.Small), (4, AntSize.Small), (4, AntSize.Medium), (6, AntSize.Small),
            }));
        }

        /// [2026-12-10 생성] 나오는 목록을 다시 채우면 앞의 목록을 비우고 채운다
        [Test]
        public void ShouldReplacePreviousSpawnsWhenFillingAgain()
        {
            var spawns = new List<AntSpawn>();
            WaveRules.FillSpawns(TestRuns.Waves(), TestRuns.Combat(), 1, spawns);
            WaveRules.FillSpawns(TestRuns.Waves(), TestRuns.Combat(), 2, spawns);

            Assert.That(spawns.Select(s => (s.Tick, s.Size)), Is.EqualTo(new[] { (0, AntSize.Medium) }));
        }

        /// [2026-12-10 생성] 웨이브 번호는 1부터다
        [Test]
        public void ShouldRejectWaveBeforeFirst()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => WaveRules.ScoreOf(TestRuns.Waves(), 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => WaveRules.MixOf(TestRuns.Waves(), 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => WaveRules.HealthOf(TestRuns.Waves(), TestRuns.Combat(), 0, AntSize.Small));
        }
    }
}
