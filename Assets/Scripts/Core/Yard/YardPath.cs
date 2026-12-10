using System;
using System.Collections.Generic;

namespace AntEaterWar.Yard
{
    /// [2026-12-10 생성] 마당의 길. 개미굴에서 현관문까지 꼭짓점을 차례로 잇고 모서리를 반지름만큼 둥글린 선이다. 곧은 토막과 호 토막이 이어진다. 만든 뒤에는 바뀌지 않는다 (기획서 D-30, D-58, D-118)
    public sealed class YardPath
    {
        private const double Epsilon = 1e-9;

        private readonly Piece[] _pieces;

        /// [2026-12-10 생성] 꼭짓점과 모서리 반지름으로 길을 만든다. 꼭짓점이 둘보다 적거나, 유한하지 않거나, 같은 꼭짓점이 이어지거나, 되돌아가거나, 반지름이 음수·유한하지 않거나, 한 변의 양 끝 모서리가 그 변보다 길게 둥글리면 ArgumentException으로 거절한다
        public YardPath(IReadOnlyList<BoardPoint> corners, double cornerRadius)
        {
            if (corners == null || corners.Count < 2)
            {
                throw new ArgumentException($"길의 꼭짓점은 2개 이상이어야 한다 (값 {corners?.Count.ToString() ?? "없음"})", nameof(corners));
            }

            if (double.IsNaN(cornerRadius) || double.IsInfinity(cornerRadius) || cornerRadius < 0)
            {
                throw new ArgumentException($"모서리 반지름은 0 이상의 수여야 한다 (값 {cornerRadius})", nameof(cornerRadius));
            }

            var edges = corners.Count - 1;
            var directions = new BoardPoint[edges];
            var lengths = new double[edges];
            for (var i = 0; i < edges; i++)
            {
                if (!corners[i].IsFinite || !corners[i + 1].IsFinite)
                {
                    throw new ArgumentException($"{i}번이나 {i + 1}번 꼭짓점이 유한한 수가 아니다", nameof(corners));
                }

                lengths[i] = corners[i].DistanceTo(corners[i + 1]);
                if (lengths[i] <= Epsilon)
                {
                    throw new ArgumentException($"{i}번과 {i + 1}번 꼭짓점이 같은 자리다", nameof(corners));
                }

                directions[i] = new BoardPoint((corners[i + 1].X - corners[i].X) / lengths[i], (corners[i + 1].Y - corners[i].Y) / lengths[i]);
            }

            var turns = new double[corners.Count];
            var tangents = new double[corners.Count];
            for (var i = 1; i < corners.Count - 1; i++)
            {
                var d1 = directions[i - 1];
                var d2 = directions[i];
                turns[i] = Math.Atan2(Math.Abs(Cross(d1, d2)), Dot(d1, d2));
                if (turns[i] >= Math.PI - Epsilon)
                {
                    throw new ArgumentException($"{i}번 꼭짓점에서 길이 되돌아간다", nameof(corners));
                }

                tangents[i] = cornerRadius * Math.Tan(turns[i] / 2);
            }

            for (var i = 0; i < edges; i++)
            {
                if (tangents[i] + tangents[i + 1] > lengths[i] + Epsilon)
                {
                    throw new ArgumentException($"모서리 반지름({cornerRadius})이 {i}번 변(길이 {lengths[i]})에 비해 크다", nameof(cornerRadius));
                }
            }

            var pieces = new List<Piece>();
            var start = corners[0];
            var walked = 0.0;
            for (var i = 1; i < corners.Count; i++)
            {
                var d1 = directions[i - 1];
                var tangentPoint = new BoardPoint(corners[i].X - d1.X * tangents[i], corners[i].Y - d1.Y * tangents[i]);
                walked = AddLine(pieces, start, tangentPoint, d1, walked);
                start = tangentPoint;
                if (i == corners.Count - 1 || turns[i] <= Epsilon || cornerRadius <= 0)
                {
                    continue;
                }

                var d2 = directions[i];
                var sign = Cross(d1, d2) > 0 ? 1.0 : -1.0;
                var center = new BoardPoint(tangentPoint.X - d1.Y * sign * cornerRadius, tangentPoint.Y + d1.X * sign * cornerRadius);
                var arc = Piece.Arc(tangentPoint, d1, center, cornerRadius, sign, turns[i], walked);
                pieces.Add(arc);
                walked += arc.Length;
                start = new BoardPoint(corners[i].X + d2.X * tangents[i], corners[i].Y + d2.Y * tangents[i]);
            }

            _pieces = pieces.ToArray();
            Length = walked;
        }

        /// [2026-12-10 생성] 길의 전체 길이(판 좌표의 px)
        public double Length { get; }

        /// [2026-12-10 생성] 개미굴에서 걸은 거리의 자리와 진행 방향. 0이면 첫 꼭짓점, 길이면 마지막 꼭짓점이다. 0~길이 밖이나 수가 아닌 거리는 거절한다
        public PathPose Locate(double distance)
        {
            if (double.IsNaN(distance) || distance < 0 || distance > Length)
            {
                throw new ArgumentOutOfRangeException(nameof(distance), distance, $"걸은 거리는 0~{Length}이어야 한다");
            }

            for (var i = 0; i < _pieces.Length - 1; i++)
            {
                if (distance <= _pieces[i].Start + _pieces[i].Length)
                {
                    return _pieces[i].Locate(distance - _pieces[i].Start);
                }
            }

            var last = _pieces[_pieces.Length - 1];
            return last.Locate(Math.Min(distance - last.Start, last.Length));
        }

