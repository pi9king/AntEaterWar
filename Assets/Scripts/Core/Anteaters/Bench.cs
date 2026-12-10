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

        /// [2026-12-09 생성] 빈 대기석
        public Bench()
        {
        }

        /// [2026-12-09 생성] 꺼내 둔 칸으로 대기석을 되살린다. 칸은 정렬된 자리에 놓는다. 같은 열쇠가 둘이거나 수량이 1보다 작거나 잘못된 개미핥기면 거절한다
        public Bench(IEnumerable<BenchSlot> slots)
        {
            if (slots == null)
            {
                throw new ArgumentNullException(nameof(slots));
            }

            foreach (var slot in slots)
            {
                var restored = Checked(slot.AnteaterId, slot.Affinity, slot.Stars, slot.Count);
                var index = FindPlace(restored, out var exists);
                if (exists)
                {
                    throw new ArgumentException($"같은 칸이 둘이다: {slot.AnteaterId}/{slot.Affinity}/{slot.Stars}", nameof(slots));
                }

                _slots.Insert(index, restored);
            }
        }

        /// [2026-12-09 생성] 정렬된 칸. 족보의 높낮이, 그 안에서 계열(핥기, 할퀴기, 박치기), 그 안에서 별(적은 것부터) 순이다
        public IReadOnlyList<BenchSlot> Slots => _slots;

        /// [2026-12-09 생성] 개미핥기 한 마리를 넣는다. 같은 열쇠의 칸이 있으면 수량을 늘리고, 없으면 정렬된 자리에 새 칸을 낸다. 모르는 ID, 정의되지 않은 계열, 0~3 밖의 별은 거절한다
        public void Add(string anteaterId, Affinity affinity, int stars)
        {
            var added = Checked(anteaterId, affinity, stars, 1);
            var index = FindPlace(added, out var exists);
            if (!exists)
            {
                _slots.Insert(index, added);
                return;
            }

            var slot = _slots[index];
            slot.Count++;
            _slots[index] = slot;
        }

        /// [2026-12-10 생성] 개미핥기 한 마리를 꺼낸다. 칸의 수량을 하나 줄이고, 마지막 한 마리면 칸을 없앤다. 대기석에 없으면 InvalidOperationException, 잘못된 개미핥기면 Add와 같은 예외로 거절한다 (작업계획 2단계 '구조')
        public void Take(string anteaterId, Affinity affinity, int stars)
        {
            var taken = Checked(anteaterId, affinity, stars, 1);
            var index = FindPlace(taken, out var exists);
            if (!exists)
            {
                throw new InvalidOperationException($"대기석에 없는 개미핥기다: {anteaterId}/{affinity}/{stars}");
            }

            var slot = _slots[index];
            if (slot.Count == 1)
            {
                _slots.RemoveAt(index);
                return;
            }

            slot.Count--;
            _slots[index] = slot;
        }

        /// [2026-12-09 생성, 2026-12-10 변경] 칸의 값을 검사해 칸을 만든다. 모르는 ID, 정의되지 않은 계열, 0~3 밖의 별(개미핥기의 검사), 1보다 작은 수량은 거절한다
        private static BenchSlot Checked(string anteaterId, Affinity affinity, int stars, int count)
        {
            new Anteater(anteaterId, affinity, stars);
            if (count < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "수량은 1 이상이어야 한다");
            }

            return new BenchSlot { AnteaterId = anteaterId, Affinity = affinity, Stars = stars, Count = count };
        }

        /// [2026-12-09 생성] 칸이 놓일 자리를 찾는다. 같은 열쇠의 칸이 있으면 exists가 참이고 그 칸의 번호를 돌려준다
        private int FindPlace(BenchSlot slot, out bool exists)
        {
            for (var i = 0; i < _slots.Count; i++)
            {
                var order = Compare(slot, _slots[i]);
                if (order <= 0)
                {
                    exists = order == 0;
                    return i;
                }
            }

            exists = false;
            return _slots.Count;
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
