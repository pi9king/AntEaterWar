using AntEaterWar.Dice;
using AntEaterWar.Run;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 테스트가 쓰는 판의 설정. 수치는 규칙 검증용 임의 값이다 (개발규칙 6절 '수치')
    public static class TestRuns
    {
        /// [2026-12-10 생성] 시작 간식(주지 않으면 100), 뽑기 값 7과 +3, 최대 굴림 3, 가중치 모두 1, 원 페어에만 별 구간(17, 20)이 있는 설정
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
            };
        }
    }
}
