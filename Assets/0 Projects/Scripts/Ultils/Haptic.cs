using BallSort;
using Electron.Eject;
using MNV;
using UnityEngine;
using Games.Core.Services;

public class Haptic : MonoBehaviour
{
    [SerializeField] private HapticType hapticType;

    [Inject] private readonly IGameHaptic _haptic;
    
    public void PlayHaptic()
    {
        _haptic.Play(hapticType);
    } 
}
