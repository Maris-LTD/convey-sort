using MNV;
using UnityEngine;
using UnityEngine.UI;

public class RandomAvatar : MonoBehaviour
{
    [SerializeField] private Image avatar;
    
    private void OnEnable()
    {
        avatar.sprite = AvatarDatabase.RandomAvatar();
    }
}
