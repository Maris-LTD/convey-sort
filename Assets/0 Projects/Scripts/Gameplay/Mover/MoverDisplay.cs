using UnityEngine;
using VcGame.GameData;

namespace VcGame.Gameplay
{
    public class MoverDisplay : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private GameObject outline;
        
        [SerializeField] private ColorConfigDb colorConfigDb;
        
        public void SetUp(MoverData data)
        {
            var color = colorConfigDb.GetColor(data.colorId);
            spriteRenderer.color = color;
            
            ChangeClickableVisual(false);
        }

        public void ChangeClickableVisual(bool canInteract)
        {
            outline.SetActive(canInteract);
        }
    }
}