using System;
using System.Collections.Generic;
using AntEaterWar.Anteaters;
using AntEaterWar.Dice;
using AntEaterWar.Yard;

namespace AntEaterWar.Run
{
    /// [2026-12-09 생성, 2026-12-10 변경] 판 하나. 간식, 뽑기 값, 굴림, 남기기, 확정, 대기석, 길가의 자리와 배치를 맡는다. 결과를 먼저 정하고 이벤트를 낸다 (기획서 3절 '뽑기 한 번의 순서', D-30, D-32, 개발규칙 6절 '저장 시점')
    public sealed class RunSession
    {
        private readonly RunConfig _config;
        private readonly IRandom _random;
        private readonly DieFace[] _faces = new DieFace[HandRules.DiceCount];
        private readonly bool[] _held = new bool[HandRules.DiceCount];
        private readonly IReadOnlyList<DieFace> _facesView;
        private readonly IReadOnlyList<bool> _heldView;

        /// [2026-12-09 생성, 2026-12-10 변경] 판을 시작한다. 간식은 시작 간식, 뽑은 횟수 0, 굴리지 않은 상태이고(D-109), 길가의 자리는 모두 비었다. 설정이나 길 시안이 잘못되면 거절한다
        public RunSession(RunConfig config, YardConfig yard, IRandom random)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            Yard = yard ?? throw new ArgumentNullException(nameof(yard));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            config.Validate();
            yard.Validate();
            Path = new YardPath(yard.Corners, yard.CornerRadius);
            Placement = new Placement(yard.Spots);
            _facesView = Array.AsReadOnly(_faces);
            _heldView = Array.AsReadOnly(_held);
            Snacks = config.StartingSnacks;
            Bench = new Bench();
        }

        /// [2026-12-09 생성, 2026-12-10 변경] 꺼내 둔 상태 묶음으로 판을 이어 간다. 난수는 묶음의 상태에서 이어 가는 PCG32다. 깨진 묶음은 대체값으로 메우지 않고 거절한다
        public static RunSession Restore(RunConfig config, YardConfig yard, RunState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            var session = new RunSession(config, yard, new Pcg32Random(state.Random));
            session.Load(state);
            return session;
        }

        /// [2026-12-09 생성] 굴렸을 때. 인자는 이번에 굴린 주사위의 표시다(참이면 이번에 굴렸다)
        public event Action<IReadOnlyList<bool>> Rolled;

        /// [2026-12-09 생성] 확정했을 때. 인자는 얻은 것이다
        public event Action<DrawOutcome> Confirmed;

        /// [2026-12-09 생성] 상태가 바뀌었을 때(굴림, 남긴 표시, 확정)
        public event Action Changed;

        /// [2026-12-09 생성] 가진 간식
        public int Snacks { get; private set; }

        /// [2026-12-09 생성] 이번 판에서 뽑은 횟수. 뽑기 값을 낼 때(처음 굴릴 때) 는다
        public int DrawCount { get; private set; }

        /// [2026-12-09 생성] 다음에 낼 뽑기 값. 처음 값 + 더하는 값 × 뽑은 횟수다 (D-142)
        public int NextDrawCost => checked(_config.DrawBaseCost + _config.DrawCostStep * DrawCount);

        /// [2026-12-09 생성] 이번 뽑기에서 굴린 횟수
        public int RollCount { get; private set; }

        /// [2026-12-09 생성] 이번 뽑기에서 남은 굴림 횟수
        public int RollsLeft => _config.Roll.MaxRolls - RollCount;

        /// [2026-12-09 생성] 이번 뽑기에서 한 번 이상 굴렸는지
        public bool HasRolled => RollCount > 0;

        /// [2026-12-09 생성] 주사위 5개의 면. 굴리기 전에는 채워지지 않은 면(눈 0)이다
        public IReadOnlyList<DieFace> Faces => _facesView;

        /// [2026-12-09 생성] 주사위 5개의 남긴 표시
        public IReadOnlyList<bool> Held => _heldView;

        /// [2026-12-09 생성] 지금 확정하면 얻는 것. 굴리기 전에는 없다 (D-104)
        public DrawOutcome? Preview { get; private set; }

        /// [2026-12-09 생성] 대기석
        public Bench Bench { get; private set; }

        /// [2026-12-10 생성] 이 판의 길 시안
        public YardConfig Yard { get; }

        /// [2026-12-10 생성] 길 시안으로 만든 길
        public YardPath Path { get; }

        /// [2026-12-10 생성] 길가의 자리에 놓인 개미핥기
        public Placement Placement { get; }

        /// [2026-12-09 생성] 지금 굴릴 수 있는지. 굴림이 남았고, 처음이면 간식이 뽑기 값 이상이고, 다시 굴릴 때는 남기지 않은 주사위가 있어야 한다
        public bool CanRoll
        {
            get
            {
                if (RollsLeft <= 0)
                {
                    return false;
                }

                return HasRolled ? Array.IndexOf(_held, false) >= 0 : Snacks >= NextDrawCost;
            }
        }

