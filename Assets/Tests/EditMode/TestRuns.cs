using System;
using AntEaterWar.Combat;
using AntEaterWar.Dice;
using AntEaterWar.Run;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 테스트가 쓰는 판의 설정. 수치는 규칙 검증용 임의 값이다. 이진수로 딱 떨어지는 값을 골라 셈이 어긋나지 않게 했다 (개발규칙 6절 '수치')
    public static class TestRuns
    {
        /// [2026-12-10 생성, 2026-12-10 변경] 시작 간식(주지 않으면 100), 뽑기 값 7과 +3, 최대 굴림 3, 가중치 모두 1, 원 페어에만 별 구간(17, 20)이 있는 설정. 집의 체력은 10이고 전투와 웨이브는 Combat()과 Waves()다
        public static RunConfig Config(int startingSnacks = 100)
        {
            return new RunConfig
            {
                StartingSnacks = startingSnacks,
                DrawBaseCost = 7,
                DrawCostStep = 3,
                Roll = new RollConfig
                {
                    MaxRolls = 3,
                    PipWeights = new[] { 1, 1, 1, 1, 1, 1 },
                    AffinityWeights = new[] { 1, 1, 1 },
                },
                Stars = new StarConfig
                {
                    Bands = new[] { new StarBand { Hand = Hand.OnePair, TwoStarsFrom = 17, ThreeStarsFrom = 20 } },
                },
                HouseHealth = 10,
                Combat = Combat(),
                Waves = Waves(),
            };
        }

        /// [2026-12-10 생성] 계산 간격 0.25초, 별 배율 1·2·3, 계열 보정 1·1·0.5, 상성 2와 0.5, 직선 굵기 40. 족보는 모두 공격력 10, 1번, 1마리, 주기 1초, 사거리 300, 직선 600이고, 투 페어 2번, 트리플 3마리에 3번, 풀 하우스 5마리에 5번, 스몰 스트레이트 3마리까지, 플러시 초당 8과 감속 0.5, 포 다이스 받는 피해 0.5를 2초, 파이브 다이스 연쇄 거리 150·절반·방어력 0.5 깎기·3마리, 스트레이트 플러시 감속 0.5를 2초다. 개미는 소형(체력 10, 속도 100, 방어력 0, 간식 1, 집 1, 점수 1, 반지름 10), 중형(40, 50, 0.5, 3, 2, 3, 20), 대형(100, 25, 0.75, 10, 5, 10, 30)이다
        public static CombatConfig Combat()
        {
            var hands = new HandStats[BasicHandCount];
            foreach (Hand hand in Enum.GetValues(typeof(Hand)))
            {
                hands[(int)hand] = new HandStats { Hand = hand, Damage = 10, Hits = 1, Targets = 1, Period = 1, Range = 300, LineLength = 600 };
            }

            hands[(int)Hand.TwoPair].Hits = 2;
            hands[(int)Hand.Triple].Hits = 3;
            hands[(int)Hand.Triple].Targets = 3;
            hands[(int)Hand.FullHouse].Hits = 5;
            hands[(int)Hand.FullHouse].Targets = 5;
            hands[(int)Hand.SmallStraight].Pierce = 3;
            hands[(int)Hand.Flush].Damage = 8;
            hands[(int)Hand.Flush].SlowRatio = 0.5;
            hands[(int)Hand.FourDice].VulnerabilityRatio = 0.5;
            hands[(int)Hand.FourDice].VulnerabilitySeconds = 2;
            hands[(int)Hand.FiveDice].ChainRange = 150;
            hands[(int)Hand.FiveDice].ChainDamageRatio = 0.5;
            hands[(int)Hand.FiveDice].ChainArmorCut = 0.5;
            hands[(int)Hand.FiveDice].ChainJumps = 3;
            hands[(int)Hand.StraightFlush].SlowRatio = 0.5;
            hands[(int)Hand.StraightFlush].SlowSeconds = 2;
            return new CombatConfig
            {
                StepSeconds = 0.25,
                StarMultipliers = new[] { 1.0, 2.0, 3.0 },
                AffinityPower = new[] { 1.0, 1.0, 0.5 },
                StrongMultiplier = 2,
                WeakMultiplier = 0.5,
                LineWidth = 40,
                Hands = hands,
                Ants = new[]
                {
                    new AntStats { Size = AntSize.Small, Health = 10, Speed = 100, Armor = 0, Snacks = 1, HouseDamage = 1, WaveScore = 1, HitRadius = 10 },
                    new AntStats { Size = AntSize.Medium, Health = 40, Speed = 50, Armor = 0.5, Snacks = 3, HouseDamage = 2, WaveScore = 3, HitRadius = 20 },
                    new AntStats { Size = AntSize.Large, Health = 100, Speed = 25, Armor = 0.75, Snacks = 10, HouseDamage = 5, WaveScore = 10, HitRadius = 30 },
                },
            };
        }

        /// [2026-12-10 생성] 점수 2 + 1 × 웨이브, 웨이브 1은 소형만, 그 뒤로는 중형만과 대형만이 번갈아 돈다. 체력은 웨이브마다 2배, 2초에 걸쳐 나오고 동시 상한은 80이다
        public static WaveConfig Waves()
        {
            return new WaveConfig
            {
                ScoreBase = 2,
                ScorePerWave = 1,
                Opening = new[] { new WaveMix { Small = 100 } },
                Cycle = new[] { new WaveMix { Medium = 100 }, new WaveMix { Large = 100 } },
                HealthGrowth = 2,
                SpawnSeconds = 2,
                MaxAntsOnField = 80,
            };
        }

        private const int BasicHandCount = 11;
    }
}
