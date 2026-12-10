using System;
using AntEaterWar.Dice;

namespace AntEaterWar.Combat
{
    /// [2026-12-10 생성] 전투의 수치. 계산 간격, 피해의 배율, 직선의 굵기, 족보 11종과 개미 크기 3종의 능력치다. 값은 수치 에셋이 채운다 (기획서 5절 '전투 수치', 작업계획 2단계 '모델이 잡은 것', 개발규칙 6절)
    [Serializable]
    public sealed class CombatConfig
    {
        /// [2026-12-10 생성] 한 번 계산하는 간격(초) (작업계획 2단계 '모델이 잡은 것'의 '전투의 시간')
        public double StepSeconds;

        /// [2026-12-10 생성] 별 1개, 2개, 3개의 배율. 별 등급이 없는 족보는 1이다
        public double[] StarMultipliers;

        /// [2026-12-10 생성] 계열(핥기, 할퀴기, 박치기)의 공격력 보정 (D-123)
        public double[] AffinityPower;

        /// [2026-12-10 생성] 강한 상대에게 곱하는 상성 배율 (D-44)
        public double StrongMultiplier;

        /// [2026-12-10 생성] 약한 상대에게 곱하는 상성 배율 (D-44)
        public double WeakMultiplier;

        /// [2026-12-10 생성] 직선 공격의 굵기 (D-112)
        public double LineWidth;

        /// [2026-12-10 생성] 족보마다 하나씩인 능력치
        public HandStats[] Hands;

        /// [2026-12-10 생성] 개미 크기마다 하나씩인 능력치
        public AntStats[] Ants;

        /// [2026-12-10 생성] 족보의 능력치. 없으면 거절한다
        public HandStats StatsOf(Hand hand)
        {
            if (Hands != null)
            {
                foreach (var stats in Hands)
                {
                    if (stats != null && stats.Hand == hand)
                    {
                        return stats;
                    }
                }
            }

            throw new ArgumentException($"{hand}의 능력치가 없다", nameof(hand));
        }

        /// [2026-12-10 생성] 개미 크기의 능력치. 없으면 거절한다
        public AntStats AntOf(AntSize size)
        {
            if (Ants != null)
            {
                foreach (var stats in Ants)
                {
                    if (stats != null && stats.Size == size)
                    {
                        return stats;
                    }
                }
            }

            throw new ArgumentException($"{size} 개미의 능력치가 없다", nameof(size));
        }

        /// [2026-12-10 생성] 초를 계산 횟수로 바꾼다. 계산 간격으로 나눠 반올림하고 0.5는 올린다
        public int StepsOf(double seconds)
        {
            return (int)Math.Round(seconds / StepSeconds, MidpointRounding.AwayFromZero);
        }

        /// [2026-12-10 생성] 0 이하이거나 유한하지 않은 계산 간격, 개수가 다르거나 0 이하인 별 배율·계열 보정, 음수인 상성 배율·직선 굵기, 족보나 크기마다 하나씩이 아닌 능력치, 범위 밖의 능력치를 ArgumentException으로 거절한다
        public void Validate()
        {
            Require.Positive(StepSeconds, nameof(StepSeconds));
            RequirePositives(StarMultipliers, StarRules.MaxStars, nameof(StarMultipliers));
            RequirePositives(AffinityPower, AffinityRules.AffinityCount, nameof(AffinityPower));
            Require.NotNegative(StrongMultiplier, nameof(StrongMultiplier));
            Require.NotNegative(WeakMultiplier, nameof(WeakMultiplier));
            Require.NotNegative(LineWidth, nameof(LineWidth));
            if (Hands == null)
            {
                throw new ArgumentException("족보의 능력치 목록이 없다", nameof(Hands));
            }

            for (var i = 0; i < Hands.Length; i++)
            {
                var stats = Hands[i];
                if (stats == null || !Enum.IsDefined(typeof(Hand), stats.Hand))
                {
                    throw new ArgumentException($"{i}번 족보의 능력치가 비었거나 정의되지 않은 족보다", nameof(Hands));
                }

                for (var j = 0; j < i; j++)
                {
                    if (Hands[j].Hand == stats.Hand)
                    {
                        throw new ArgumentException($"{stats.Hand}의 능력치가 {j}번과 {i}번에 겹쳤다", nameof(Hands));
                    }
                }

                ValidateHand(stats);
            }

            foreach (Hand hand in Enum.GetValues(typeof(Hand)))
            {
                StatsOf(hand);
            }

            if (Ants == null)
            {
                throw new ArgumentException("개미의 능력치 목록이 없다", nameof(Ants));
            }

            for (var i = 0; i < Ants.Length; i++)
            {
                var stats = Ants[i];
                if (stats == null || !Enum.IsDefined(typeof(AntSize), stats.Size))
                {
                    throw new ArgumentException($"{i}번 개미의 능력치가 비었거나 정의되지 않은 크기다", nameof(Ants));
                }

                for (var j = 0; j < i; j++)
                {
                    if (Ants[j].Size == stats.Size)
                    {
                        throw new ArgumentException($"{stats.Size} 개미의 능력치가 {j}번과 {i}번에 겹쳤다", nameof(Ants));
                    }
                }

                ValidateAnt(stats);
            }

            foreach (AntSize size in Enum.GetValues(typeof(AntSize)))
            {
                AntOf(size);
            }
        }

