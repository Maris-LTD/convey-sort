using System.Collections.Generic;
using System.Linq;
using BallSort.GameData;
using BallSort.Gameplay;
using BallSort.Gameplay.Board;
using BallSort.MapTool.Modifiers;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="ILevelImportService"/>. Clears the current authored content and rebuilds paths,
    /// holders, movers and light from a serialized level so designers can edit existing levels (round-trip).
    /// </summary>
    public class LevelImportService : ILevelImportService
    {
        private const string Undo = "Load Level";

        private readonly IMoverAuthoringService _moverService = new MoverAuthoringService();
        private readonly IModifierPreviewService _modifierPreviewService = new ModifierPreviewService();
        private readonly ILightAuthoringService _lightService = new LightAuthoringService();

        private readonly IGlassConveyorAuthoringService _glassConveyorService =
            new GlassConveyorAuthoringService();

        public bool LoadIntoScene(MapAuthoringContext context, string compressedText)
        {
            if (context == null)
            {
                Debug.LogError("[LevelImportService] No context.");
                return false;
            }

            LevelData data;
            try
            {
                var json = GzipStringHelper.Decompress(compressedText);
                data = JsonConvert.DeserializeObject<LevelData>(json);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[LevelImportService] Failed to decompress/deserialize: {ex.Message}");
                return false;
            }
            if (data == null) return false;

            UnityEditor.Undo.RegisterFullObjectHierarchyUndo(context.gameObject, Undo);

            ClearExisting(context);

            context.SetSize(data.width, data.height);
            context.SetMoveDir(data.moveDir);
            context.SetLevelType(data.levelType);

            BuildTracks(context, data.pathData);
            BuildHolders(context, data.holders, isContinue: false);
            BuildHolders(context, data.continueHolders, isContinue: true);
            BuildLight(context, data.lightData);
            BuildCamouflage(context, data.camouflageData);
            // After the paths exist: the tunnels are placed by arc distance along them.
            BuildGlassConveyors(context, data.glassConveyors);

            EditorUtility.SetDirty(context);

            // Regenerate all previews from the freshly loaded data. Holder modifiers run first: Star overrides
            // the holder slots, which the mover previews must then be placed into.
            _modifierPreviewService.RefreshAll(context);
            _moverService.RefreshAll(context);

            Debug.Log("[LevelImportService] Level loaded into scene.", context);
            return true;
        }

        private void ClearExisting(MapAuthoringContext context)
        {
            foreach (var path in context.Paths.ToList())
            {
                if (path != null) UnityEditor.Undo.DestroyObjectImmediate(path.gameObject);
            }
            context.PruneNullPaths();

            foreach (var entry in context.Holders.ToList())
            {
                if (entry?.view != null) UnityEditor.Undo.DestroyObjectImmediate(entry.view.gameObject);
            }
            context.PruneNullHolders();

            if (context.LightView != null)
            {
                UnityEditor.Undo.DestroyObjectImmediate(context.LightView.gameObject);
                context.SetLightView(null);
            }

            // RegisterCamouflageGroup bỏ qua colorId đã có, nên không xoá thì nhóm của level trước sẽ
            // ở lại và đè lên nhóm cùng màu của level đang nạp.
            context.ClearCamouflageGroups();

            foreach (var entry in context.GlassConveyors.ToList())
            {
                if (entry?.view != null) UnityEditor.Undo.DestroyObjectImmediate(entry.view.gameObject);
            }
            context.PruneNullGlassConveyors();
        }

        // Rebuilds the tunnels by placing their two handles back at the exported arc distances; the mesh and
        // the sealed-holder set are then re-derived from the road, exactly as at runtime.
        private void BuildGlassConveyors(MapAuthoringContext context, List<GlassConveyorData> conveyors)
        {
            if (conveyors == null || conveyors.Count == 0) return;

            if (context.GlassConveyorPrefab == null)
            {
                Debug.LogWarning("[LevelImportService] Level has glass conveyors but the context has no " +
                                 "Glass Conveyor prefab assigned; skipped.");
                return;
            }

            var road = new RoadSampler(context.Paths);
            if (!road.IsValid) return;

            foreach (var data in conveyors)
            {
                if (data == null) continue;

                var go = (GameObject)PrefabUtility.InstantiatePrefab(
                    context.GlassConveyorPrefab.gameObject, context.Root);
                UnityEditor.Undo.RegisterCreatedObjectUndo(go, Undo);

                var view = go.GetComponent<GlassConveyorView>();

                // Place the root once, before the handles are parented to it (Refit never moves it).
                double span = GlassConveyorFitter.SpanOf(road, data.startDistance, data.endDistance);
                if (road.TryEvaluate(data.startDistance + span * 0.5, out Vector3 anchor))
                {
                    go.transform.position = anchor;
                }

                var startHandle = BuildHandle(go.transform, "Start", road, data.startDistance);
                var endHandle = BuildHandle(go.transform, "End", road, data.endDistance);

                var entry = new GlassConveyorEntry(view, startHandle, endHandle)
                {
                    requiredCompletions = data.requiredCompletions,
                    nodeCount = data.nodeCount,
                    widthScale = data.widthScale > 0f ? data.widthScale : 1f,
                    depthOffset = data.depthOffset,
                    lateralOffset = data.lateralOffset,
                };

                context.RegisterGlassConveyor(entry);
                go.name = $"GlassConveyor_{context.IndexOf(view)}";

                _glassConveyorService.Refit(context, entry);
            }
        }

        private static Transform BuildHandle(Transform parent, string name, RoadSampler road, double distance)
        {
            var go = new GameObject(name);
            UnityEditor.Undo.RegisterCreatedObjectUndo(go, Undo);
            go.transform.SetParent(parent, false);

            if (road.TryEvaluate(distance, out Vector3 position)) go.transform.position = position;
            return go.transform;
        }

        private static void BuildTracks(MapAuthoringContext context, List<TrackData> tracks)
        {
            if (tracks == null) return;

            foreach (var track in tracks.OrderBy(t => t.trackId))
            {
                if (track?.nodes == null || track.nodes.Count < 2) continue;

                var go = (GameObject)PrefabUtility.InstantiatePrefab(context.PathTrackPrefab.gameObject, context.Root);
                UnityEditor.Undo.RegisterCreatedObjectUndo(go, Undo);

                var path = go.GetComponent<PathTrack>();
                path.Setup(track.nodes, track.isClosed);
                context.RegisterPath(path);
                go.name = $"Path_{context.IndexOf(path)}";
            }
        }

        private static void BuildHolders(MapAuthoringContext context, List<HolderData> holders, bool isContinue)
        {
            if (holders == null) return;

            var prefab = isContinue && context.ContinueHolderPrefab != null
                ? context.ContinueHolderPrefab
                : context.HolderPrefab;

            foreach (var hd in holders)
            {
                if (hd == null) continue;

                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, context.Root);
                UnityEditor.Undo.RegisterCreatedObjectUndo(go, Undo);

                var view = go.GetComponent<HolderView>();
                view.transform.position = new Vector3(hd.position.x, hd.position.y, hd.position.z);
                view.transform.rotation = Quaternion.Euler(0f, 0f, hd.rotation);

                var movers = BuildMoverEntries(hd.movers);
                var modifiers = ModifierMetaCodec.DecodeHolders(hd.metaData);
                var modifier = modifiers.Count > 0 ? modifiers[0] : null;
                int capacity = modifier != null ? modifier.MoverCapacity(view.SlotCount) : view.SlotCount;
                if (capacity >= 0 && movers.Count > capacity)
                    movers.RemoveRange(capacity, movers.Count - capacity);

                var entry = new HolderEntry(view)
                {
                    linkedTrack = hd.linkedTrack,
                    isContinue = isContinue,
                    flipped = hd.flipped,
                    modifier = modifier,
                    extraModifiers = modifiers.Count > 1
                        ? modifiers.GetRange(1, modifiers.Count - 1)
                        : new List<HolderModifierConfig>(),
                    movers = movers,
                };
                context.RegisterHolder(entry);
                go.name = $"Holder_{context.IndexOf(view)}";
            }
        }

        private static List<MoverEntry> BuildMoverEntries(List<MoverData> movers)
        {
            var list = new List<MoverEntry>();
            if (movers == null) return list;

            foreach (var md in movers)
            {
                if (md == null || md.colorId == -1) continue; // skip empty (leading) slots
                var mm = ModifierMetaCodec.DecodeMovers(md.metaData);
                list.Add(new MoverEntry(md.colorId)
                {
                    modifier = mm.Count > 0 ? mm[0] : null,
                    extraModifiers = mm.Count > 1
                        ? mm.GetRange(1, mm.Count - 1)
                        : new List<MoverModifierConfig>(),
                });
            }
            return list;
        }

        private static void BuildCamouflage(MapAuthoringContext context, List<CamouflageData> camouflageData)
        {
            if (camouflageData == null) return;

            foreach (var group in camouflageData)
            {
                if (group == null) continue;

                var entry = new CamouflageGroupEntry(group.colorId)
                {
                    countsAsCompletion = group.countsAsCompletion,
                };

                if (group.ballRevealData != null)
                {
                    foreach (var reveal in group.ballRevealData)
                    {
                        if (reveal == null) continue;
                        entry.reveals.Add(new BallRevealEntry(reveal.colorId, reveal.mechanicType));
                    }
                }

                context.RegisterCamouflageGroup(entry);
            }
        }

        private void BuildLight(MapAuthoringContext context, LightData lightData)
        {
            if (lightData == null) return;

            context.SetLightNumber(lightData.number);

            var go = (GameObject)PrefabUtility.InstantiatePrefab(context.LightViewPrefab.gameObject, context.Root);
            UnityEditor.Undo.RegisterCreatedObjectUndo(go, Undo);

            var light = go.GetComponent<LightView>();
            light.transform.position = new Vector3(lightData.position.x, lightData.position.y, lightData.position.z);
            light.name = "Light";

            context.SetLightView(light);
            _lightService.RefreshLabel(context);
        }
    }
}
