using UnityEngine;

namespace Games.Modules.GameFlow
{
    [CreateAssetMenu(menuName = "RewardFly/Reward Definition", fileName = "RewardDefinition")]
    public class RewardDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private RectTransform prefab;
        [SerializeField] private int poolPreload = 20;

        [Header("Spawn")]
        [SerializeField] private RewardSpawnMode spawnMode = RewardSpawnMode.MultipleCapped;
        [SerializeField] private int maxSpawnCount = 20;

        [Header("Motion")]
        [SerializeField] private FlyMotionType motion = FlyMotionType.Bezier;
        [SerializeField] private float scatterRadius = 300f;
        [SerializeField] private float scatterDuration = 0.4f;
        [SerializeField] private float flyDuration = 0.9f;
        [SerializeField] private float perItemDelay = 0.05f;
        [SerializeField] private AnimationCurve flyCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private float parabolaHeight = 300f;

        public string Id => id;
        public RectTransform Prefab => prefab;
        public int PoolPreload => poolPreload;
        public RewardSpawnMode SpawnMode => spawnMode;
        public int MaxSpawnCount => maxSpawnCount;
        public FlyMotionType Motion => motion;
        public float ScatterRadius => scatterRadius;
        public float ScatterDuration => scatterDuration;
        public float FlyDuration => flyDuration;
        public float PerItemDelay => perItemDelay;
        public AnimationCurve FlyCurve => flyCurve;
        public float ParabolaHeight => parabolaHeight;
    }
}
