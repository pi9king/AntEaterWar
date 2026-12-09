using System;
using System.Collections.Generic;
using AntEaterWar.Dice;

namespace AntEaterWar.Anteaters
{
    /// [2026-12-09 생성] 대기석. 판에 놓지 않은 개미핥기를 칸에 쌓아 둔다. 칸 수와 수량에 상한이 없다 (기획서 D-31, D-101, D-127, D-128)
    public sealed class Bench
    {
        /// [2026-12-09 생성] 족보의 높낮이 방향. 참이면 낮은 족보부터 놓는다. 기획서에 방향이 없어 족보표의 순서를 따른 [기본값]이다. 방향은 여기서만 바꾼다
        public static readonly bool LowHandsFirst = true;

        private readonly List<BenchSlot> _slots = new List<BenchSlot>();

        /// [2026-12-09 생성] 정렬된 칸. 족보의 높낮이, 그 안에서 계열(핥기, 할퀴기, 박치기), 그 안에서 별(적은 것부터) 순이다
        public IReadOnlyList<BenchSlot> Slots => _slots;

        /// [2026-12-09 생성] 개미핥기 한 마리를 넣는다. 같은 열쇠의 칸이 있으면 수량을 늘리고, 없으면 정렬된 자리에 새 칸을 낸다. 모르는 ID, 정의되지 않은 계열, 0~3 밖의 별은 거절한다
        public void Add(string anteaterId, Affinity affinity, int stars)
        {
            BasicAnteaters.HandOf(anteaterId);
            if (!Enum.IsDefined(typeof(Affinity), affinity))
            {
                throw new ArgumentOutOfRangeException(nameof(affinity), affinity, "정의되지 않은 계열이다");
            }

            if (stars < StarRules.NoStars || stars > StarRules.MaxStars)
            {
                throw new ArgumentOutOfRangeException(nameof(stars), stars, $"별은 {StarRules.NoStars}~{StarRules.MaxStars}이어야 한다");
            }

            var added = new BenchSlot { AnteaterId = anteaterId, Affinity = affinity, Stars = stars, Count = 1 };
            for (var i = 0; i < _slots.Count; i++)
            {
                var order = Compare(added, _slots[i]);
                if (order == 0)
                {
                    var slot = _slots[i];
                    slot.Count++;
                    _slots[i] = slot;
                    return;
                }

                if (order < 0)
                {
                    _slots.Insert(i, added);
                    return;
                }
            }

            _slots.Add(added);
        }

        /// [2026-12-09 생성] 두 칸의 순서를 비교한다. 0이면 같은 열쇠다
        private static int Compare(BenchSlot a, BenchSlot b)
        {
            var handA = BasicAnteaters.HandOf(a.AnteaterId);
            var handB = BasicAnteaters.HandOf(b.AnteaterId);
            var byHand = LowHandsFirst ? handA.CompareTo(handB) : handB.CompareTo(handA);
            if (byHand != 0)
            {
                return byHand;
            }

            var byAffinity = a.Affinity.CompareTo(b.Affinity);
            return byAffinity != 0 ? byAffinity : a.Stars.CompareTo(b.Stars);
        }
    }
}