        /// [2026-12-09 생성] 지금 남긴 표시를 바꿀 수 있는지. 한 번 이상 굴렸고 굴림이 남았어야 한다
        public bool CanHold => HasRolled && RollsLeft > 0;

        /// [2026-12-09 생성] 지금 확정할 수 있는지. 한 번 이상 굴렸으면 언제든 된다 (D-102)
        public bool CanConfirm => HasRolled;

        /// [2026-12-09 생성] 지금 상태를 묶음으로 꺼낸다. 묶음은 판과 이어져 있지 않은 복사본이다. 상태를 꺼낼 수 없는 난수(PCG32가 아닌 것)로 시작한 판이면 거절한다
        public RunState Capture()
        {
            if (!(_random is Pcg32Random pcg))
            {
                throw new InvalidOperationException("이 판의 난수는 상태를 꺼낼 수 없다");
            }

            var state = new RunState
            {
                Snacks = Snacks,
                DrawCount = DrawCount,
                RollCount = RollCount,
                FacePips = new int[HandRules.DiceCount],
                FaceAffinities = new Affinity[HandRules.DiceCount],
                Held = (bool[])_held.Clone(),
                Affinity = Preview?.Affinity ?? default,
                Bench = new BenchSlot[Bench.Slots.Count],
                Random = pcg.State,
                Spots = new Anteater[Placement.Count],
            };
            for (var i = 0; i < HandRules.DiceCount; i++)
            {
                state.FacePips[i] = _faces[i].Pips;
                state.FaceAffinities[i] = _faces[i].Affinity;
            }

            for (var i = 0; i < state.Bench.Length; i++)
            {
                state.Bench[i] = Bench.Slots[i];
            }

            for (var i = 0; i < state.Spots.Length; i++)
            {
                state.Spots[i] = Placement.Occupants[i];
            }

            return state;
        }

        /// [2026-12-09 생성, 2026-12-09 변경] 남기지 않은 주사위를 굴리고 미리보기를 정한다. 처음 굴릴 때 뽑기 값을 내고 뽑은 횟수를 늘린다. 굴릴 수 없으면 예외다. 설정이 판을 시작한 뒤 잘못됐으면 아무것도 바꾸기 전에 ArgumentException으로 거절한다
        public void Roll()
        {
            _config.Validate();
            if (!CanRoll)
            {
                throw new InvalidOperationException($"지금은 굴릴 수 없다 (굴린 횟수 {RollCount}, 간식 {Snacks}, 뽑기 값 {NextDrawCost})");
            }

            if (!HasRolled)
            {
                Snacks -= NextDrawCost;
                DrawCount++;
            }

            var affinity = RollRules.Roll(_faces, _held, _config.Roll, _random);
            RollCount++;
            UpdatePreview(affinity);

            var rolled = new bool[HandRules.DiceCount];
            for (var i = 0; i < rolled.Length; i++)
            {
                rolled[i] = !_held[i];
            }

            Rolled?.Invoke(rolled);
            Changed?.Invoke();
        }

        /// [2026-12-09 생성] 주사위 하나의 남긴 표시를 바꾼다. 바꿀 수 없을 때는 예외다. 같은 값이면 아무 일도 없다
        public void SetHeld(int index, bool held)
        {
            if (index < 0 || index >= HandRules.DiceCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, $"주사위 번호는 0~{HandRules.DiceCount - 1}이다");
            }

            if (!CanHold)
            {
                throw new InvalidOperationException($"지금은 남길 주사위를 바꿀 수 없다 (굴린 횟수 {RollCount})");
            }

            if (_held[index] == held)
            {
                return;
            }