        /// [2026-12-10 생성] 한 점에서 길의 가운데 선까지 가장 가까운 거리. 길의 너비는 따지지 않는다
        public double DistanceTo(BoardPoint point)
        {
            var nearest = double.MaxValue;
            foreach (var piece in _pieces)
            {
                nearest = Math.Min(nearest, piece.DistanceTo(point));
            }

            return nearest;
        }

        /// [2026-12-10 생성] 길이가 있으면 곧은 토막을 더하고 걸은 거리를 돌려준다
        private static double AddLine(List<Piece> pieces, BoardPoint from, BoardPoint to, BoardPoint direction, double walked)
        {
            var length = from.DistanceTo(to);
            if (length <= Epsilon)
            {
                return walked;
            }

            pieces.Add(Piece.Line(from, direction, length, walked));
            return walked + length;
        }

        /// [2026-12-10 생성] 두 벡터의 외적(z 성분)
        private static double Cross(BoardPoint a, BoardPoint b)
        {
            return a.X * b.Y - a.Y * b.X;
        }

        /// [2026-12-10 생성] 두 벡터의 내적
        private static double Dot(BoardPoint a, BoardPoint b)
        {
            return a.X * b.X + a.Y * b.Y;
        }

        /// [2026-12-10 생성] 벡터를 각도만큼 돌린다(판 좌표에서 양의 각도는 x에서 y 쪽으로 돈다)
        private static BoardPoint Rotate(BoardPoint v, double angle)
        {
            var cos = Math.Cos(angle);
            var sin = Math.Sin(angle);
            return new BoardPoint(v.X * cos - v.Y * sin, v.X * sin + v.Y * cos);
        }

        /// [2026-12-10 생성] 길의 토막 하나. 곧은 토막이거나 둥근 모서리의 호다
        private readonly struct Piece
        {
            private readonly bool _isArc;
            private readonly BoardPoint _from;
            private readonly BoardPoint _direction;
            private readonly BoardPoint _center;
            private readonly double _radius;
            private readonly double _sign;
            private readonly double _sweep;

            private Piece(bool isArc, BoardPoint from, BoardPoint direction, BoardPoint center, double radius, double sign, double sweep, double length, double start)
            {
                _isArc = isArc;
                _from = from;
                _direction = direction;
                _center = center;
                _radius = radius;
                _sign = sign;
                _sweep = sweep;
                Length = length;
                Start = start;
            }

            /// [2026-12-10 생성] 토막의 길이
            public double Length { get; }

            /// [2026-12-10 생성] 토막이 시작하는 걸은 거리
            public double Start { get; }

            /// [2026-12-10 생성] 곧은 토막
            public static Piece Line(BoardPoint from, BoardPoint direction, double length, double start)
            {
                return new Piece(false, from, direction, default, 0, 0, 0, length, start);
            }

            /// [2026-12-10 생성] 호 토막. sign이 양수면 판 좌표의 양의 각도로 돈다
            public static Piece Arc(BoardPoint from, BoardPoint direction, BoardPoint center, double radius, double sign, double sweep, double start)
            {
                return new Piece(true, from, direction, center, radius, sign, sweep, radius * sweep, start);
            }

            /// [2026-12-10 생성] 토막 안에서 걸은 거리의 자리와 방향
            public PathPose Locate(double local)
            {
                if (!_isArc)
                {
                    return new PathPose(new BoardPoint(_from.X + _direction.X * local, _from.Y + _direction.Y * local), _direction);
                }

                var angle = _sign * local / _radius;
                var offset = Rotate(new BoardPoint(_from.X - _center.X, _from.Y - _center.Y), angle);
                return new PathPose(new BoardPoint(_center.X + offset.X, _center.Y + offset.Y), Rotate(_direction, angle));
            }

            /// [2026-12-10 생성] 한 점에서 토막까지 가장 가까운 거리
            public double DistanceTo(BoardPoint point)
            {
                if (!_isArc)
                {
                    var along = Math.Max(0, Math.Min(Length, (point.X - _from.X) * _direction.X + (point.Y - _from.Y) * _direction.Y));
                    return point.DistanceTo(new BoardPoint(_from.X + _direction.X * along, _from.Y + _direction.Y * along));
                }

                var start = new BoardPoint(_from.X - _center.X, _from.Y - _center.Y);
                var toPoint = new BoardPoint(point.X - _center.X, point.Y - _center.Y);
                var turned = Math.Atan2(Cross(start, toPoint), Dot(start, toPoint)) * _sign;
                if (turned < 0)
                {
                    turned += 2 * Math.PI;
                }

                if (turned <= _sweep)
                {
                    return Math.Abs(point.DistanceTo(_center) - _radius);
                }

                return Math.Min(point.DistanceTo(_from), point.DistanceTo(Locate(Length).Position));
            }
        }
    }
}
