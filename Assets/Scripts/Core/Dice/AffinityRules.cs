using System;
using System.Collections.Generic;

namespace AntEaterWar.Dice
{
    /// [2026-12-09 생성] 주사위 5개의 문양으로 계열을 정한다 (기획서 D-25, D-47, D-145)
    public static class AffinityRules
    {
        /// [2026-12-09 생성] 문양의 종류 수
        public const int AffinityCount = 3;

        /// [2026-12-09 생성] 가장 많은 문양의 수가 같은 문양이 둘 이상인지 본다
        public static bool IsTied(IReadOnlyList<DieFace> faces)
        {
            Span<int> counts = stackalloc int[AffinityCount];
            return CountMost(faces, counts, out _) > 1;
        }

        /// [2026-12-09 생성] 문양이 가장 많은 문양 가운데 하나인지 본다
        public static bool IsMostCommon(IReadOnlyList<DieFace> faces, Affinity affinity)
        {
            if (!Enum.IsDefined(typeof(Affinity), affinity))
            {
                throw new ArgumentOutOfRangeException(nameof(affinity), affinity, "정의되지 않은 문양이다");
            }

            Span<int> counts = stackalloc int[AffinityCount];
            CountMost(faces, counts, out var most);
            return counts[(int)affinity] == most;
        }

        /// [2026-12-09 생성] 가장 많은 문양을 계열로 정한다. 수가 같으면 그 문양들을 계열 순서로 놓고 난수를 한 번 뽑아 고른다. 갈리지 않으면 난수를 쓰지 않는다
        public static Affinity Decide(IReadOnlyList<DieFace> faces, IRandom random)
        {
            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            Span<int> counts = stackalloc int[AffinityCount];
            var candidates = CountMost(faces, counts, out var most);
            var pick = candidates > 1 ? random.Next(candidates) : 0;
            if (pick < 0 || pick >= candidates)
            {
                throw new InvalidOperationException($"난수 {pick}가 후보 수 {candidates} 밖이다");
            }

            for (var i = 0; i < AffinityCount; i++)
            {
                if (counts[i] == most && pick-- == 0)
                {
                    return (Affinity)i;
                }
            }

            throw new InvalidOperationException("계열을 고르지 못했다");
        }

        /// [2026-12-09 생성] 문양마다 세어 counts에 넣고, 가장 많은 수(most)와 그 수를 가진 문양이 몇 종인지 돌려준다. 주사위가 5개가 아니면 거절한다
        private static int CountMost(IReadOnlyList<DieFace> faces, Span<int> counts, out int most)
        {
            if (faces == null || faces.Count != HandRules.DiceCount)
            {
                throw new ArgumentException($"주사위는 {HandRules.DiceCount}개여야 한다", nameof(faces));
            }

            for (var i = 0; i < HandRules.DiceCount; i++)
            {
                counts[(int)faces[i].Affinity]++;
            }

            most = 0;
            var candidates = 0;
            for (var i = 0; i < AffinityCount; i++)
            {
                if (counts[i] > most)
                {
                    most = counts[i];
                    candidates = 1;
                }
                else if (counts[i] == most)
                {
                    candidates++;
                }
            }

            return candidates;
        }
    }
}
