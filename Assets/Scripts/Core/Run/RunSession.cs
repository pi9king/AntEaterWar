using System;
using System.Collections.Generic;
using AntEaterWar.Anteaters;
using AntEaterWar.Dice;

namespace AntEaterWar.Run
{
    /// [2026-12-09 생성] 판 하나의 뽑기 진행. 간식, 뽑기 값, 굴림, 남기기, 확정, 대기석을 맡는다. 결과를 먼저 정하고 이벤트를 낸다 (기획서 3절 '뽑기 한 번의 순서', 개발규칙 6절 '저장 시점')
    public sealed class RunSession
    {
        private readonly RunConfig _config;
        private readonly IRandom _random;
        private readonly DieFace[] _faces = new DieFace[HandRules.DiceCount];
        private readonly bool[] _held = new bool[HandRules.DiceCount];
        private readonly IReadOnlyList<DieFace> _facesView;
        private readonly IReadOnlyList<bool> _heldView;

        /// [2026-12-09 생성] 판을 시작한다. 간식은 시작 간식, 뽑은 횟수 0, 굴리지 않은 상태다(D-109). 설정이 잘못되면 거절한다
        public RunSession(RunConfig config, IRandom random)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            config.Validate();
            _facesView = Array.AsReadOnly(_faces);
            _heldView = Array.AsReadOnly(_held);
            Snacks = config.StartingSnacks;
            Bench = new Bench();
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
        public Bench Bench { get; }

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

        /// [2026-12-09 생성] 남기지 않은 주사위를 굴리고 미리보기를 정한다. 처음 굴릴 때 뽑기 값을 내고 뽑은 횟수를 늘린다. 굴릴 수 없으면 예외다
        public void Roll()
        {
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
            var hand = HandRules.Evaluate(_faces);
            var stars = StarRules.Stars(_config.Stars, hand, StarRules.PipSum(_faces));
            Preview = new DrawOutcome(hand, BasicAnteaters.IdOf(hand), affinity, stars);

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
    }
}
