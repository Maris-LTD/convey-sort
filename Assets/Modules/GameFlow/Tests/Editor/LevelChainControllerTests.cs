using System;
using System.Reflection;
using Games.Core.Services;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.Modules.GameFlow.Tests
{
    public class LevelChainControllerTests
    {
        private class MockGameUserData : IGameUserData
        {
            public string UserName => "Test";
            public int Level { get; set; } = 13;
            public int AvatarId => 0;
            public string WinRate => "100%";
            public int FirstTryWinRate => 100;
            public int HighestWinStreak => 0;
            public int WinStreakCount => 0;
            public bool HasGoldenProfile => false;
            public event Action<Sprite> OnAvatarChange { add { } remove { } }
            public event Action<string> OnNameChange { add { } remove { } }
            public event Action OnProfileStyleChange { add { } remove { } }
            public void LevelResult(bool isWin, bool firstTryWin) { }
            public bool IsAvatarUnlocked(int avatarId) => true;
            public void ChangeProfile(int avatarId, Sprite avatar, string userName) { }
            public void SetGoldenProfile(DateTime endTime) { }
        }

        [Test]
        public void Show_SetsVerticalPositionsAndProgressToCurrentLevel()
        {
            var root = new GameObject("LevelChainTest", typeof(RectTransform));
            var chainGo = new GameObject("ChainBG", typeof(RectTransform));
            chainGo.transform.SetParent(root.transform, false);
            var chainRect = chainGo.GetComponent<RectTransform>();

            var progressGo = new GameObject("LevelChainProgress", typeof(RectTransform));
            progressGo.transform.SetParent(chainGo.transform, false);
            var progressRect = progressGo.GetComponent<RectTransform>();

            var nodePrefabGo = new GameObject("NodePrefab", typeof(RectTransform));
            var nodePrefab = nodePrefabGo.AddComponent<LevelNode>();
            SetPrivateField(nodePrefab, "rect", nodePrefabGo.GetComponent<RectTransform>());
            var completedGo = new GameObject("Completed");
            completedGo.transform.SetParent(nodePrefabGo.transform, false);
            var currentGo = new GameObject("Current");
            currentGo.transform.SetParent(nodePrefabGo.transform, false);
            var lockedGo = new GameObject("Locked");
            lockedGo.transform.SetParent(nodePrefabGo.transform, false);
            SetPrivateField(nodePrefab, "completedGroup", completedGo);
            SetPrivateField(nodePrefab, "currentGroup", currentGo);
            SetPrivateField(nodePrefab, "lockedGroup", lockedGo);

            var controller = root.AddComponent<LevelChainController>();
            SetPrivateField(controller, "previousLevel", 2);
            SetPrivateField(controller, "nextLevel", 5);
            SetPrivateField(controller, "chainRect", chainRect);
            SetPrivateField(controller, "progressRect", progressRect);
            SetPrivateField(controller, "levelNodePrefab", nodePrefab);
            SetPrivateField(controller, "spacing", 240f);
            SetPrivateField(controller, "_gameUserData", new MockGameUserData { Level = 13 });

            controller.Show(0f);

            Assert.AreEqual(0, progressRect.GetSiblingIndex());
            Assert.AreEqual(720f, controller.ProgressHeight, 0.01f);

            int nodeCount = 0;
            for (int i = 0; i < chainRect.childCount; i++)
            {
                var child = chainRect.GetChild(i) as RectTransform;
                if (child == progressRect) continue;
                nodeCount++;
                Assert.AreEqual(0f, child.anchoredPosition.x, 0.01f);
                float expectedY = nodeCount * 240f + 1500f;
                Assert.AreEqual(expectedY, child.anchoredPosition.y, 0.01f);
            }
            Assert.AreEqual(7, nodeCount);

            UnityEngine.Object.DestroyImmediate(root);
            UnityEngine.Object.DestroyImmediate(nodePrefabGo);
        }

        [Test]
        public void LevelNodePrefab_HexagonVisualsAreVerticalPointyTop()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/0 Projects/UIKit/Prefabs/Cards/Level_Node.prefab");
            Assert.IsNotNull(prefab);

            var blue = prefab.transform.Find("LevelNode_Locked/BubbleFrame01_Hexagon_Bg_Blue");
            var green = prefab.transform.Find("LevelNode_Completed/BubbleFrame01_Hexagon_Bg_Green");
            var yellow = prefab.transform.Find("LevelNode_Current/BubbleFrame01_Hexagon_Bg_Yellow");
            var border = prefab.transform.Find("LevelNode_Current/BubbleFrame01_Hexagon_FocusBorder");
            var glow = prefab.transform.Find("LevelNode_Current/BubbleFrame01_Hexagon_FocusGlow");
            var label = prefab.transform.Find("LevelNode_Current/Label");

            Assert.IsNotNull(blue);
            Assert.IsNotNull(green);
            Assert.IsNotNull(yellow);
            Assert.IsNotNull(border);
            Assert.IsNotNull(glow);
            Assert.IsNotNull(label);

            Assert.AreEqual(270f, blue.localEulerAngles.z, 0.1f);
            Assert.AreEqual(270f, green.localEulerAngles.z, 0.1f);
            Assert.AreEqual(270f, yellow.localEulerAngles.z, 0.1f);
            Assert.AreEqual(270f, border.localEulerAngles.z, 0.1f);
            Assert.AreEqual(270f, glow.localEulerAngles.z, 0.1f);
            Assert.AreEqual(0f, label.localEulerAngles.z, 0.1f);
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found on {target.GetType().Name}");
            field.SetValue(target, value);
        }
    }
}
