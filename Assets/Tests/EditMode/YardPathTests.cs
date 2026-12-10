using System;
using AntEaterWar.Yard;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 마당의 길. 꼭짓점과 모서리 반지름으로 만든 길의 길이, 걸은 거리로 구한 자리와 방향, 처음과 끝, 둥근 모서리, 잘못된 길의 거절 (작업계획 2단계 '테스트', 기획서 D-30, D-118)
    public sealed class YardPathTests
    {
        private const double Tolerance = 1e-9;

        private static BoardPoint P(double x, double y)
        {
            return new BoardPoint(x, y);
        }

        private static YardPath Path(double radius, params BoardPoint[] corners)
        {
            return new YardPath(corners, radius);
        }

        private static void AssertPoint(BoardPoint actual, double x, double y, string label)
        {
            Assert.That(actual.X, Is.EqualTo(x).Within(Tolerance), $"{label} x");
            Assert.That(actual.Y, Is.EqualTo(y).Within(Tolerance), $"{label} y");
        }

        private static void AssertPose(YardPath path, double distance, double x, double y, double dx, double dy)
        {
            var pose = path.Locate(distance);
            AssertPoint(pose.Position, x, y, $"거리 {distance}의 자리");
            AssertPoint(pose.Direction, dx, dy, $"거리 {distance}의 방향");
        }

        /// [2026-12-10 생성] 모서리 반지름이 0이면 꼭짓점을 곧게 이은 꺾인 선이다. 길이는 변의 합이고, 처음은 첫 꼭짓점, 끝은 마지막 꼭짓점이다
        [Test]
        public void ShouldJoinCornersWithStraightLinesWhenRadiusIsZero()
        {
            var path = Path(0, P(0, 0), P(300, 0), P(300, 400));

            Assert.That(path.Length, Is.EqualTo(700).Within(Tolerance));
            AssertPose(path, 0, 0, 0, 1, 0);
            AssertPose(path, 150, 150, 0, 1, 0);
            AssertPose(path, 500, 300, 200, 0, 1);
            AssertPose(path, 700, 300, 400, 0, 1);
        }

        /// [2026-12-10 생성] 직각 모서리를 반지름만큼 둥글리면 4분의 1 원이 되고, 길이는 2r 대신 원둘레의 4분의 1만큼 든다. 호의 가운데에서 방향은 두 변의 사이다 (판 좌표는 y가 아래로 는다)
        [Test]
        public void ShouldRoundRightAngleCornerWithQuarterArc()
        {
            var path = Path(100, P(0, 0), P(200, 0), P(200, 200));
            var half = Math.Sqrt(0.5);

            Assert.That(path.Length, Is.EqualTo(200 + Math.PI * 50).Within(Tolerance));
            AssertPose(path, 100, 100, 0, 1, 0);
            AssertPose(path, 100 + Math.PI * 25, 100 + 100 * half, 100 - 100 * half, half, half);
            AssertPose(path, 100 + Math.PI * 50, 200, 100, 0, 1);
            AssertPose(path, path.Length, 200, 200, 0, 1);
        }

        /// [2026-12-10 생성] 반대쪽으로 꺾는 모서리도 같은 반지름의 호로 둥글린다
        [Test]
        public void ShouldRoundCornerTurningTheOtherWay()
        {
            var path = Path(100, P(0, 0), P(200, 0), P(200, -200));
            var half = Math.Sqrt(0.5);

            AssertPose(path, 100 + Math.PI * 25, 100 + 100 * half, -100 + 100 * half, half, -half);
            AssertPose(path, path.Length, 200, -200, 0, -1);
        }

        /// [2026-12-10 생성] 두 모서리가 한 변을 다 쓰면 굽이가 반원이 된다(S자 시안의 굽이)
        [Test]
        public void ShouldMakeHalfCircleWhenTwoCornersUseWholeEdge()
        {
            var path = Path(100, P(0, 0), P(300, 0), P(300, 200), P(0, 200));

            Assert.That(path.Length, Is.EqualTo(400 + Math.PI * 100).Within(Tolerance));
            AssertPose(path, 200 + Math.PI * 50, 300, 100, 0, 1);
            AssertPose(path, 200 + Math.PI * 100, 200, 200, -1, 0);
        }

        /// [2026-12-10 생성] 직각이 아닌 모서리는 접하는 점까지의 거리가 r·tan(꺾인 각/2)이고 호의 길이는 r·꺾인 각이다. 일직선 위의 꼭짓점은 둥글릴 것이 없다
        [Test]
        public void ShouldRoundObliqueCornerAndKeepStraightCorner()
        {
            var oblique = Path(50, P(0, 0), P(100, 0), P(200, 100));
            var tangent = 50 * Math.Tan(Math.PI / 8);

            Assert.That(oblique.Length, Is.EqualTo(100 - tangent + 50 * Math.PI / 4 + Math.Sqrt(20000) - tangent).Within(Tolerance));

            var straight = Path(50, P(0, 0), P(100, 0), P(200, 0));
            Assert.That(straight.Length, Is.EqualTo(200).Within(Tolerance));
            AssertPose(straight, 150, 150, 0, 1, 0);
        }

        /// [2026-12-10 생성] 꼭짓점이 둘보다 적거나, 같은 꼭짓점이 이어지거나, 되돌아가거나, 반지름이 음수·수가 아니거나, 모서리의 둥글림이 변에 비해 크면 거절한다
        [Test]
        public void ShouldRejectInvalidPath()
        {
            Assert.Throws<ArgumentException>(() => new YardPath(null, 0));
            Assert.Throws<ArgumentException>(() => Path(0, P(0, 0)));
            Assert.Throws<ArgumentException>(() => Path(0, P(0, 0), P(0, 0), P(100, 0)));
            Assert.Throws<ArgumentException>(() => Path(10, P(0, 0), P(100, 0), P(0, 0)));
            Assert.Throws<ArgumentException>(() => Path(-1, P(0, 0), P(100, 0)));
            Assert.Throws<ArgumentException>(() => Path(double.NaN, P(0, 0), P(100, 0)));
            Assert.Throws<ArgumentException>(() => Path(0, P(0, 0), P(double.PositiveInfinity, 0)));
            Assert.Throws<ArgumentException>(() => Path(150, P(0, 0), P(100, 0), P(100, 300)));
            Assert.Throws<ArgumentException>(() => Path(100, P(0, 0), P(300, 0), P(300, 150), P(0, 150)));
        }

        /// [2026-12-10 생성] 길 밖의 거리(음수, 길이보다 큼, 수가 아님)로 자리를 구하면 거절한다
        [Test]
        public void ShouldRejectDistanceOutsidePath()
        {
            var path = Path(0, P(0, 0), P(100, 0));

            Assert.Throws<ArgumentOutOfRangeException>(() => path.Locate(-0.5));
            Assert.Throws<ArgumentOutOfRangeException>(() => path.Locate(100.5));
            Assert.Throws<ArgumentOutOfRangeException>(() => path.Locate(double.NaN));
        }

        /// [2026-12-10 생성] 한 점에서 길의 가운데 선까지 가장 가까운 거리. 곧은 변, 변의 끝 너머, 둥근 모서리의 안쪽과 바깥쪽을 본다
        [Test]
        public void ShouldMeasureDistanceFromPointToPath()
        {
            var path = Path(100, P(0, 0), P(200, 0), P(200, 200));
            var half = Math.Sqrt(0.5);

            Assert.That(path.DistanceTo(P(50, 30)), Is.EqualTo(30).Within(Tolerance));
            Assert.That(path.DistanceTo(P(-30, 40)), Is.EqualTo(50).Within(Tolerance));
            Assert.That(path.DistanceTo(P(100 + 50 * half, 100 - 50 * half)), Is.EqualTo(50).Within(Tolerance));
            Assert.That(path.DistanceTo(P(100 + 150 * half, 100 - 150 * half)), Is.EqualTo(50).Within(Tolerance));
            Assert.That(path.DistanceTo(P(230, 150)), Is.EqualTo(30).Within(Tolerance));
        }
    }
}
