using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;
using Electron.Eject;
using UnityEngine;

namespace BallSort.GameFlow.LevelTransition
{
    // Builds a static, non-interactive visual of a level from its LevelData, reusing the real render pipeline
    // (PathTrack + HolderView) so it matches the live level's first frame - which is an empty board, since the
    // real level scales its movers in from zero right after the slide swap. It never
    // touches the global gameplay services (no HolderManager/EventBus resets), so it is safe to build while
    // another level is being played. Light indicator is intentionally omitted (its LightView would fight the
    // live level for the GetLightViewPositionRequest handler).
    public class LevelVisualBuilder : MonoBehaviour
    {
        [SerializeField] private BallSort.Gameplay.Board.PathTrack pathTrackPrefab;
        [SerializeField] private HolderView holderPrefab;
        [SerializeField] private MoverMovementData movementData;

        public LevelVisualHandle Build(LevelData data, Vector3 worldOffset)
        {
            if (data == null) return null;

            ApplyWorldOffset(data, worldOffset);

            var statusService = Eject.GetService<IGameStatusService>();
            var container = new GameObject("LevelVisual").transform;
            container.SetParent(transform, false);

            var boardService = new LevelVisualBoardService();
            int lightNumber = data.lightData?.number ?? 0;
            int extraNumber = data.lightData?.extraNumber ?? 0;
            int totalPhysicalSlots = lightNumber + extraNumber;
            boardService.BuildRail(data.pathData, pathTrackPrefab, container, totalPhysicalSlots, data.moveDir != -1);

            var registry = new GameplayRegistry();
            var factory = new HolderFactory(statusService);
            var views = new List<HolderView>();

            if (data.holders != null)
            {
                foreach (var holderData in data.holders)
                {
                    if (holderData == null) continue;

                    var holder = factory.CreateHolder(holderData, movementData);
                    holder.StartLevel();

                    var view = Instantiate(holderPrefab, container);
                    // Movers are left out on purpose: the real level pops them in after the swap, so spawning
                    // them here would show full-size balls that vanish the moment the visual is torn down.
                    view.Bind(holder, boardService, registry, false);
                    views.Add(view);
                }
            }

            foreach (var col in container.GetComponentsInChildren<Collider2D>(true))
            {
                col.enabled = false;
            }

            return new LevelVisualHandle(container, views, registry, boardService);
        }

        private static void ApplyWorldOffset(LevelData data, Vector3 off)
        {
            if (off == Vector3.zero) return;

            if (data.holders != null)
            {
                foreach (var h in data.holders) Offset(h?.position, off);
            }

            if (data.pathData != null)
            {
                foreach (var track in data.pathData)
                {
                    if (track?.nodes == null) continue;
                    foreach (var n in track.nodes)
                    {
                        if (n == null) continue;
                        // Dreamteck tangents are absolute control-point positions, so they shift with the node.
                        Offset(n.position, off);
                        Offset(n.tangent1, off);
                        Offset(n.tangent2, off);
                    }
                }
            }

            Offset(data.lightData?.position, off);
        }

        private static void Offset(Vector3Data v, Vector3 off)
        {
            if (v == null) return;
            v.x += off.x;
            v.y += off.y;
            v.z += off.z;
        }
    }
}
