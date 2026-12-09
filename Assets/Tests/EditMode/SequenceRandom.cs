using System;
using System.Collections.Generic;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 정해진 수열을 차례로 내는 가짜 난수. 받은 상한을 기록하고, 수열이 끝나거나 값이 상한을 넘으면 테스트를 깨뜨린다 (개발규칙 4절 '난수')
    public sealed class SequenceRandom : IRandom
    {
        private readonly Queue<int> _values;

        /// [2026-12-09 생성] 차례로 낼 값을 받는다
        public SequenceRandom(params int[] values)
        {
            _values = new Queue<int>(values);
        }

        /// [2026-12-09 생성] 지금까지 받은 상한(maxExclusive)의 차례
        public List<int> Requests { get; } = new List<int>();

        /// [2026-12-09 생성] 아직 내지 않은 값의 수
        public int Remaining => _values.Count;

        /// [2026-12-09 생성] 다음 값을 낸다
        public int Next(int maxExclusive)
        {
            Requests.Add(maxExclusive);
            if (_values.Count == 0)
            {
                throw new InvalidOperationException($"준비한 난수가 모자란다 ({Requests.Count}번째 요청, 상한 {maxExclusive})");
            }

            var value = _values.Dequeue();
            if (value < 0 || value >= maxExclusive)
            {
                throw new InvalidOperationException($"준비한 난수 {value}가 상한 {maxExclusive} 밖이다");
            }

            return value;
        }
    }
}
