using System;
using System.Collections.Generic;
using AntEaterWar.Anteaters;

namespace AntEaterWar.Yard
{
    /// [2026-12-10 생성] 길가의 자리에 놓인 개미핥기. 자리마다 한 마리이고, 열린 자리에만 놓는다. 놓기·옮기기·맞바꾸기·내리기는 판(RunSession)을 거쳐서만 한다 (기획서 D-30, D-32, D-151, 작업계획 2단계 '모델이 잡은 것'의 '끌어 놓기')
    public sealed class Placement
    {
        private readonly bool[] _open;
        private readonly Anteater[] _occupants;
        private readonly IReadOnlyList<Anteater> _occupantsView;

        /// [2026-12-10 생성] 길 시안의 자리로 빈 자리들을 만든다. 열림 여부는 시안의 처음 열림을 따른다
        internal Placement(IReadOnlyList<YardSpot> spots)
        {
            _open = new bool[spots.Count];
            _occupants = new Anteater[spots.Count];
            _occupantsView = Array.AsReadOnly(_occupants);
            for (var i = 0; i < spots.Count; i++)
            {
                _open[i] = spots[i].OpenAtStart;
            }
        }

        /// [2026-12-10 생성] 자리 수
        public int Count => _occupants.Length;

        /// [2026-12-10 생성] 자리마다 놓인 개미핥기. 빈 자리는 빈 개미핥기(IsEmpty)다
        public IReadOnlyList<Anteater> Occupants => _occupantsView;

        /// [2026-12-10 생성] 자리가 열려 있는지. 잠긴 자리는 보이기만 하고 놓을 수 없다
        public bool IsOpen(int spot)
        {
            RequireSpot(spot, nameof(spot));
            return _open[spot];
        }

        /// [2026-12-10 생성] 대기석에서 한 마리를 꺼내 열린 자리에 놓는다. 개미핥기가 있던 자리면 있던 개미핥기를 대기석에 넣는다. 범위 밖 번호, 잘못된 개미핥기, 잠긴 자리, 대기석에 없는 개미핥기는 아무것도 바꾸기 전에 거절한다
        internal void PlaceFromBench(Bench bench, Anteater anteater, int spot)
        {
            RequireSpot(spot, nameof(spot));
            anteater.Validate();
            RequireOpen(spot);
            bench.Take(anteater.Id, anteater.Affinity, anteater.Stars);
            var occupant = _occupants[spot];
            if (!occupant.IsEmpty)
            {
                bench.Add(occupant.Id, occupant.Affinity, occupant.Stars);
            }

            _occupants[spot] = anteater;
        }

        /// [2026-12-10 생성] 자리의 개미핥기를 다른 열린 자리로 옮기고, 그 자리에 개미핥기가 있으면 맞바꾼다. 바뀐 것이 있으면 참이다. 같은 자리면 아무것도 바꾸지 않는다. 범위 밖 번호, 빈 자리에서 옮기기, 잠긴 자리로 옮기기는 거절한다
        internal bool Move(int from, int to)
        {
            RequireSpot(from, nameof(from));
            RequireSpot(to, nameof(to));
            RequireOccupied(from);
            RequireOpen(to);
            if (from == to)
            {
                return false;
            }

            var moved = _occupants[from];
            _occupants[from] = _occupants[to];
            _occupants[to] = moved;
            return true;
        }

        /// [2026-12-10 생성] 자리의 개미핥기를 대기석에 넣고 자리를 비운다. 범위 밖 번호와 빈 자리는 거절한다
        internal void ReturnToBench(Bench bench, int spot)
        {
            RequireSpot(spot, nameof(spot));
            RequireOccupied(spot);
            var occupant = _occupants[spot];
            bench.Add(occupant.Id, occupant.Affinity, occupant.Stars);
            _occupants[spot] = default;
        }

        /// [2026-12-10 생성] 꺼내 둔 자리 목록을 검사해 넣는다. 목록이 없거나 자리 수와 다르거나, 잘못된 개미핥기가 있거나, 잠긴 자리에 개미핥기가 있으면 아무것도 바꾸지 않고 거절한다
        internal void Load(Anteater[] occupants)
        {
            if (occupants == null || occupants.Length != _occupants.Length)
            {
                throw new ArgumentException($"자리 목록은 {_occupants.Length}개여야 한다 (값 {occupants?.Length.ToString() ?? "없음"})", nameof(occupants));
            }

            for (var i = 0; i < occupants.Length; i++)
            {
                if (occupants[i].IsEmpty)
                {
                    continue;
                }

                occupants[i].Validate();
                if (!_open[i])
                {
                    throw new ArgumentException($"잠긴 {i}번 자리에 개미핥기가 있다", nameof(occupants));
                }
            }

            for (var i = 0; i < occupants.Length; i++)
            {
                _occupants[i] = occupants[i].IsEmpty ? default : occupants[i];
            }
        }

        /// [2026-12-10 생성] 열린 자리인지 본다. 잠긴 자리면 InvalidOperationException이다
        private void RequireOpen(int spot)
        {
            if (!_open[spot])
            {
                throw new InvalidOperationException($"{spot}번 자리는 잠겨 있다");
            }
        }

        /// [2026-12-10 생성] 개미핥기가 있는 자리인지 본다. 빈 자리면 InvalidOperationException이다
        private void RequireOccupied(int spot)
        {
            if (_occupants[spot].IsEmpty)
            {
                throw new InvalidOperationException($"{spot}번 자리가 비었다");
            }
        }

        /// [2026-12-10 생성] 자리 번호가 범위 안인지 본다
        private void RequireSpot(int spot, string name)
        {
            if (spot < 0 || spot >= _occupants.Length)
            {
                throw new ArgumentOutOfRangeException(name, spot, $"자리 번호는 0~{_occupants.Length - 1}이다");
            }
        }
    }
}
