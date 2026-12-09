using System;
using System.Collections.Generic;

namespace AntEaterWar.Dice
{
    /// [2026-12-09 생성] 남기지 않은 주사위를 가중치대로 굴리고 계열을 정한다 (기획서 D-21, D-23, D-35, D-99, D-145)
    public static class RollRules
    {
        /// [2026-12-09 생성] 남기지 않은 주사위를 번호 순으로 굴려 faces를 바꾸고 계열을 돌려준다. 주사위마다 눈을 먼저 뽑고 문양을 뽑는다. 다 굴린 뒤에 문양의 수가 갈렸으면 계열을 한 번 뽑는다
        public static Affinity Roll(DieFace[] faces, IReadOnlyList<bool> held, RollConfig config, IRandom random)
        {
            if (faces == null || faces.Length != HandRules.DiceCount)
            {
                throw new ArgumentException($"주사위는 {HandRules.DiceCount}개여야 한다", nameof(faces));
            }

            if (held == null || held.Count != HandRules.DiceCount)
            {
                throw new ArgumentException($"남긴 표시는 {HandRules.DiceCount}개여야 한다", nameof(held));
            }

            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            config.Validate();
            for (var i = 0; i < HandRules.DiceCount; i++)
            {
                if (held[i])
                {
                    continue;
                }

                var pips = DieFace.MinPips + PickWeighted(config.PipWeights, random);
                var affinity = (Affinity)PickWeighted(config.AffinityWeights, random);
                faces[i] = new DieFace(pips, affinity);
            }

            return AffinityRules.Decide(faces, random);
        }

        /// [2026-12-09 생성] 가중치의 합 미만의 수를 하나 뽑고, 가중치를 앞에서부터 쌓아 그 수가 들어가는 칸의 번호를 돌려준다. 가중치가 0인 칸은 나오지 않는다
        private static int PickWeighted(int[] weights, IRandom random)
        {
            var total = 0;
            foreach (var weight in weights)
            {
                total += weight;
            }

            var draw = random.Next(total);
            var cumulative = 0;
            for (var i = 0; i < weights.Length; i++)
            {
                cumulative += weights[i];
                if (draw < cumulative)
                {
                    return i;
                }
            }

            throw new InvalidOperationException($"난수 {draw}가 가중치의 합 {total} 밖이다");
        }
    }
}
