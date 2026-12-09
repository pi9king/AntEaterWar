using System.Collections;
using AntEaterWar.Data;
using AntEaterWar.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] Game 씬의 조립. 씬을 열면 수치 에셋으로 판을 시작해 판 화면에 넘긴다. 에셋은 읽기만 한다
    public sealed class GameSceneTests
    {
        private const string SceneName = "Game";

        [UnityTearDown]
        public IEnumerator UnloadScene()
        {
            var scene = SceneManager.GetSceneByName(SceneName);
            if (scene.isLoaded && SceneManager.sceneCount > 1)
            {
                yield return SceneManager.UnloadSceneAsync(scene);
            }
        }

        /// [2026-12-10 생성] Game 씬을 열면 판 화면이 수치 에셋의 시작 간식으로 시작한 판을 받고, 화면 전체를 덮는 판이 Pretendard로 그려진다 (D-109, 개발규칙 7절 '글꼴')
        [UnityTest]
        public IEnumerator ShouldBootBoardScreenWithRunFromBalanceAsset()
        {
            yield return SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Additive);
            yield return null;
            yield return null;

            var screen = Object.FindAnyObjectByType<BoardScreen>();
            Assert.That(screen, Is.Not.Null, "Game 씬에 판 화면이 없다");
            Assert.That(screen.Session, Is.Not.Null, "판 화면이 판을 받지 못했다");
            var balance = BoardTestSetup.LoadAsset<GameBalance>(BoardTestSetup.BalancePath);
            Assert.That(screen.Session.Snacks, Is.EqualTo(balance.Run.StartingSnacks));

            var root = screen.GetComponent<UIDocument>().rootVisualElement;
            var board = root.Q("board");
            Assert.That(board, Is.Not.Null);
            Assert.That(board.worldBound.size, Is.EqualTo(root.panel.visualTree.worldBound.size), "판이 화면 전체를 덮는다");
            Assert.That(board.resolvedStyle.unityFontDefinition.fontAsset.name, Is.EqualTo("Pretendard-Regular SDF"));
        }
    }
}
