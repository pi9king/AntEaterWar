using System;

namespace AntEaterWar.Combat
{
    /// [2026-12-10 생성] 웨이브의 수치. 점수의 식, 크기별 점수 비율, 체력의 증가, 나오는 시간, 동시 상한이다. 값은 수치 에셋이 채운다 (기획서 5절 '전투 수치', 개발규칙 6절)
    [Serializable]
    public sealed class WaveConfig
    {
        /// [2026-12-10 생성] 웨이브 점수의 고정 값. 웨이브 n의 점수는 ScoreBase + ScorePerWave × n이다
        public int ScoreBase;

        /// [2026-12-10 생성] 웨이브마다 더하는 점수
        public int ScorePerWave;

        /// [2026-12-10 생성] 처음 웨이브들의 비율. 웨이브 1부터 하나씩 쓴다
        public WaveMix[] Opening;

        /// [2026-12-10 생성] 처음 웨이브들 뒤에 차례로 도는 비율
        public WaveMix[] Cycle;

        /// [2026-12-10 생성] 웨이브마다 개미 체력에 곱하는 값. 웨이브 n의 체력은 웨이브 1의 체력 × HealthGrowth^(n−1)이다
        public double HealthGrowth;

        /// [2026-12-10 생성] 한 웨이브의 개미가 나오는 시간(초)
        public double SpawnSeconds;

        /// [2026-12-10 생성] 판 위에 동시에 있을 수 있는 개미의 수
        public int MaxAntsOnField;

        /// [2026-12-10 생성] 음수인 점수, 빠진 비율 목록, 비어 있는 도는 비율, 음수이거나 합이 100이 아닌 비율, 0 이하인 체력의 증가, 음수인 나오는 시간, 1보다 작은 동시 상한을 ArgumentException으로 거절한다
        public void Validate()
        {
            Require.AtLeast(ScoreBase, 0, nameof(ScoreBase));
            Require.AtLeast(ScorePerWave, 0, nameof(ScorePerWave));
            RequireMixes(Opening, 0, nameof(Opening));
            RequireMixes(Cycle, 1, nameof(Cycle));
            Require.Positive(HealthGrowth, nameof(HealthGrowth));
            Require.NotNegative(SpawnSeconds, nameof(SpawnSeconds));
            Require.AtLeast(MaxAntsOnField, 1, nameof(MaxAntsOnField));
        }

        /// [2026-12-10 생성] 비율 목록이 있고, 하한 개수 이상이며, 비율마다 0 이상이고 합이 100인지 본다
        private static void RequireMixes(WaveMix[] mixes, int minCount, string name)
        {
            if (mixes == null || mixes.Length < minCount)
            {
                throw new ArgumentException($"{name}은 {minCount}개 이상이어야 한다 (값 {mixes?.Length.ToString() ?? "없음"})", name);
            }

            for (var i = 0; i < mixes.Length; i++)
            {
                var mix = mixes[i];
                if (mix.Small < 0 || mix.Medium < 0 || mix.Large < 0 || mix.Small + mix.Medium + mix.Large != 100)
                {
                    throw new ArgumentException($"{name}[{i}]의 비율({mix.Small}/{mix.Medium}/{mix.Large})은 0 이상이고 합이 100이어야 한다", name);
                }
            }
        }
    }
}
