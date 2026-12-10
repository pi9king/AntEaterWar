using AntEaterWar.Run;
using UnityEngine;

namespace AntEaterWar.Data
{
    /// [2026-12-09 생성] 게임 수치를 모은 에셋. Assets/Data/GameBalance.asset 하나를 두고 인스펙터에서 조정한다. 규칙 코드가 받는 설정 객체를 이 에셋이 채운다 (개발규칙 6절 '수치')
    [CreateAssetMenu(menuName = "AntEaterWar/Game Balance", fileName = "GameBalance")]
    public sealed class GameBalance : ScriptableObject
    {
        /// [2026-12-09 생성] 판 하나의 수치(시작 간식, 뽑기 값, 굴림, 별 등급의 구간). 판은 이 객체를 그대로 받는다
        public RunConfig Run;

        /// [2026-12-10 생성] 판이 쓸 길 시안 (기획서 D-150)
        public YardLayout Yard;
    }
}
