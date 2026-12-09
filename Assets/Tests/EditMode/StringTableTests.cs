using System;
using System.Collections.Generic;
using AntEaterWar.Localization;
using NUnit.Framework;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 번역표. CSV 읽기, 언어 바꾸기, 없는 키와 겹친 키의 거절 (개발규칙 R-05, 기획서 D-10, D-108, 작업계획 1단계 '번역표의 키 규칙')
    public sealed class StringTableTests
    {
        private const string Header = "key,ko,en\n";

        private static StringTable Parse(string rows, Language language = Language.Korean)
        {
            return StringTable.Parse(Header + rows, language);
        }

        private static void AssertRejectedAtLine(string csv, int line)
        {
            var error = Assert.Throws<StringTableException>(() => StringTable.Parse(csv, Language.Korean));
            Assert.That(error.Line, Is.EqualTo(line), error.Message);
        }

        /// [2026-12-09 생성] 지금 언어의 열에서 글자를 찾는다
        [Test]
        public void ShouldGetTextOfCurrentLanguage()
        {
            var table = Parse("dice.roll,굴리기,Roll\nhand.one_pair.name,원 페어,One Pair\n");

            Assert.That(table.Language, Is.EqualTo(Language.Korean));
            Assert.That(table.Get("dice.roll"), Is.EqualTo("굴리기"));
            table.SetLanguage(Language.English);
            Assert.That(table.Get("hand.one_pair.name"), Is.EqualTo("One Pair"));
            Assert.That(table.Keys, Is.EquivalentTo(new[] { "dice.roll", "hand.one_pair.name" }));
            Assert.That(table.Contains("dice.roll"), Is.True);
            Assert.That(table.Contains("dice.hold"), Is.False);
        }

        /// [2026-12-09 생성] 큰따옴표로 감싼 칸은 쉼표와 겹따옴표("")를 글자로 읽는다
        [Test]
        public void ShouldReadQuotedCellsWithCommasAndDoubledQuotes()
        {
            var table = Parse("hud.title,\"가, 나\",\"say \"\"hi\"\"\"\n", Language.English);

            Assert.That(table.Get("hud.title"), Is.EqualTo("say \"hi\""));
            table.SetLanguage(Language.Korean);
            Assert.That(table.Get("hud.title"), Is.EqualTo("가, 나"));
        }

        /// [2026-12-09 생성] UTF-8 BOM, CRLF 줄바꿈, 끝의 빈 줄이 있어도 읽는다
        [Test]
        public void ShouldReadCsvWithBomAndCrLf()
        {
            var table = StringTable.Parse("﻿key,ko,en\r\ndice.roll,굴리기,Roll\r\n\r\n", Language.Korean);

            Assert.That(table.Get("dice.roll"), Is.EqualTo("굴리기"));
            Assert.That(table.Keys.Count, Is.EqualTo(1));
        }

        /// [2026-12-09 생성] 언어를 바꾸면 새 언어로 이벤트가 난다. 같은 언어로 바꾸면 나지 않는다
        [Test]
        public void ShouldRaiseEventWhenLanguageChanges()
        {
            var table = Parse("dice.roll,굴리기,Roll\n");
            var changes = new List<Language>();
            table.LanguageChanged += language => changes.Add(language);

            table.SetLanguage(Language.Korean);
            table.SetLanguage(Language.English);
            table.SetLanguage(Language.Korean);

            Assert.That(changes, Is.EqualTo(new[] { Language.English, Language.Korean }));
        }

        /// [2026-12-09 생성] 없는 키를 찾으면 대체 글자를 내지 않고 예외다
        [Test]
        public void ShouldRejectMissingKey()
        {
            var table = Parse("dice.roll,굴리기,Roll\n");

            Assert.Throws<KeyNotFoundException>(() => table.Get("dice.hold"));
            Assert.Throws<KeyNotFoundException>(() => table.Get(null));
        }

        /// [2026-12-09 생성] 정의되지 않은 언어로 바꾸지 않는다
        [Test]
        public void ShouldRejectUndefinedLanguage()
        {
            var table = Parse("dice.roll,굴리기,Roll\n");

            Assert.Throws<ArgumentOutOfRangeException>(() => table.SetLanguage((Language)2));
            Assert.Throws<ArgumentOutOfRangeException>(() => Parse("dice.roll,굴리기,Roll\n", (Language)2));
        }

        /// [2026-12-09 생성] 머리줄이 key,ko,en이 아니면 1번째 줄에서 거절한다
        [TestCase("key,ko\ndice.roll,굴리기\n")]
        [TestCase("id,ko,en\ndice.roll,굴리기,Roll\n")]
        [TestCase("key,en,ko\ndice.roll,Roll,굴리기\n")]
        [TestCase("")]
        public void ShouldRejectWrongHeader(string csv)
        {
            AssertRejectedAtLine(csv, 1);
        }

        /// [2026-12-09 생성] 키가 비었거나 키 규칙(영어 소문자·숫자·밑줄을 점으로 나눈 두 마디 이상)에 맞지 않으면 그 줄에서 거절한다
        [TestCase(",굴리기,Roll")]
        [TestCase("dice,굴리기,Roll")]
        [TestCase("Dice.roll,굴리기,Roll")]
        [TestCase("dice..roll,굴리기,Roll")]
        [TestCase(".dice.roll,굴리기,Roll")]
        [TestCase("dice.roll.,굴리기,Roll")]
        [TestCase("dice.roll ,굴리기,Roll")]
        [TestCase("dice-ui.roll,굴리기,Roll")]
        public void ShouldRejectKeyBreakingKeyRule(string row)
        {
            AssertRejectedAtLine(Header + "dice.hold,남기기,Hold\n" + row + "\n", 3);
        }

        /// [2026-12-09 생성] 키 규칙에 맞는 키는 받는다
        [TestCase("dice.roll")]
        [TestCase("hand.full_house.name")]
        [TestCase("anteater.basic_one_pair.name")]
        [TestCase("hud.wave2.label")]
        public void ShouldAcceptKeyFollowingKeyRule(string key)
        {
            Assert.That(Parse(key + ",가,A\n").Contains(key), Is.True);
        }

        /// [2026-12-09 생성] 겹친 키는 두 번째로 나온 줄에서 거절한다
        [Test]
        public void ShouldRejectDuplicateKey()
        {
            AssertRejectedAtLine(Header + "dice.roll,굴리기,Roll\ndice.hold,남기기,Hold\ndice.roll,또,Again\n", 4);
        }

        /// [2026-12-09 생성] 어느 한 언어라도 빈 칸이면 거절한다
        [TestCase("dice.roll,,Roll")]
        [TestCase("dice.roll,굴리기,")]
        [TestCase("dice.roll,\"\",Roll")]
        public void ShouldRejectEmptyText(string row)
        {
            AssertRejectedAtLine(Header + row + "\n", 2);
        }

        /// [2026-12-09 생성] 두 언어의 끼워 넣는 자리({0} 등)가 서로 다르면 거절한다
        [TestCase("hud.snacks,간식 {0},Snacks")]
        [TestCase("hud.snacks,간식 {0},Snacks {1}")]
        [TestCase("hud.snacks,{0}/{1},{0}")]
        public void ShouldRejectMismatchedPlaceholders(string row)
        {
            AssertRejectedAtLine(Header + row + "\n", 2);
        }

        /// [2026-12-09 생성] 끼워 넣는 자리가 같으면 순서가 달라도 받는다
        [Test]
        public void ShouldAcceptSamePlaceholdersInAnyOrder()
        {
            var table = Parse("hud.draw,{1}번째 뽑기 {0},Draw {0} #{1}\n");

            Assert.That(table.Get("hud.draw"), Is.EqualTo("{1}번째 뽑기 {0}"));
        }

        /// [2026-12-09 생성] 칸이 셋이 아니면 거절한다
        [TestCase("dice.roll,굴리기")]
        [TestCase("dice.roll,굴리기,Roll,More")]
        public void ShouldRejectWrongCellCount(string row)
        {
            AssertRejectedAtLine(Header + row + "\n", 2);
        }

        /// [2026-12-09 생성] 닫히지 않은 따옴표나 따옴표 뒤의 다른 글자는 거절한다
        [TestCase("dice.roll,\"굴리기,Roll")]
        [TestCase("dice.roll,\"굴리기\"x,Roll")]
        [TestCase("dice.roll,굴\"리기,Roll")]
        public void ShouldRejectBrokenQuotes(string row)
        {
            AssertRejectedAtLine(Header + row + "\n", 2);
        }

        /// [2026-12-09 생성] CSV가 없으면 거절한다
        [Test]
        public void ShouldRejectMissingCsv()
        {
            Assert.Throws<ArgumentNullException>(() => StringTable.Parse(null, Language.Korean));
        }
    }
}