            _held[index] = held;
            Changed?.Invoke();
        }

        /// [2026-12-09 생성] 지금 결과로 족보를 정한다. 얻은 개미핥기를 대기석에 넣고(D-101) 뽑기를 굴리기 전으로 되돌린다. 굴리지 않았으면 예외다
        public DrawOutcome Confirm()
        {
            if (!CanConfirm || Preview == null)
            {
                throw new InvalidOperationException("굴리기 전에는 확정할 수 없다");
            }

            var outcome = Preview.Value;
            Bench.Add(outcome.AnteaterId, outcome.Affinity, outcome.Stars);
            RollCount = 0;
            Array.Clear(_faces, 0, _faces.Length);
            Array.Clear(_held, 0, _held.Length);
            Preview = null;

            Confirmed?.Invoke(outcome);
            Changed?.Invoke();
            return outcome;
        }

        /// [2026-12-10 생성] 대기석에서 한 마리를 꺼내 열린 자리에 놓는다. 개미핥기가 있던 자리면 있던 개미핥기는 대기석으로 내려간다. 잠긴 자리와 대기석에 없는 개미핥기는 InvalidOperationException으로 거절한다 (D-32, 작업계획 2단계 '모델이 잡은 것'의 '끌어 놓기')
        public void PlaceFromBench(Anteater anteater, int spot)
        {
            Placement.PlaceFromBench(Bench, anteater, spot);
            Changed?.Invoke();
        }

        /// [2026-12-10 생성] 자리의 개미핥기를 다른 열린 자리로 옮긴다. 개미핥기가 있는 자리면 둘이 자리를 바꾼다. 같은 자리면 아무 일도 없다. 빈 자리에서 옮기거나 잠긴 자리로 옮기면 InvalidOperationException으로 거절한다 (D-32)
        public void MoveSpot(int from, int to)
        {
            if (Placement.Move(from, to))
            {
                Changed?.Invoke();
            }
        }

        /// [2026-12-10 생성] 자리의 개미핥기를 대기석으로 내린다. 같은 족보·계열·별 등급의 칸에 다시 쌓인다. 빈 자리는 InvalidOperationException으로 거절한다 (D-31, 작업계획 2단계 '모델이 잡은 것'의 '대기석으로 내리기')
        public void ReturnToBench(int spot)
        {
            Placement.ReturnToBench(Bench, spot);
            Changed?.Invoke();
        }

        /// [2026-12-09 생성] 지금 면과 정해진 계열로 미리보기(족보, 개미핥기 ID, 계열, 별)를 정한다
        private void UpdatePreview(Affinity affinity)
        {
            var hand = HandRules.Evaluate(_faces);
            var stars = StarRules.Stars(_config.Stars, hand, StarRules.PipSum(_faces));
            Preview = new DrawOutcome(hand, BasicAnteaters.IdOf(hand), affinity, stars);
        }

        /// [2026-12-09 생성] 묶음을 검사해 판에 넣는다. 굴리기 전이면 면·남긴 표시·계열이 모두 기본값이어야 하고, 굴린 뒤면 면이 바르고 계열이 가장 많은 문양이어야 한다
        private void Load(RunState state)
        {
            RequireAtLeast(state.Snacks, 0, nameof(state.Snacks));
            RequireAtLeast(state.DrawCount, 0, nameof(state.DrawCount));
            RequireAtLeast(state.RollCount, 0, nameof(state.RollCount));
            if (state.RollCount > _config.Roll.MaxRolls)
            {
                throw new ArgumentException($"굴린 횟수({state.RollCount})가 최대 굴림({_config.Roll.MaxRolls})을 넘는다", nameof(state));
            }

            RequireDiceCount(state.FacePips?.Length, nameof(state.FacePips));
            RequireDiceCount(state.FaceAffinities?.Length, nameof(state.FaceAffinities));
            RequireDiceCount(state.Held?.Length, nameof(state.Held));
            if (!Enum.IsDefined(typeof(Affinity), state.Affinity))
            {
                throw new ArgumentException($"정해진 계열이 정의되지 않은 값이다 (값 {(int)state.Affinity})", nameof(state));
            }

            if (state.Bench == null)
            {
                throw new ArgumentException("대기석의 칸이 없다", nameof(state));
            }

            var rolled = state.RollCount > 0;
            for (var i = 0; i < HandRules.DiceCount; i++)
            {
                if (rolled)
                {
                    _faces[i] = new DieFace(state.FacePips[i], state.FaceAffinities[i]);
                    _held[i] = state.Held[i];
                }
                else if (state.FacePips[i] != 0 || state.FaceAffinities[i] != default || state.Held[i])
                {
                    throw new ArgumentException($"굴리기 전인데 {i}번 주사위에 면이나 남긴 표시가 남아 있다", nameof(state));
                }
            }

            if (rolled && !AffinityRules.IsMostCommon(_faces, state.Affinity))
            {
                throw new ArgumentException($"정해진 계열({state.Affinity})이 가장 많은 문양이 아니다", nameof(state));
            }

            if (!rolled && state.Affinity != default)
            {
                throw new ArgumentException("굴리기 전인데 정해진 계열이 남아 있다", nameof(state));
            }

            Placement.Load(state.Spots);
            Bench = new Bench(state.Bench);
            Snacks = state.Snacks;
            DrawCount = state.DrawCount;
            RollCount = state.RollCount;
            if (rolled)
            {
                UpdatePreview(state.Affinity);
            }
        }

        /// [2026-12-09 생성] 하한 이상인지 본다
        private static void RequireAtLeast(int value, int min, string name)
        {
            if (value < min)
            {
                throw new ArgumentException($"{name}은 {min} 이상이어야 한다 (값 {value})", name);
            }
        }

        /// [2026-12-09 생성] 주사위 수만큼 있는지 본다
        private static void RequireDiceCount(int? length, string name)
        {
            if (length != HandRules.DiceCount)
            {
                throw new ArgumentException($"{name}은 {HandRules.DiceCount}개여야 한다 (값 {length?.ToString() ?? "없음"})", name);
            }
        }
    }
}
