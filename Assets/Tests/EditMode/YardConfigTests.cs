using System;
using AntEaterWar.Yard;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 길 시안의 설정. 길가의 자리(판 좌표, 처음 열림 여부)는 길이나 다른 자리와 겹치지 않아야 하고, 잘못된 값은 거절한다 (기획서 D-30, D-151, 작업계획 2단계 '길 시안')
    public sealed class YardConfigTests
    {
        /// [2026-12-10 생성] 가로로 곧은 길(y 500, 너비 110)과 지름 140의 자리 셋. 첫 자리는 길에, 둘째 자리는 첫 자리에 딱 닿는다
        private static YardConfig Config()
        {
            return new YardConfig
            {
                Id = "yard_test",
                Corners = new[] { new BoardPoint(100, 500), new BoardPoint(1800, 500) },
                CornerRadius = 0,
                PathWidth = 110,
                SpotDiameter = 140,
                Spots = new[]
                {
                    new YardSpot { Position = new BoardPoint(300, 375), OpenAtStart = true },
                    new YardSpot { Position = new BoardPoint(440, 375), OpenAtStart = false },
                    new YardSpot { Position = new BoardPoint(300, 700), OpenAtStart = true },
                },
            };
        }

        /// [2026-12-10 생성] 자리가 길과 다른 자리에 닿기만 하고 겹치지 않으면 받는다
        [Test]
        public void ShouldAcceptSpotsTouchingPathAndEachOther()
        {
            Assert.DoesNotThrow(() => Config().Validate());
        }

        /// [2026-12-10 생성] 자리가 길과 겹치면(자리의 가운데가 길의 가운데 선에서 길 너비의 절반 + 자리 반지름보다 가까우면) 거절한다. 둥근 모서리 둘레도 본다
        [Test]
        public void ShouldRejectSpotOverlappingPath()
        {
            var straight = Config();
            straight.Spots[0].Position = new BoardPoint(300, 376);
            Assert.Throws<ArgumentException>(() => straight.Validate());

            var corner = Config();
            corner.Corners = new[] { new BoardPoint(100, 500), new BoardPoint(1000, 500), new BoardPoint(1000, 900) };
            corner.CornerRadius = 200;
            corner.Spots = new[] { new YardSpot { Position = new BoardPoint(871, 629), OpenAtStart = true } };
            Assert.Throws<ArgumentException>(() => corner.Validate());
        }

        /// [2026-12-10 생성] 두 자리가 겹치면(가운데끼리 지름보다 가까우면) 거절한다
        [Test]
        public void ShouldRejectSpotsOverlappingEachOther()
        {
            var config = Config();
            config.Spots[1].Position = new BoardPoint(439, 375);

            Assert.Throws<ArgumentException>(() => config.Validate());
        }

        /// [2026-12-10 생성] 빈 ID, 잘못된 길, 0 이하이거나 수가 아닌 너비와 지름, 빠진 자리 목록, 수가 아닌 자리를 거절한다
        [Test]
        public void ShouldRejectInvalidYardValues()
        {
            AssertRejected(c => c.Id = null);
            AssertRejected(c => c.Id = "");
            AssertRejected(c => c.Corners = null);
            AssertRejected(c => c.Corners = new[] { new BoardPoint(100, 500) });
            AssertRejected(c => c.CornerRadius = -1);
            AssertRejected(c => c.PathWidth = 0);
            AssertRejected(c => c.PathWidth = double.NaN);
            AssertRejected(c => c.SpotDiameter = 0);
            AssertRejected(c => c.SpotDiameter = double.PositiveInfinity);
            AssertRejected(c => c.Spots = null);
            AssertRejected(c => c.Spots[2].Position = new BoardPoint(double.NaN, 700));
        }

        private static void AssertRejected(Action<YardConfig> breakConfig)
        {
            var config = Config();
            breakConfig(config);
            Assert.Throws<ArgumentException>(() => config.Validate());
        }
    }
}
