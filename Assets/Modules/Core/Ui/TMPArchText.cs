using UnityEngine;
using TMPro;

namespace Games.Core.Ui
{
    [ExecuteAlways]
    [RequireComponent(typeof(TMP_Text))]
    public class TMPArchText : MonoBehaviour
    {
        [SerializeField] private float radius = 400f;
        [SerializeField] private float arcAngle = 120f;
        [SerializeField] private bool inverted = true;
        [SerializeField] private bool updateEveryFrame = false;

        private TMP_Text tmp;
        private float lastRadius;
        private float lastArc;
        private bool lastInverted;
        private bool isApplying;

        private void Awake()
        {
            tmp = GetComponent<TMP_Text>();
        }

        private void OnEnable()
        {
            if (tmp == null) tmp = GetComponent<TMP_Text>();
            TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);
            Apply();
        }

        private void OnDisable()
        {
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);
        }

        private void OnTextChanged(Object obj)
        {
            if (obj == tmp && !isApplying) Apply();
        }

        private void Update()
        {
            if (updateEveryFrame || SettingsDirty()) Apply();
        }

        private bool SettingsDirty()
        {
            return !Mathf.Approximately(radius, lastRadius)
                || !Mathf.Approximately(arcAngle, lastArc)
                || inverted != lastInverted;
        }

        public void SetText(string value)
        {
            if (tmp == null) tmp = GetComponent<TMP_Text>();
            tmp.text = value;
            Apply();
        }

        private void Apply()
        {
            if (tmp == null || isApplying) return;
            isApplying = true;

            tmp.ForceMeshUpdate();
            TMP_TextInfo textInfo = tmp.textInfo;
            int charCount = textInfo.characterCount;
            if (charCount == 0) { isApplying = false; return; }

            float safeRadius = Mathf.Max(1f, radius);
            float totalAngle = arcAngle * Mathf.Deg2Rad;
            float dir = inverted ? 1f : -1f;

            float minX = float.MaxValue;
            float maxX = float.MinValue;
            for (int i = 0; i < charCount; i++)
            {
                TMP_CharacterInfo ci = textInfo.characterInfo[i];
                if (!ci.isVisible) continue;
                if (ci.bottomLeft.x < minX) minX = ci.bottomLeft.x;
                if (ci.topRight.x > maxX) maxX = ci.topRight.x;
            }
            float spanX = Mathf.Max(0.0001f, maxX - minX);

            for (int i = 0; i < charCount; i++)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
                if (!charInfo.isVisible) continue;

                int vertexIndex = charInfo.vertexIndex;
                int materialIndex = charInfo.materialReferenceIndex;
                Vector3[] verts = textInfo.meshInfo[materialIndex].vertices;

                float xMid = (verts[vertexIndex].x + verts[vertexIndex + 2].x) * 0.5f;
                Vector3 mid = new Vector3(xMid, charInfo.baseLine, 0f);

                float charMidX = (charInfo.bottomLeft.x + charInfo.topRight.x) * 0.5f;
                float t = (charMidX - minX) / spanX;
                float angle = Mathf.Lerp(-totalAngle * 0.5f, totalAngle * 0.5f, t);

                Vector3 basePos = new Vector3(
                    Mathf.Sin(angle) * safeRadius,
                    (Mathf.Cos(angle) * safeRadius - safeRadius) * dir,
                    0f);

                Matrix4x4 rot = Matrix4x4.TRS(basePos, Quaternion.Euler(0f, 0f, -angle * Mathf.Rad2Deg * dir), Vector3.one);

                for (int v = 0; v < 4; v++)
                {
                    Vector3 offset = verts[vertexIndex + v] - mid;
                    verts[vertexIndex + v] = rot.MultiplyPoint3x4(offset);
                }
            }

            for (int m = 0; m < textInfo.meshInfo.Length; m++)
            {
                textInfo.meshInfo[m].mesh.vertices = textInfo.meshInfo[m].vertices;
                tmp.UpdateGeometry(textInfo.meshInfo[m].mesh, m);
            }

            lastRadius = radius;
            lastArc = arcAngle;
            lastInverted = inverted;
            isApplying = false;
        }
    }
}
