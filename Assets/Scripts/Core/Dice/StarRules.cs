using System;
using System.Collections.Generic;

namespace AntEaterWar.Dice
{
    /// [2026-12-09 생성] 눈의 합과 족보로 별 등급을 정한다 (기획서 D-26, D-48, D-57, D-141)
    public static class StarRules
    {
        /// [2026-12-09 생성] 별 등급이 없는 족보의 별 수
        public const int NoStars = 0;

        /// [2026-12-09 생성] 가장 많은 별 수
        public const int MaxStars = 3;

        /// [2026-12-09 생성] 주사위 5개의 눈의 합 가운데 가장 작은 값
        public const int MinPipSum = HandRules.DiceCount * DieFace.MinPips;

        /// [2026-12-09 생성] 주사위 5개의 눈의 합 가운데 가장 큰 값
        public const int MaxPipSum = HandRules.DiceCount * DieFace.MaxPips;

        /// [2026-12-09 생성] 눈의 합. 주사위 다섯 개를 모두 더한다(기획서 5절 '별 등급'의 [기본값]). 주사위가 5개가 아니면 거절한다
        public static int PipSum(IReadOnlyList<DieFace> faces)
        {
            if (faces == null || faces.Count != HandRules.DiceCount)
            {
                throw new ArgumentException($"주사위는 {HandRules.DiceCount}개여야 한다", nameof(faces));
            }

            var sum = 0;
            for (var i = 0; i < HandRules.DiceCount; i++)
            {
                sum += faces[i].Pips;
            }

            return sum;
        }

        /// [2026-12-09 생성] 별 수(0~3). 족보의 구간이 없으면 0, 별 2개가 시작하는 합보다 작으면 1, 별 3개가 시작하는 합보다 작으면 2, 그 밖에는 3이다
        public static int Stars(StarConfig config, Hand hand, int pipSum)
        {
            if (config?.Bands == null)
            {
                throw new ArgumentException("별 등급의 구간이 없다", nameof(config));
            }

            if (pipSum < MinPipSum || pipSum > MaxPipSum)
            {
                throw new ArgumentOutOfRangeException(nameof(pipSum), pipSum, $"눈의 합은 {MinPipSum}~{MaxPipSum}이어야 한다");
            }

            foreach (var band in config.Bands)
            {
                if (band.Hand != hand)
                {
                    continue;
                }

                if (pipSum < band.TwoStarsFrom)
                {
                    return 1;
                }

                return pipSum < band.ThreeStarsFrom ? 2 : 3;
            }

            return NoStars;
        }
    }
}