        /// [2026-12-10 생성] 족보의 공격 모양이 쓰는 값만 본다. 사거리는 모두 0보다 크다. 범위 공격은 초당 피해와 감속 비율, 나머지는 공격력·연달아 치는 횟수·계산 한 번 이상의 공격 주기를 보고, 치기는 대상 수와 받는 피해 증가, 직선은 사거리 이상의 길이·꿰뚫는 수·감속, 연쇄는 거리·비율·방어력 깎기·마릿수를 본다
        private void ValidateHand(HandStats stats)
        {
            var name = stats.Hand.ToString();
            Require.Positive(stats.Range, $"{name}.{nameof(HandStats.Range)}");
            Require.Positive(stats.Damage, $"{name}.{nameof(HandStats.Damage)}");
            var shape = HandAttacks.ShapeOf(stats.Hand);
            if (shape == AttackShape.Area)
            {
                Require.Fraction(stats.SlowRatio, $"{name}.{nameof(HandStats.SlowRatio)}");
                return;
            }

            Require.AtLeast(stats.Hits, 1, $"{name}.{nameof(HandStats.Hits)}");
            RequireDuration(stats.Period, true, $"{name}.{nameof(HandStats.Period)}");
            switch (shape)
            {
                case AttackShape.Strike:
                    Require.AtLeast(stats.Targets, 1, $"{name}.{nameof(HandStats.Targets)}");
                    Require.NotNegative(stats.VulnerabilityRatio, $"{name}.{nameof(HandStats.VulnerabilityRatio)}");
                    RequireDuration(stats.VulnerabilitySeconds, false, $"{name}.{nameof(HandStats.VulnerabilitySeconds)}");
                    break;
                case AttackShape.Line:
                    Require.Positive(stats.LineLength, $"{name}.{nameof(HandStats.LineLength)}");
                    if (stats.LineLength < stats.Range)
                    {
                        throw new ArgumentException($"{name}의 직선 길이({stats.LineLength})가 사거리({stats.Range})보다 짧다", nameof(Hands));
                    }

                    Require.AtLeast(stats.Pierce, 0, $"{name}.{nameof(HandStats.Pierce)}");
                    Require.Fraction(stats.SlowRatio, $"{name}.{nameof(HandStats.SlowRatio)}");
                    RequireDuration(stats.SlowSeconds, false, $"{name}.{nameof(HandStats.SlowSeconds)}");
                    break;
                case AttackShape.Chain:
                    Require.Positive(stats.ChainRange, $"{name}.{nameof(HandStats.ChainRange)}");
                    Require.NotNegative(stats.ChainDamageRatio, $"{name}.{nameof(HandStats.ChainDamageRatio)}");
                    Require.NotNegative(stats.ChainArmorCut, $"{name}.{nameof(HandStats.ChainArmorCut)}");
                    if (stats.ChainArmorCut > 1)
                    {
                        throw new ArgumentException($"{name}의 방어력 깎기({stats.ChainArmorCut})는 1 이하여야 한다", nameof(Hands));
                    }

                    Require.AtLeast(stats.ChainJumps, 0, $"{name}.{nameof(HandStats.ChainJumps)}");
                    break;
            }
        }

        /// [2026-12-10 생성] 개미의 체력·속도는 0보다 크고, 방어력은 0 이상 1 미만, 간식·깎는 체력·판정 반지름은 0 이상, 웨이브 점수는 1 이상이다
        private static void ValidateAnt(AntStats stats)
        {
            var name = stats.Size.ToString();
            Require.Positive(stats.Health, $"{name}.{nameof(AntStats.Health)}");
            Require.Positive(stats.Speed, $"{name}.{nameof(AntStats.Speed)}");
            Require.Fraction(stats.Armor, $"{name}.{nameof(AntStats.Armor)}");
            Require.AtLeast(stats.Snacks, 0, $"{name}.{nameof(AntStats.Snacks)}");
            Require.AtLeast(stats.HouseDamage, 0, $"{name}.{nameof(AntStats.HouseDamage)}");
            Require.AtLeast(stats.WaveScore, 1, $"{name}.{nameof(AntStats.WaveScore)}");
            Require.NotNegative(stats.HitRadius, $"{name}.{nameof(AntStats.HitRadius)}");
        }

        /// [2026-12-10 생성] 시간이 0 이상이고, 0보다 크면 계산 한 번 이상인지 본다. required면 0도 거절한다
        private void RequireDuration(double seconds, bool required, string name)
        {
            Require.NotNegative(seconds, name);
            if ((required || seconds > 0) && StepsOf(seconds) < 1)
            {
                throw new ArgumentException($"{name}({seconds}초)이 계산 간격({StepSeconds}초)으로 한 번도 되지 않는다", name);
            }
        }

        /// [2026-12-10 생성] 정해진 개수의 0보다 큰 수인지 본다
        private static void RequirePositives(double[] values, int count, string name)
        {
            if (values == null || values.Length != count)
            {
                throw new ArgumentException($"{name}은 {count}개여야 한다 (값 {values?.Length.ToString() ?? "없음"})", name);
            }

            for (var i = 0; i < count; i++)
            {
                Require.Positive(values[i], $"{name}[{i}]");
            }
        }
    }
}
