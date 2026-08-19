using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Sinh một khung xích preview cho mỗi cụm Chained, mirror <see cref="LongMoverGroupPreviewBuilder"/>.
    /// Dùng prefab thật (<c>Resources/Mechanics/ChainedMover</c>) khi đã có; chưa có art thì dựng cylinder
    /// procedural nối tâm các hàng để designer vẫn nhìn thấy cụm.
    /// </summary>
    public static class ChainedGroupPreviewBuilder
    {
        private const string PrefabPath = "Mechanics/ChainedMover";
        private const float Thickness = 0.22f;

        private class GroupPreview
        {
            public readonly SortedDictionary<int, List<MoverView>> segments = new();
            public int colorId = -1;
        }

        public static void Rebuild(MapAuthoringContext context)
        {
            if (context == null || context.Root == null) return;

            Clear(context);

            var groups = Collect(context);
            var prefab = Resources.Load<GameObject>(PrefabPath);

            foreach (var pair in groups)
            {
                int totalMovers = 0;
                foreach (var seg in pair.Value.segments.Values) totalMovers += seg.Count;
                if (totalMovers < ChainedGroup.MinChainedBallCount) continue;

                Spawn(context, pair.Key, pair.Value, prefab);
            }
        }

        private static Dictionary<int, GroupPreview> Collect(MapAuthoringContext context)
        {
            var groups = new Dictionary<int, GroupPreview>();

            foreach (var entry in context.Holders)
            {
                if (entry?.view == null || entry.movers == null) continue;

                foreach (var preview in entry.view.GetComponentsInChildren<MoverPreview>())
                {
                    int i = preview.index;
                    if (i < 0 || i >= entry.movers.Count) continue;

                    ChainedMoverConfig chained = null;
                    foreach (var modifier in entry.movers[i].AllModifiers())
                    {
                        if (modifier is ChainedMoverConfig found) { chained = found; break; }
                    }
                    if (chained == null) continue;

                    var moverView = preview.GetComponent<MoverView>();
                    if (moverView == null) continue;

                    if (!groups.TryGetValue(chained.groupId, out var group))
                    {
                        group = new GroupPreview();
                        groups[chained.groupId] = group;
                    }

                    if (!group.segments.TryGetValue(chained.order, out var members))
                    {
                        members = new List<MoverView>();
                        group.segments[chained.order] = members;
                    }
                    members.Add(moverView);

                    if (group.colorId < 0) group.colorId = entry.movers[i].colorId;
                }
            }

            return groups;
        }

        private static void Spawn(MapAuthoringContext context, int groupId, GroupPreview group, GameObject prefab)
        {
            var segments = new List<IReadOnlyList<MoverView>>();
            foreach (var pair in group.segments) segments.Add(pair.Value);

            GameObject root;

            if (prefab != null)
            {
                root = Object.Instantiate(prefab, context.Root);
                var view = root.GetComponent<ChainedView>();
                if (view != null) view.Bind(segments);
                else BuildProceduralLinks(root.transform, segments, context.ColorConfigDb, group.colorId);
            }
            else
            {
                root = new GameObject();
                root.transform.SetParent(context.Root, false);
                BuildProceduralLinks(root.transform, segments, context.ColorConfigDb, group.colorId);
            }

            root.name = $"ChainedGroup_{groupId}";
            root.AddComponent<ChainedGroupPreview>();
            SetHideFlagsRecursively(root, HideFlags.DontSave);
        }

        // Cùng hình dạng với runtime: lò xo ngang nối từng cặp ball kề nhau, và 1 lò xo dọc nối trung tâm giữa hai hàng.
        private static void BuildProceduralLinks(Transform parent, List<IReadOnlyList<MoverView>> segments,
            ColorConfigDb db, int colorId)
        {
            for (int s = 0; s < segments.Count; s++)
            {
                var segment = segments[s];
                for (int c = 0; c + 1 < segment.Count; c++)
                {
                    SpawnConnector(parent, segment[c], segment[c + 1], $"Row{s}_{c}", db, colorId);
                }
            }

            for (int i = 0; i + 1 < segments.Count; i++)
            {
                var upper = segments[i];
                var lower = segments[i + 1];

                if (upper != null && lower != null && upper.Count > 0 && lower.Count > 0)
                {
                    Vector3 posA = GetSegmentCenter(upper);
                    Vector3 posB = GetSegmentCenter(lower);
                    SpawnConnectorPos(parent, posA, posB, $"Link{i}_Center", db, colorId);
                }
            }
        }

        private static Vector3 GetSegmentCenter(IReadOnlyList<MoverView> segment)
        {
            if (segment == null || segment.Count == 0) return Vector3.zero;
            Vector3 sum = Vector3.zero;
            int count = 0;
            for (int i = 0; i < segment.Count; i++)
            {
                if (segment[i] != null)
                {
                    sum += segment[i].transform.position;
                    count++;
                }
            }
            return count > 0 ? sum / count : Vector3.zero;
        }

        private static void SpawnConnector(Transform parent, MoverView a, MoverView b, string name,
            ColorConfigDb db, int colorId)
        {
            if (a == null || b == null) return;
            SpawnConnectorPos(parent, a.transform.position, b.transform.position, name, db, colorId);
        }

        private static void SpawnConnectorPos(Transform parent, Vector3 a, Vector3 b, string name,
            ColorConfigDb db, int colorId)
        {
            var link = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            var collider = link.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);

            link.name = name;
            link.transform.SetParent(parent, false);
            PositionConnector(link.transform, a, b);
            Tint(link, db, colorId);
        }

        // Mesh cylinder trải trục Y cục bộ trong [-1, 1] (2 đơn vị), nên scale.y = distance/2 mới phủ đúng A..B.
        private static void PositionConnector(Transform t, Vector3 a, Vector3 b)
        {
            Vector3 mid = (a + b) * 0.5f;
            mid.z += -0.2f; // nhích về phía camera cho nổi trên ball
            t.position = mid;

            Vector3 dir = a - b;
            dir.z = 0f;
            if (dir.sqrMagnitude > 0.0001f) t.up = dir.normalized;

            float distance = Vector3.Distance(a, b);
            t.localScale = new Vector3(Thickness, Mathf.Max(0.01f, distance * 0.5f), Thickness);
        }

        private static void Tint(GameObject go, ColorConfigDb db, int colorId)
        {
            if (db == null) return;
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null) return;

            var material = db.GetMainMaterial(colorId);
            if (material != null) renderer.sharedMaterial = material;
        }

        private static void Clear(MapAuthoringContext context)
        {
            foreach (var preview in context.Root.GetComponentsInChildren<ChainedGroupPreview>(true))
            {
                if (preview != null) Object.DestroyImmediate(preview.gameObject);
            }
        }

        private static void SetHideFlagsRecursively(GameObject go, HideFlags flags)
        {
            go.hideFlags = flags;
            foreach (Transform child in go.transform)
            {
                SetHideFlagsRecursively(child.gameObject, flags);
            }
        }
    }
}
