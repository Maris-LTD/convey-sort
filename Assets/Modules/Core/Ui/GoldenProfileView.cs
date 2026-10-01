using Electron.Eject;
using Games.Core.Services;
using TMPro;
using UnityEngine;

namespace Games.Core.Ui
{
    public class GoldenProfileView : MonoBehaviour
    {
        [SerializeField] private GameObject[] goldenObjects;
        [SerializeField] private GameObject[] normalObjects;
        [SerializeField] private TMP_Text[] nameTexts;
        [SerializeField] private Color goldenNameColor = new Color(1f, 0.8f, 0.2f, 1f);
        [SerializeField] private Material goldenNameMaterial;
        [SerializeField] private bool isPlayer = true;

        [Inject] private readonly IGameUserData _userData;

        private Color[] _normalColors;
        private Material[] _normalMaterials;
        private bool _goldenApplied;

        public bool IsGolden => isPlayer && _userData != null && _userData.HasGoldenProfile;

        private void OnEnable()
        {
            if (_userData != null)
                _userData.OnProfileStyleChange += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (_userData != null)
                _userData.OnProfileStyleChange -= Refresh;
        }

        public void SetIsPlayer(bool value)
        {
            isPlayer = value;
            Refresh();
        }

        public void Refresh()
        {
            bool golden = IsGolden;
            SetObjectsActive(goldenObjects, golden);
            SetObjectsActive(normalObjects, !golden);

            if (golden)
                ApplyGoldenName();
            else
                RestoreNormalName();
        }

        private void ApplyGoldenName()
        {
            if (nameTexts == null)
                return;

            if (_normalColors == null || _normalColors.Length != nameTexts.Length)
            {
                _normalColors = new Color[nameTexts.Length];
                _normalMaterials = new Material[nameTexts.Length];
            }

            for (int i = 0; i < nameTexts.Length; i++)
            {
                TMP_Text text = nameTexts[i];
                if (text == null)
                    continue;

                if (!_goldenApplied)
                {
                    _normalColors[i] = text.color;
                    _normalMaterials[i] = text.fontSharedMaterial;
                }

                text.color = goldenNameColor;
                if (goldenNameMaterial != null)
                    text.fontSharedMaterial = goldenNameMaterial;
            }

            _goldenApplied = true;
        }

        private void RestoreNormalName()
        {
            if (!_goldenApplied || nameTexts == null)
                return;

            for (int i = 0; i < nameTexts.Length; i++)
            {
                TMP_Text text = nameTexts[i];
                if (text == null)
                    continue;

                text.color = _normalColors[i];
                if (goldenNameMaterial != null && _normalMaterials[i] != null)
                    text.fontSharedMaterial = _normalMaterials[i];
            }

            _goldenApplied = false;
        }

        private static void SetObjectsActive(GameObject[] targets, bool active)
        {
            if (targets == null)
                return;

            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] != null)
                    targets[i].SetActive(active);
            }
        }
    }
}
