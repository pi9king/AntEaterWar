using System;
using System.Collections.Generic;

namespace AntEaterWar.Combat
{
    /// [2026-12-10 생성] 웨이브 만들기. 점수, 크기별 마릿수, 체력, 나오는 때 (기획서 5절 '전투 수치', 작업계획 2단계 '모델이 잡은 것')
    public static class WaveRules
    {
        private static readonly IComparer<AntSpawn> SpawnOrder = new SpawnComparer();

        /// [2026-12-10 생성] 웨이브 점수. 고정 값 + 웨이브마다 더하는 점수 × 웨이브 번호다
        public static int ScoreOf(WaveConfig config, int wave)
        {
            RequireWave(wave);
            return checked(config.ScoreBase + config.ScorePerWave * wave);
        }

        /// [2026-12-10 생성] 웨이브의 크기별 점수 비율. 처음 웨이브들은 처음 비율을 하나씩 쓰고, 그 뒤로는 도는 비율을 차례로 되풀이한다
        public static WaveMix MixOf(WaveConfig config, int wave)
        {
            RequireWave(wave);
            var opening = config.Opening.Length;
            return wave <= opening ? config.Opening[wave - 1] : config.Cycle[(wave - opening - 1) % config.Cycle.Length];
        }

        /// [2026-12-10 생성] 웨이브에 나오는 크기별 마릿수. 점수 × 비율을 그 크기의 웨이브 점수로 나눠 반올림하고 0.5는 올린다. 정수로 셈해 어긋나지 않는다
        public static int CountOf(WaveConfig config, CombatConfig combat, int wave, AntSize size)
        {
            var share = (long)ScoreOf(config, wave) * MixOf(config, wave).PercentOf(size);
            var perAnt = 100L * combat.AntOf(size).WaveScore;
            return checked((int)((2 * share + perAnt) / (2 * perAnt)));
        }

        /// [2026-12-10 생성] 웨이브의 크기별 체력. 웨이브 1의 체력 × 체력의 증가^(웨이브 − 1)이고 반올림하지 않는다
        public static double HealthOf(WaveConfig config, CombatConfig combat, int wave, AntSize size)
        {
            RequireWave(wave);
            return combat.AntOf(size).Health * Math.Pow(config.HealthGrowth, wave - 1);
        }

        /// [2026-12-10 생성] 웨이브의 개미가 나오는 때를 목록에 채운다(앞의 내용은 비운다). 크기마다 나오는 시간을 그 크기의 마릿수로 고르게 나누고, 나오는 때와 크기(소형, 중형, 대형) 순으로 늘어놓는다
        public static void FillSpawns(WaveConfig config, CombatConfig combat, int wave, List<AntSpawn> spawns)
        {
            spawns.Clear();
            long steps = combat.StepsOf(config.SpawnSeconds);
            foreach (AntSize size in Enum.GetValues(typeof(AntSize)))
            {
                var count = CountOf(config, combat, wave, size);
                for (var i = 0; i < count; i++)
                {
                    spawns.Add(new AntSpawn((int)(i * steps / count), size));
                }
            }

            spawns.Sort(SpawnOrder);
        }

        /// [2026-12-10 생성] 웨이브 번호가 1 이상인지 본다
        private static void RequireWave(int wave)
        {
            if (wave < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(wave), wave, "웨이브 번호는 1부터다");
            }
        }

        /// [2026-12-10 생성] 나오는 때, 그다음 크기 순
        private sealed class SpawnComparer : IComparer<AntSpawn>
        {
            /// [2026-12-10 생성] x가 앞서면 음수
            public int Compare(AntSpawn x, AntSpawn y)
            {
                return x.Tick != y.Tick ? x.Tick.CompareTo(y.Tick) : x.Size.CompareTo(y.Size);
            }
        }
    }
}
