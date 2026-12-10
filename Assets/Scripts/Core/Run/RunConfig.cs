using System;
using AntEaterWar.Combat;
using AntEaterWar.Dice;

namespace AntEaterWar.Run
{
    /// [2026-12-09 생성] 판 하나의 수치. 값은 에셋이 채운다 (개발규칙 6절)
    [Serializable]
    public sealed class RunConfig
    {
        /// [2026-12-09 생성] 판을 시작할 때 가진 간식 (기획서 D-109)
        public int StartingSnacks;

        /// [2026-12-09 생성] 첫 뽑기 값 (기획서 D-142)
        public int DrawBaseCost;

        /// [2026-12-09 생성] 뽑을 때마다 뽑기 값에 더하는 값 (기획서 D-82, D-142)
        public int DrawCostStep;

        /// [2026-12-09 생성] 굴림의 수치
        public RollConfig Roll;

        /// [2026-12-09 생성] 별 등급의 구간
        public StarConfig Stars;

        /// [2026-12-10 생성] 판을 시작할 때 집의 체력 (기획서 3절 '패배 규칙', 5절 '전투 수치')
        public int HouseHealth;

        /// [2026-12-10 생성] 전투의 수치
        public CombatConfig Combat;

        /// [2026-12-10 생성] 웨이브의 수치
        public WaveConfig Waves;

        /// [2026-12-09 생성, 2026-12-10 변경] 음수인 간식·뽑기 값, 1보다 작은 집의 체력, 빠지거나 잘못된 굴림·별·전투·웨이브 설정을 ArgumentException으로 거절한다
        public void Validate()
        {
            RequireNotNegative(StartingSnacks, nameof(StartingSnacks));
            RequireNotNegative(DrawBaseCost, nameof(DrawBaseCost));
            RequireNotNegative(DrawCostStep, nameof(DrawCostStep));
            if (Roll == null)
            {
                throw new ArgumentException("굴림 설정이 없다", nameof(Roll));
            }

            Roll.Validate();
            if (Stars == null)
            {
                throw new ArgumentException("별 등급 설정이 없다", nameof(Stars));
            }

            Stars.Validate();
            Require.AtLeast(HouseHealth, 1, nameof(HouseHealth));
            if (Combat == null)
            {
                throw new ArgumentException("전투 설정이 없다", nameof(Combat));
            }

            Combat.Validate();
            if (Waves == null)
            {
                throw new ArgumentException("웨이브 설정이 없다", nameof(Waves));
            }

            Waves.Validate();
        }

        /// [2026-12-09 생성] 0 이상인지 본다
        private static void RequireNotNegative(int value, string name)
        {
            if (value < 0)
            {
                throw new ArgumentException($"{name}은 0 이상이어야 한다 (값 {value})", name);
            }
        }
    }
}
