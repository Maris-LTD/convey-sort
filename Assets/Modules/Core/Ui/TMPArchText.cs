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

            int lineCount = Mathf.Min(textInfo.lineCount, textInfo.lineInfo.Length);
            float maxSpan = 0f;
            int referenceLine = -1;
            float referenceCenterX = 0f;
            float referenceBaseline = 0f;
            for (int l = 0; l < lineCount; l++)
            {
                if (!TryGetLineBounds(textInfo, textInfo.lineInfo[l], out float lMin, out float lMax)) continue;
                maxSpan = Mathf.Max(maxSpan, lMax - lMin);
                if (referenceLine >= 0) continue;
                referenceLine = l;
                referenceCenterX = (lMin + lMax) * 0.5f;
                referenceBaseline = textInfo.lineInfo[l].baseline;
            }

            if (referenceLine >= 0)
            {
                for (int l = referenceLine; l < lineCount; l++)
                {
                    TMP_LineInfo line = textInfo.lineInfo[l];
                    if (!TryGetLineBounds(textInfo, line, out float minX, out float maxX)) continue;

                    float spanX = Mathf.Max(0.0001f, maxX - minX);
                    float lineAngle = totalAngle * spanX / Mathf.Max(0.0001f, maxSpan);
                    Vector3 lineOffset = new Vector3((minX + maxX) * 0.5f - referenceCenterX, line.baseline - referenceBaseline, 0f);

                    int last = Mathf.Min(line.lastCharacterIndex, charCount - 1);
                    for (int i = line.firstCharacterIndex; i <= last; i++)
                        BendCharacter(textInfo, i, minX, spanX, lineAngle, safeRadius, dir, lineOffset);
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

        private static bool TryGetLineBounds(TMP_TextInfo textInfo, TMP_LineInfo line, out float minX, out float maxX)
        {
            minX = float.MaxValue;
            maxX = float.MinValue;
            int last = Mathf.Min(line.lastCharacterIndex, textInfo.characterCount - 1);
            for (int i = line.firstCharacterIndex; i <= last; i++)
            {
                TMP_CharacterInfo ci = textInfo.characterInfo[i];
                if (!ci.isVisible) continue;
                if (ci.bottomLeft.x < minX) minX = ci.bottomLeft.x;
                if (ci.topRight.x > maxX) maxX = ci.topRight.x;
            }
            return maxX >= minX;
        }

        private static void BendCharacter(TMP_TextInfo textInfo, int index, float minX, float spanX, float lineAngle, float radius, float dir, Vector3 lineOffset)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[index];
            if (!charInfo.isVisible) return;

            int vertexIndex = charInfo.vertexIndex;
            Vector3[] verts = textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;

            float xMid = (verts[vertexIndex].x + verts[vertexIndex + 2].x) * 0.5f;
            Vector3 mid = new Vector3(xMid, charInfo.baseLine, 0f);

            float charMidX = (charInfo.bottomLeft.x + charInfo.topRight.x) * 0.5f;
            float t = (charMidX - minX) / spanX;
            float angle = Mathf.Lerp(-lineAngle * 0.5f, lineAngle * 0.5f, t);

            Vector3 basePos = new Vector3(
                Mathf.Sin(angle) * radius,
                (Mathf.Cos(angle) * radius - radius) * dir,
                0f) + lineOffset;

            Matrix4x4 rot = Matrix4x4.TRS(basePos, Quaternion.Euler(0f, 0f, -angle * Mathf.Rad2Deg * dir), Vector3.one);

            for (int v = 0; v < 4; v++)
                verts[vertexIndex + v] = rot.MultiplyPoint3x4(verts[vertexIndex + v] - mid);
        }
    }
}
