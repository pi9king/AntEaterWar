using System.Collections;
using System.Linq;
using AntEaterWar.Anteaters;
using AntEaterWar.Dice;
using AntEaterWar.Localization;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 연출 설정의 언어를 바꾸면 판 화면의 글자가 모두 그 언어로 바뀐다. 플레이 중에 바꿔도 바로 받는다 (D-10, D-108, 작업계획 1단계 끝나는 기준 9)
    public sealed class LanguageSwitchTests
    {
        private BoardFixture _board;

        [UnitySetUp]
        public IEnumerator OpenRolledBoardWithBench()
        {
            _board = new BoardFixture();
            var bench = new BenchSlot { AnteaterId = BasicAnteaters.IdOf(Hand.Triple), Affinity = Affinity.Scratch, Stars = 2, Count = 3 };
            yield return _board.Create(BoardFixture.RolledSession("11345", "LLSHL", Affinity.Lick, 1, bench));
            BoardFixture.Click(_board.Q<Button>("draw-button"));
            yield return null;
        }

        [TearDown]
        public void DestroyBoard()
        {
            _board.Dispose();
        }

        private static bool HasHangul(string text)
        {
            return text.Any(c => c >= '\uAC00' && c <= '\uD7A3');
        }

        private string[] TextsWithHangul()
        {
            return _board.Root.Query<TextElement>().ToList().Where(e => e.text != null && HasHangul(e.text)).Select(e => $"{e.name}:{e.text}").ToArray();
        }

        /// [2026-12-10 생성] 영어로 바꾸면 UXML의 글자, 간식과 뽑기 값, 족보 일람, 미리보기, 대기석 칸이 모두 영어가 되고 한글이 남지 않는다
        [UnityTest]
        public IEnumerator ShouldSwitchEveryTextToEnglishWhenLanguageSettingChanges()
        {
            Assert.That(TextsWithHangul(), Is.Not.Empty, "처음에는 한국어다");

            _board.Settings.Language = Language.English;
            yield return null;

            Assert.That(_board.Table.Language, Is.EqualTo(Language.English));
            Assert.That(TextsWithHangul(), Is.Empty);
            Assert.That(_board.Q<Button>("close-button").text, Is.EqualTo(_board.Table.Get("dice.close")));
            Assert.That(_board.Q<Label>("snacks").text, Is.EqualTo(string.Format(_board.Table.Get("hud.snacks"), _board.Session.Snacks)));
            Assert.That(_board.Q<Label>("preview-hand").text, Is.EqualTo(_board.Table.Get(TextKeys.HandName(Hand.OnePair))));
            Assert.That(_board.Q<Label>("bench-slot-name").text, Is.EqualTo(_board.Table.Get(TextKeys.HandName(Hand.Triple))));
        }

        /// [2026-12-10 생성] 언어를 바꾸면 족보 일람 머리의 안내 한 줄도 그 언어의 글자로 바뀐다 (기획서 D-148)
        [UnityTest]
        public IEnumerator ShouldSwitchHighestHandNoteWhenLanguageSettingChanges()
        {
            var note = _board.Q<Label>("hand-note");
            var korean = _board.Table.Get("dice.highest_hand");
            Assert.That(note.text, Is.EqualTo(korean), "처음에는 한국어다");

            _board.Settings.Language = Language.English;
            yield return null;

            Assert.That(note.text, Is.EqualTo(_board.Table.Get("dice.highest_hand")).And.Not.EqualTo(korean));
        }

        /// [2026-12-10 생성] 다시 한국어로 바꾸면 한국어 글자로 돌아온다
        [UnityTest]
        public IEnumerator ShouldSwitchBackToKorean()
        {
            var korean = _board.Q<Button>("close-button").text;
            _board.Settings.Language = Language.English;
            yield return null;
            Assert.That(_board.Q<Button>("close-button").text, Is.Not.EqualTo(korean));

            _board.Settings.Language = Language.Korean;
            yield return null;

            Assert.That(_board.Table.Language, Is.EqualTo(Language.Korean));
            Assert.That(_board.Q<Button>("close-button").text, Is.EqualTo(korean));
        }
    }
}
