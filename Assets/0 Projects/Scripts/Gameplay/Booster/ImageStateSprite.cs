using System;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    [Serializable]
    public class ImageStateSprite
    {
        [SerializeField] private Image image;
        [SerializeField] private Sprite enabledSprite;
        [SerializeField] private Sprite disabledSprite;

        public void Apply(bool isEnabled)
        {
            if (image == null) return;

            var sprite = isEnabled ? enabledSprite : disabledSprite;
            if (sprite != null) image.sprite = sprite;
        }
    }
}
