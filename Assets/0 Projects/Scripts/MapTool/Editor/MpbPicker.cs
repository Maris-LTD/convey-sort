using UnityEngine;

namespace Electron.Runtime
{
    // Editor preview component: gắn vào GameObject parent, mỗi child → 1 ObjectPicker
    // áp MaterialPropertyBlock theo settings từ ScriptableObject.
    //
    // ScriptableObject phải implement IMaterialPropertySettings — interface single-method
    // Set(index, mpb) cho phép SO tự quyết định set những prop nào với value gì cho index
    // hiện tại. MpbPicker chỉ làm 2 việc: (1) match child với index, (2) gọi settings.Set
    // rồi apply MPB lên mọi MeshRenderer trong subtree của child.
    //
    // Thiết kế này tách bạch: MpbPicker không biết về property names/types/values —
    // mọi knowledge ở SO. Để thêm property mới (vd Texture, Float), chỉnh SO, không
    // động MpbPicker.
    [ExecuteAlways]
    public class MpbPicker : MonoBehaviour
    {
        [SerializeField] private ScriptableObject m_scriptableObject;

        private IMaterialPropertySettings m_settings;
        private ObjectPicker[] m_objectPickers;

        private void Awake() => ResolveSettings();

        private void OnValidate()
        {
            ResolveSettings();
            // Force rebuild khi user thay SO ref hoặc edit thuộc tính → có thể đổi Count.
            m_objectPickers = null;
        }

        private void ResolveSettings()
        {
            m_settings = m_scriptableObject as IMaterialPropertySettings;
        }

        // Rebuild m_objectPickers nếu size mismatch giữa childCount và settings.Count, hoặc
        // chưa init. Mỗi child → 1 ObjectPicker bao mọi MeshRenderer trong subtree của child.
        void InitPicker()
        {
            if (m_settings == null) return;

            var childCount = transform.childCount;
            var target = Mathf.Min(childCount, m_settings.Count);

            if (m_objectPickers != null && m_objectPickers.Length == target) return;

            m_objectPickers = new ObjectPicker[target];
            for (var i = 0; i < target; i++)
            {
                var child = transform.GetChild(i);
                m_objectPickers[i] = new ObjectPicker
                {
                    meshRenderers = child.GetComponentsInChildren<MeshRenderer>(true),
                    materialPropertyBlock = new MaterialPropertyBlock(),
                };
            }
        }

        // Delegate set MPB cho settings — SO tự quyết định prop nào, value gì cho index i.
        // SetVector vs SetColor là responsibility của SO (recommend SetVector cho HDR safe).
        void UpdatePicker()
        {
            if (m_objectPickers == null || m_settings == null) return;

            for (var i = 0; i < m_objectPickers.Length; i++)
            {
                var picker = m_objectPickers[i];
                picker.materialPropertyBlock.Clear();
                m_settings.Set(i, picker.materialPropertyBlock);
                picker.Apply();
            }
        }

        private void Update()
        {
            InitPicker();
            UpdatePicker();
        }

        private class ObjectPicker
        {
            public MeshRenderer[] meshRenderers;
            public MaterialPropertyBlock materialPropertyBlock;

            public void Apply()
            {
                foreach (var meshRenderer in meshRenderers)
                {
                    meshRenderer.SetPropertyBlock(materialPropertyBlock);
                }
            }
        }
    }


    // Contract cho ScriptableObject cung cấp settings áp lên MaterialPropertyBlock.
    //   Count       — số index hợp lệ (MpbPicker dùng min với childCount).
    //   Set(i, mpb) — SO ghi mọi prop cho index i vào mpb. Recommend dùng SetVector cho
    //                 HDR color (SetColor có Unity bug sRGB convert HDR > 1 → bùng nổ).
    public interface IMaterialPropertySettings
    {
        int Count { get; }
        void Set(int index, MaterialPropertyBlock mpb);
    }
}
