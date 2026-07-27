using System.Collections.Generic;
using BallSort.Gameplay;
using UnityEngine;

namespace BallSort.GameFlow.LevelTransition
{
    // Owns everything spawned for one level-visual so it can be torn down in a single call: mover views go back
    // to the shared pool, holder views + rail + container are destroyed.
    public class LevelVisualHandle
    {
        private readonly Transform _container;
        private readonly List<HolderView> _views;
        private readonly GameplayRegistry _registry;
        private readonly LevelVisualBoardService _boardService;

        public Transform Root => _container;

        public LevelVisualHandle(Transform container, List<HolderView> views, GameplayRegistry registry,
            LevelVisualBoardService boardService)
        {
            _container = container;
            _views = views;
            _registry = registry;
            _boardService = boardService;
        }

        public void Clear()
        {
            if (_views != null)
            {
                foreach (var v in _views)
                {
                    if (v == null) continue;
                    v.UnbindAndReturnToPool();
                    Object.Destroy(v.gameObject);
                }
                _views.Clear();
            }

            _boardService?.Clear();
            _registry?.Clear();

            if (_container != null) Object.Destroy(_container.gameObject);
        }
    }
}
