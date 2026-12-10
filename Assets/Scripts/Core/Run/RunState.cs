using System;
using AntEaterWar.Anteaters;
using AntEaterWar.Dice;

namespace AntEaterWar.Run
{
    /// [2026-12-09 생성] 판의 상태 묶음. 평범한 데이터이고, 그대로 옮겨 새 판에 넣으면 같은 결과로 이어진다. 저장 파일은 6단계에 만든다 (기획서 D-43, D-131)
    [Serializable]
    public sealed class RunState
    {
        /// [2026-12-09 생성] 가진 간식
        public int Snacks;

        /// [2026-12-09 생성] 이번 판에서 뽑은 횟수
        public int DrawCount;

        /// [2026-12-09 생성] 이번 뽑기에서 굴린 횟수. 0이면 굴리기 전이다
        public int RollCount;

        /// [2026-12-09 생성] 주사위 5개의 눈. 굴리기 전에는 모두 0이다
        public int[] FacePips;

        /// [2026-12-09 생성] 주사위 5개의 문양. 굴리기 전에는 모두 기본값이다
        public Affinity[] FaceAffinities;

        /// [2026-12-09 생성] 주사위 5개의 남긴 표시
        public bool[] Held;

        /// [2026-12-09 생성] 이번 굴림에서 정해진 계열. 굴리기 전에는 기본값이다
        public Affinity Affinity;

        /// [2026-12-09 생성] 대기석의 칸
        public BenchSlot[] Bench;

        /// [2026-12-09 생성] 난수의 상태
        public RandomState Random;

        /// [2026-12-10 생성] 자리마다 놓인 개미핥기. 길 시안의 자리 순서이고 빈 자리는 빈 개미핥기(ID 없음)다
        public Anteater[] Spots;
    }
}
