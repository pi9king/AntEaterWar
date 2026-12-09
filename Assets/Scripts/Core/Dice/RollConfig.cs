using System;

namespace AntEaterWar.Dice
{
    /// [2026-12-09 생성] 굴림의 수치. 최대 굴림 횟수와 눈·문양의 가중치다. 강화가 바꾸는 값이라 설정으로 받는다 (기획서 D-21, D-35)
    [Serializable]
    public sealed class RollConfig
    {
        /// [2026-12-09 생성] 뽑기 한 번에 굴릴 수 있는 최대 횟수
        public int MaxRolls;

        /// [2026-12-09 생성] 눈 1~6의 가중치. 0 이상의 정수다
        public int[] PipWeights;

        /// [2026-12-09 생성] 문양(핥기, 할퀴기, 박치기)의 가중치. 0 이상의 정수다
        public int[] AffinityWeights;

        /// [2026-12-09 생성] 최대 굴림이 1보다 작거나, 가중치의 개수가 다르거나, 음수이거나, 합이 0이거나 int를 넘으면 ArgumentException으로 거절한다
        public void Validate()
        {
            if (MaxRolls < 1)
            {
                throw new ArgumentException($"최대 굴림 횟수는 1 이상이어야 한다 (값 {MaxRolls})", nameof(MaxRolls));
            }

            ValidateWeights(PipWeights, DieFace.MaxPips, nameof(PipWeights));
            ValidateWeights(AffinityWeights, AffinityRules.AffinityCount, nameof(AffinityWeights));
        }

        /// [2026-12-09 생성] 가중치 하나의 묶음을 검사한다
        private static void ValidateWeights(int[] weights, int count, string name)
        {
            if (weights == null || weights.Length != count)
            {
                throw new ArgumentException($"가중치는 {count}개여야 한다 (값 {weights?.Length.ToString() ?? "없음"})", name);
            }

            long total = 0;
            for (var i = 0; i < count; i++)
            {
                if (weights[i] < 0)
                {
                    throw new ArgumentException($"{i}번 가중치가 음수다 (값 {weights[i]})", name);
                }

                total += weights[i];
            }

            if (total <= 0 || total > int.MaxValue)
            {
                throw new ArgumentException($"가중치의 합은 1 이상 {int.MaxValue} 이하여야 한다 (값 {total})", name);
            }
        }
    }
}
