using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BallSort.OutGame.HomeEntry
{
    public class HomeEntrySequence
    {
        private readonly IReadOnlyList<IHomeEntryStep> _steps;

        public HomeEntrySequence(IReadOnlyList<IHomeEntryStep> steps)
        {
            _steps = steps ?? new List<IHomeEntryStep>();
        }

        public bool IsRunning { get; private set; }

        public IEnumerator Run()
        {
            // 2 sequence chạy song song (ShowSceneEntry gọi lại lúc page chưa tắt) sẽ show
            // chồng popup và ghi đè state của step.
            if (IsRunning)
                yield break;

            IsRunning = true;

            for (int i = 0; i < _steps.Count; i++)
            {
                IHomeEntryStep step = _steps[i];
                if (!IsAlive(step))
                    continue;

                yield return step.Run();
            }

            IsRunning = false;
        }

        public void Abort()
        {
            IsRunning = false;

            for (int i = 0; i < _steps.Count; i++)
            {
                if (IsAlive(_steps[i]))
                    _steps[i].Abort();
            }
        }

        // Step dạng component có thể đã bị destroy: so sánh qua Object để dính Unity fake-null.
        private static bool IsAlive(IHomeEntryStep step)
        {
            if (step == null)
                return false;

            if (step is Object unityObject)
                return unityObject != null;

            return true;
        }
    }
}
