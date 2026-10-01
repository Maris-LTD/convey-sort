using System.Collections.Generic;
using System.IO;
using BallSort.GameData;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using Dreamteck.Splines;
using Games.Core.Utils;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="ILevelExportService"/>. Maps the authored map to <see cref="LevelData"/> and writes
    /// the gzip-compressed JSON the runtime loads. Mover stacks are exported per slot: holders are
    /// bottom-aligned, so leading empty slots become colorId -1 entries to preserve the exact layout.
    /// </summary>
    public class LevelExportService : ILevelExportService
    {
        public LevelData BuildLevelData(MapAuthoringContext context)
        {
            var holders = new List<HolderData>();
            var continueHolders = new List<HolderData>();

            foreach (var entry in context.Holders)
            {
                if (entry?.view == null) continue;
                var data = BuildHolderData(entry);
                (entry.isContinue ? continueHolders : holders).Add(data);
            }

            return new LevelData
            {
                width = context.Width,
                height = context.Height,
                moveDir = context.MoveDir,
                speedMoving = context.SpeedMoving,
                defaultOutOfDuration = context.DefaultOutOfDuration,
                levelType = context.LevelType,
                holders = holders,
                continueHolders = continueHolders,
                pathData = BuildTracks(context),
                lightData = BuildLight(context),
                camouflageData = BuildCamouflage(context),
                glassConveyors = BuildGlassConveyors(context),
            };
        }

        // The tunnel is anchored by arc distance along the whole path loop, measured fresh at export time
        // from the handle positions. Nothing about its shape or its sealed holders is stored: both are
        // re-derived at load, so reordering or reshaping a path cannot leave stale data behind.
        private static List<GlassConveyorData> BuildGlassConveyors(MapAuthoringContext context)
        {
            var result = new List<GlassConveyorData>();

            var road = new RoadSampler(context.Paths);
            if (!road.IsValid) return result;

            foreach (var entry in context.GlassConveyors)
            {
                if (entry == null || !entry.IsValid) continue;

                result.Add(new GlassConveyorData
                {
                    startDistance = (float)road.Project(entry.startHandle.position),
                    endDistance = (float)road.Project(entry.endHandle.position),
                    requiredCompletions = entry.requiredCompletions,
                    nodeCount = entry.nodeCount,
                    widthScale = entry.widthScale,
                    depthOffset = entry.depthOffset,
                    lateralOffset = entry.lateralOffset,
                });
            }

            return result;
        }

        private static List<CamouflageData> BuildCamouflage(MapAuthoringContext context)
        {
            var groups = new List<CamouflageData>();
            foreach (var group in context.CamouflageGroups)
            {
                if (group == null) continue;

                var reveals = new List<BallRevealData>();
                if (group.reveals != null)
                {
                    foreach (var reveal in group.reveals)
                    {
                        if (reveal == null) continue;
                        reveals.Add(new BallRevealData
                        {
                            colorId = reveal.colorId,
                            mechanicType = reveal.mechanicType,
                        });
                    }
                }

                groups.Add(new CamouflageData
                {
                    colorId = group.camoColorId,
                    countsAsCompletion = group.countsAsCompletion,
                    ballRevealData = reveals,
                });
            }
            return groups;
        }

        public bool Export(MapAuthoringContext context, string folderPath, string fileName)
        {
            if (context == null)
            {
                Debug.LogError("[LevelExportService] No context.");
                return false;
            }
            if (string.IsNullOrEmpty(folderPath) || string.IsNullOrEmpty(fileName))
            {
                Debug.LogError("[LevelExportService] Folder path or file name is empty.");
                return false;
            }

            var levelData = BuildLevelData(context);
            var json = JsonConvert.SerializeObject(levelData, Formatting.Indented);
            var compressed = GzipStringHelper.Compress(json);

            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            string file = fileName.EndsWith(".txt") ? fileName : fileName + ".txt";
            string path = Path.Combine(folderPath, file);
            File.WriteAllText(path, compressed);
            AssetDatabase.Refresh();

            Debug.Log($"[LevelExportService] Exported level to {path}", context);
            return true;
        }

        private static HolderData BuildHolderData(HolderEntry entry)
        {
            var view = entry.view;
            var movers = new List<MoverData>();

            int capacity = entry.modifier != null ? entry.modifier.MoverCapacity(view.SlotCount) : view.SlotCount;
            if (capacity < 0)
            {
                // Queue semantics (Tunnel): write every mover in order, no positional padding/clamp. The
                // runtime keeps the first two visible and queues the rest as an unlimited backlog.
                foreach (var mover in entry.movers)
                {
                    movers.Add(new MoverData
                    {
                        colorId = mover.colorId,
                        metaData = ModifierMetaCodec.EncodeMovers(mover.AllModifiers()),
                    });
                }
            }
            else
            {
                int count = Mathf.Min(entry.movers.Count, capacity);
                int offset = capacity - count; // empty slots are at the start (bottom-aligned stack)
                for (int s = 0; s < offset; s++)
                {
                    movers.Add(new MoverData { colorId = -1, metaData = string.Empty });
                }
                for (int i = 0; i < count; i++)
                {
                    var mover = entry.movers[i];
                    movers.Add(new MoverData
                    {
                        colorId = mover.colorId,
                        metaData = ModifierMetaCodec.EncodeMovers(mover.AllModifiers()),
                    });
                }
            }

            var size = entry.modifier?.HolderSize ?? new Vector2Int(2, 4);
            return new HolderData
            {
                linkedTrack = entry.linkedTrack,
                position = ToVec3(view.transform.position),
                rotation = Mathf.RoundToInt(view.transform.eulerAngles.z),
                flipped = entry.flipped,
                width = size.x,
                height = size.y,
                movers = movers,
                metaData = ModifierMetaCodec.EncodeHolders(entry.AllModifiers()),
            };
        }

        private static List<TrackData> BuildTracks(MapAuthoringContext context)
        {
            var tracks = new List<TrackData>();
            var paths = context.Paths;
            for (int i = 0; i < paths.Count; i++)
            {
                var path = paths[i];
                if (path == null || path.SplineComputer == null) continue;

                var nodes = new List<NodeOnPathData>();
                foreach (SplinePoint point in path.SplineComputer.GetPoints())
                {
                    nodes.Add(new NodeOnPathData
                    {
                        position = ToVec3(point.position),
                        tangent1 = ToVec3(point.tangent),
                        tangent2 = ToVec3(point.tangent2),
                    });
                }

                tracks.Add(new TrackData
                {
                    trackId = i,
                    nodes = nodes,
                    isClosed = path.SplineComputer.isClosed,
                });
            }
            return tracks;
        }

        private static LightData BuildLight(MapAuthoringContext context)
        {
            var pos = context.LightView != null ? context.LightView.transform.position : Vector3.zero;
            var scale = context.LightView != null
                ? context.LightView.transform.localScale.x
                : LightDataExtensions.DefaultScale;
            return new LightData
            {
                number = context.LightNumber,
                extraNumber = context.ExtraNumber,
                scale = scale,
                position = ToVec3(pos),
            };
        }

        private static Vector3Data ToVec3(Vector3 v) => new() { x = v.x, y = v.y, z = v.z };
    }
}
