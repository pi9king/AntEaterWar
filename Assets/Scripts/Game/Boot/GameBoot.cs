using System;
using AntEaterWar.Data;
using AntEaterWar.Localization;
using AntEaterWar.Run;
using AntEaterWar.UI;
using UnityEngine;

namespace AntEaterWar.Boot
{
    /// [2026-12-10 생성] 씬 조립. 수치 에셋으로 판을 시작하고, 번역표와 연출 설정과 함께 판 화면에 넘긴다 (작업계획 1단계 '구조')
    public sealed class GameBoot : MonoBehaviour
    {
        [SerializeField] private GameBalance _balance;
        [SerializeField] private PresentationSettings _presentation;
        [SerializeField] private TextAsset _strings;
        [SerializeField] private BoardScreen _screen;

        /// [2026-12-10 생성, 2026-12-10 변경] UIDocument가 OnEnable에서 요소를 만든 뒤에 잇도록 Start에서 조립한다. 판은 수치 에셋이 가리키는 길 시안으로 시작한다. 난수의 씨앗은 시작 시각에서 정한다. 잘못된 연출 설정과 번역표는 거절한다
        private void Start()
        {
            _presentation.Validate();
            var table = StringTable.Parse(_strings.text, _presentation.Language);
            var session = new RunSession(_balance.Run, _balance.Yard.Config, new Pcg32Random((ulong)DateTime.UtcNow.Ticks));
            _screen.Init(session, table, _presentation);
        }
    }
}
