using BallSort.Global;
using Electron.Eject;
using UnityEngine;
using UnityEngine.Events;

namespace BallSort.Gameplay
{
    public class FXSpawner : MonoBehaviour
    {
        [SerializeField] private ParticleSystem vfxPrefab;
        [SerializeField] private Transform thisParent;
        [SerializeField] private float delay;

        [SerializeField] private UnityEvent onSpawnFx;
        
        [Inject] private readonly IVfxSpawnService _vfxSpawnService;
        
        
        private float _nextSpawnTime;

        public void SpawnVFX()
        {
            if (Time.time < _nextSpawnTime) return;
            _nextSpawnTime = Time.time + delay;

            var pos = thisParent.transform.position;
            var rot = thisParent.transform.rotation;
            _vfxSpawnService.Play(vfxPrefab.gameObject, pos, rot, thisParent.transform);
            onSpawnFx?.Invoke();
        }
    }
}