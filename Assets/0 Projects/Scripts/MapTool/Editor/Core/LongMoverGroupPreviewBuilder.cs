using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Spawns one connector preview per Long pair (leader + follower), mirroring how MoverAuthoringService
    /// rebuilds Frozen group views. Uses the real capsule prefab (<c>Resources/Mechanics/LongMover</c>) when
    /// it exists; otherwise builds a procedural cylinder so the pairing is visible before the art is authored.
    /// </summary>
    public static class LongMoverGroupPreviewBuilder
    {
        private const string PrefabPath = "Mechanics/LongMover";
        private const float Thickness = 0.28f;

        public static void Rebuild(MapAuthoringContext context)
        {
            if (context == null || context.Root == null) return;

            Clear(context);

            var leader = new Dictionary<int, MoverView>();
            var follower = new Dictionary<int, MoverView>();
            var colorByGroup = new Dictionary<int, int>();

            foreach (var entry in context.Holders)
            {
                if (entry?.view == null) continue;
                foreach (var preview in entry.view.GetComponentsInChildren<MoverPreview>())
                {
                    int i = preview.index;
                    if (i < 0 || i >= entry.movers.Count) continue;
                    LongMoverConfig lm = null;
                    foreach (var mod in entry.movers[i].AllModifiers())
                    {
                        if (mod is LongMoverConfig found) { lm = found; break; }
                    }
                    if (lm == null) continue;

                    var moverView = preview.GetComponent<MoverView>();
                    if (moverView == null) continue;

                    if (lm.role == LongPairRole.Leader) leader[lm.groupId] = moverView;
                    else follower[lm.groupId] = moverView;
                    colorByGroup[lm.groupId] = entry.movers[i].colorId;
                }
            }

            var prefab = Resources.Load<GameObject>(PrefabPath);

            foreach (var kv in leader)
            {
                if (!follower.TryGetValue(kv.Key, out var f)) continue;
                int color = colorByGroup.TryGetValue(kv.Key, out var c) ? c : -1;
                Spawn(context, kv.Key, kv.Value, f, color, prefab);
            }
        }

        private static void Spawn(MapAuthoringContext context, int groupId, MoverView leader, MoverView follower,
            int colorId, GameObject prefab)
        {
            GameObject go;

            if (prefab != null)
            {
                go = Object.Instantiate(prefab, context.Root);
                var view = go.GetComponent<LongMoverView>();
                if (view != null) view.Bind(leader, follower);
                else PositionConnector(go.transform, leader.transform.position, follower.transform.position, false);
            }
            else
            {
                go = BuildProceduralConnector();
                go.transform.SetParent(context.Root, false);
                PositionConnector(go.transform, leader.transform.position, follower.transform.position, true);
                Tint(go, context.ColorConfigDb, colorId);
            }

            go.name = $"LongGroup_{groupId}";
            go.AddComponent<LongMoverGroupPreview>();
            SetHideFlagsRecursively(go, HideFlags.DontSave);
        }

        private static GameObject BuildProceduralConnector()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            var collider = go.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
            return go;
        }

        // Cylinder mesh spans local Y in [-1, 1] (2 units), so scale.y = distance/2 makes it span exactly A..B.
        private static void PositionConnector(Transform t, Vector3 a, Vector3 b, bool stretch)
        {
            Vector3 mid = (a + b) * 0.5f;
            mid.z += -0.2f; // nudge toward camera so it reads over the balls
            t.position = mid;

            Vector3 dir = a - b;
            dir.z = 0f;
            if (dir.sqrMagnitude > 0.0001f) t.up = dir.normalized;

            if (stretch)
            {
                float dist = Vector3.Distance(a, b);
                t.localScale = new Vector3(Thickness, Mathf.Max(0.01f, dist * 0.5f), Thickness);
            }
        }

        private static void Tint(GameObject go, ColorConfigDb db, int colorId)
        {
            if (db == null) return;
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null) return;

            var mat = db.GetMainMaterial(colorId);
            if (mat != null) renderer.sharedMaterial = mat;
        }

        private static void Clear(MapAuthoringContext context)
        {
            foreach (var preview in context.Root.GetComponentsInChildren<LongMoverGroupPreview>(true))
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
