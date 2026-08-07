using System.Linq;
using UnityEngine;

namespace BallSort.Gameplay
{
    public static class HolderLayers
    {
        public const string Default = "InHolder";
        public const string Locked = "InHolderLock";

        public static string Name(Holder holder)
        {
            string layer = Default;
            if (holder != null)
            {
                foreach (var mod in holder.Modifiers)
                {
                    layer = mod.GetHolderLayer(layer);
                }

                if (holder.IsHolderFocus)
                {
                    layer = Locked;
                }
            }
            return layer;
        }

        public static void Apply(GameObject root, int layer)
        {
            Apply(root, layer, null);
        }

        public static void Apply(GameObject root, int layer, params GameObject[] exception)
        {
            if (exception != null && exception.Contains(root))
            {
                return;
            }
            root.layer = layer;
            foreach (Transform child in root.transform)
            {
                Apply(child.gameObject, layer, exception);
            }
        }

        public static void Apply(GameObject root, Holder holder, params GameObject[] exception)
        {
            int layerId = LayerMask.NameToLayer(Name(holder));
            if (layerId != -1)
            {
                Apply(root, layerId, exception);
            }
        }
    }
}
