using NUnit.Framework;
using UnityEngine;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] PlayMode 테스트가 함께 쓰는 에셋 경로와 에셋 읽기
    internal static class BoardTestSetup
    {
        /// [2026-12-10 생성] 수치 에셋의 경로
        internal const string BalancePath = "Assets/Data/GameBalance.asset";

        /// [2026-12-10 생성] 프로젝트의 에셋을 경로로 읽는다. 없으면 테스트가 실패한다
        internal static T LoadAsset<T>(string path) where T : Object
        {
            T asset = null;
#if UNITY_EDITOR
            asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
#endif
            Assert.That(asset, Is.Not.Null, path);
            return asset;
        }
    }
}
