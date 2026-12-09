using System;
using System.Collections.Generic;

namespace AntEaterWar.Dice
{
    /// [2026-12-09 생성] 주사위 5개로 족보를 판정한다 (기획서 D-24, D-46, D-88, D-96, D-97)
    public static class HandRules
    {
        /// [2026-12-09 생성] 한 번의 굴림에 쓰는 주사위 수 (기획서 D-99)
        public const int DiceCount = 5;

        /// [2026-12-09 생성] 조건에 맞는 족보 가운데 가장 높은 족보를 돌려준다. 높은 족보부터 조건을 본다. 주사위가 5개가 아니거나 채워지지 않은 면이 있으면 거절한다
        public static Hand Evaluate(IReadOnlyList<DieFace> faces)
        {
            if (faces == null || faces.Count != DiceCount)
            {
                throw new ArgumentException($"주사위는 {DiceCount}개여야 한다", nameof(faces));
            }

            Span<int> pipCounts = stackalloc int[DieFace.MaxPips + 1];
            var firstAffinity = faces[0].Affinity;
            var flush = true;
            for (var i = 0; i < DiceCount; i++)
            {
                var face = faces[i];
                if (face.Pips < DieFace.MinPips || face.Pips > DieFace.MaxPips)
                {
                    throw new ArgumentException($"{i}번 주사위의 면이 채워지지 않았다 (눈 {face.Pips})", nameof(faces));
                }

                pipCounts[face.Pips]++;
                flush &= face.Affinity == firstAffinity;
            }

            var most = 0;
            var pairs = 0;
            for (var pips = DieFace.MinPips; pips <= DieFace.MaxPips; pips++)
            {
                most = Math.Max(most, pipCounts[pips]);
                if (pipCounts[pips] == 2)
                {
                    pairs++;
                }
            }

            var run = LongestRun(pipCounts);
            if (run == 5 && flush)
            {
                return Hand.StraightFlush;
            }

            if (most == 5)
            {
                return Hand.FiveDice;
            }

            if (most == 4)
            {
                return Hand.FourDice;
            }

            if (flush)
            {
                return Hand.Flush;
            }

            if (run == 5)
            {
                return Hand.LargeStraight;
            }

            if (most == 3 && pairs == 1)
            {
                return Hand.FullHouse;
            }

            if (run == 4)
            {
                return Hand.SmallStraight;
            }

            if (most == 3)
            {
                return Hand.Triple;
            }

            if (pairs == 2)
            {
                return Hand.TwoPair;
            }

            return pairs == 1 ? Hand.OnePair : Hand.NoHand;
        }

        /// [2026-12-09 생성] 나온 눈 가운데 가장 길게 이어지는 연속의 길이
        private static int LongestRun(Span<int> pipCounts)
        {
            var longest = 0;
            var current = 0;
            for (var pips = DieFace.MinPips; pips <= DieFace.MaxPips; pips++)
            {
                current = pipCounts[pips] > 0 ? current + 1 : 0;
                longest = Math.Max(longest, current);
            }

            return longest;
        }
    }
}
