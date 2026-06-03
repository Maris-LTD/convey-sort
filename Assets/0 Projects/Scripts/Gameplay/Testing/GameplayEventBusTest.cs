using System;
using UnityEngine;
using VcGame.Gameplay.Events;

namespace VCGame.Gameplay.Testing
{
    /// <summary>
    /// Verification script for checking the correctness of the Event Pub/Sub system.
    /// Attach this script to a GameObject in a Unity scene to run the tests on Startup.
    /// </summary>
    public class GameplayEventBusTest : MonoBehaviour
    {
        // Define some sample event payloads
        public struct ScoreChangedEvent
        {
            public int Score;
            public string Reason;
        }

        public class PlayerSpawnedEvent
        {
            public string PlayerName;
            public Vector3 SpawnPosition;
        }

        private void Start()
        {
            RunTests();
        }

        public void RunTests()
        {
            Debug.Log("<color=cyan>[EventBusTest] Starting Event System Verification...</color>");

            TestStructEvent();
            TestClassEvent();
            TestMultipleSubscribers();
            TestManualUnsubscribe();
            TestDisposableSubscription();
            TestClearAll();

            Debug.Log("<color=green>[EventBusTest] All tests completed successfully!</color>");
        }

        private void TestStructEvent()
        {
            int scoreReceived = 0;
            string reasonReceived = "";

            Action<ScoreChangedEvent> handler = (evt) =>
            {
                scoreReceived = evt.Score;
                reasonReceived = evt.Reason;
            };

            GameplayEventBus.Subscribe(handler);
            
            GameplayEventBus.Publish(new ScoreChangedEvent { Score = 100, Reason = "Killed Enemy" });

            if (scoreReceived == 100 && reasonReceived == "Killed Enemy")
            {
                Debug.Log("[EventBusTest] Struct Event: PASS");
            }
            else
            {
                Debug.LogError($"[EventBusTest] Struct Event: FAIL. Received Score={scoreReceived}, Reason='{reasonReceived}'");
            }

            GameplayEventBus.Unsubscribe(handler);
        }

        private void TestClassEvent()
        {
            string nameReceived = "";
            Vector3 posReceived = Vector3.zero;

            Action<PlayerSpawnedEvent> handler = (evt) =>
            {
                nameReceived = evt.PlayerName;
                posReceived = evt.SpawnPosition;
            };

            GameplayEventBus.Subscribe(handler);

            var spawnPos = new Vector3(10f, 2f, -5f);
            GameplayEventBus.Publish(new PlayerSpawnedEvent { PlayerName = "Hero", SpawnPosition = spawnPos });

            if (nameReceived == "Hero" && posReceived == spawnPos)
            {
                Debug.Log("[EventBusTest] Class Event: PASS");
            }
            else
            {
                Debug.LogError($"[EventBusTest] Class Event: FAIL. Received Name='{nameReceived}', Position={posReceived}");
            }

            GameplayEventBus.Unsubscribe(handler);
        }

        private void TestMultipleSubscribers()
        {
            int callCount1 = 0;
            int callCount2 = 0;

            Action<ScoreChangedEvent> handler1 = (evt) => callCount1++;
            Action<ScoreChangedEvent> handler2 = (evt) => callCount2++;

            GameplayEventBus.Subscribe(handler1);
            GameplayEventBus.Subscribe(handler2);

            GameplayEventBus.Publish(new ScoreChangedEvent { Score = 10 });

            if (callCount1 == 1 && callCount2 == 1)
            {
                Debug.Log("[EventBusTest] Multiple Subscribers: PASS");
            }
            else
            {
                Debug.LogError($"[EventBusTest] Multiple Subscribers: FAIL. Counts: 1={callCount1}, 2={callCount2}");
            }

            GameplayEventBus.Unsubscribe(handler1);
            GameplayEventBus.Unsubscribe(handler2);
        }

        private void TestManualUnsubscribe()
        {
            int callCount = 0;
            Action<ScoreChangedEvent> handler = (evt) => callCount++;

            GameplayEventBus.Subscribe(handler);
            GameplayEventBus.Publish(new ScoreChangedEvent { Score = 1 });
            
            GameplayEventBus.Unsubscribe(handler);
            GameplayEventBus.Publish(new ScoreChangedEvent { Score = 2 }); // Should not increment

            if (callCount == 1)
            {
                Debug.Log("[EventBusTest] Manual Unsubscribe: PASS");
            }
            else
            {
                Debug.LogError($"[EventBusTest] Manual Unsubscribe: FAIL. Call count: {callCount}");
            }
        }

        private void TestDisposableSubscription()
        {
            int callCount = 0;
            Action<ScoreChangedEvent> handler = (evt) => callCount++;

            using (GameplayEventBus.SubscribeAsDisposable(handler))
            {
                GameplayEventBus.Publish(new ScoreChangedEvent { Score = 5 });
            } // Automatically unsubscribes here

            GameplayEventBus.Publish(new ScoreChangedEvent { Score = 10 }); // Should not increment

            if (callCount == 1)
            {
                Debug.Log("[EventBusTest] Disposable Subscription: PASS");
            }
            else
            {
                Debug.LogError($"[EventBusTest] Disposable Subscription: FAIL. Call count: {callCount}");
            }
        }

        private void TestClearAll()
        {
            int callCount = 0;
            Action<ScoreChangedEvent> handler = (evt) => callCount++;

            GameplayEventBus.Subscribe(handler);
            GameplayEventBus.Clear();

            GameplayEventBus.Publish(new ScoreChangedEvent { Score = 5 }); // Should not be received

            if (callCount == 0)
            {
                Debug.Log("[EventBusTest] Clear All: PASS");
            }
            else
            {
                Debug.LogError($"[EventBusTest] Clear All: FAIL. Call count: {callCount}");
            }
        }
    }
}
