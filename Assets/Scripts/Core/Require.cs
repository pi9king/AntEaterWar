using System;

namespace AntEaterWar
{
    /// [2026-12-10 생성] 설정의 검증이 함께 쓰는 값 검사. 어기면 ArgumentException으로 거절한다 (개발규칙 5절 '오류')
    internal static class Require
    {
        /// [2026-12-10 생성] 0보다 큰 유한한 수인지 본다
        public static void Positive(double value, string name)
        {
            if (!IsFinite(value) || value <= 0)
            {
                throw new ArgumentException($"{name}은 0보다 큰 수여야 한다 (값 {value})", name);
            }
        }

        /// [2026-12-10 생성] 0 이상의 유한한 수인지 본다
        public static void NotNegative(double value, string name)
        {
            if (!IsFinite(value) || value < 0)
            {
                throw new ArgumentException($"{name}은 0 이상의 수여야 한다 (값 {value})", name);
            }
        }

        /// [2026-12-10 생성] 0 이상 1 미만의 비율인지 본다
        public static void Fraction(double value, string name)
        {
            if (!IsFinite(value) || value < 0 || value >= 1)
            {
                throw new ArgumentException($"{name}은 0 이상 1 미만이어야 한다 (값 {value})", name);
            }
        }

        /// [2026-12-10 생성] 하한 이상의 정수인지 본다
        public static void AtLeast(int value, int min, string name)
        {
            if (value < min)
            {
                throw new ArgumentException($"{name}은 {min} 이상이어야 한다 (값 {value})", name);
            }
        }

        /// [2026-12-10 생성] 유한한 수인지
        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
