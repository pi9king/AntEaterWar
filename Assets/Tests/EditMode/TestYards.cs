using AntEaterWar.Yard;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 테스트가 쓰는 길 시안. 좌표는 규칙 검증용 임의 값이다 (개발규칙 6절 '수치')
    public static class TestYards
    {
        /// [2026-12-10 생성] 가로로 곧은 길 (100, 500) → (1800, 500)과 그 위쪽의 자리 넷. 0번과 1번은 열려 있고 2번과 3번은 잠겨 있다
        public static YardConfig Line()
        {
            return new YardConfig
            {
                Id = "yard_test_line",
                Corners = new[] { new BoardPoint(100, 500), new BoardPoint(1800, 500) },
                CornerRadius = 0,
                PathWidth = 110,
                SpotDiameter = 140,
                Spots = new[]
                {
                    new YardSpot { Position = new BoardPoint(300, 300), OpenAtStart = true },
                    new YardSpot { Position = new BoardPoint(500, 300), OpenAtStart = true },
                    new YardSpot { Position = new BoardPoint(700, 300), OpenAtStart = false },
                    new YardSpot { Position = new BoardPoint(900, 300), OpenAtStart = false },
                },
            };
        }
    }
}
