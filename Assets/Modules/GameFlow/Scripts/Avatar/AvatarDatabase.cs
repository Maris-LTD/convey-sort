using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public static class AvatarDatabase
    {
        private static readonly Dictionary<int, Sprite> avatars =
            new();

        private static bool initialized;

        public static void Initialize()
        {
            if (initialized)
                return;

            initialized = true;

            Sprite[] sprites = Resources.LoadAll<Sprite>("GameFlow/Avatars");

            for (int i = 0; i < sprites.Length; i++)
            {
                Sprite sprite = sprites[i];

                if (int.TryParse(
                    sprite.name,
                    out int id))
                {
                    avatars[id] = sprite;
                }
                else
                {
                    Debug.LogWarning(
                        $"Invalid avatar name: {sprite.name}");
                }
            }

            Debug.Log(
                $"Loaded {avatars.Count} avatars");
        }

        public static Sprite GetAvatar(int id)
        {
            Initialize();

            if (avatars.TryGetValue(
                id,
                out Sprite sprite))
            {
                return sprite;
            }

            Debug.LogWarning(
                $"Avatar {id} not found");

            return null;
        }

        public static Sprite RandomAvatar()
        {
            Initialize();
            
            var rand = Random.Range(1, avatars.Count + 1);
            
            return avatars.GetValueOrDefault(rand);
        }
    }
}