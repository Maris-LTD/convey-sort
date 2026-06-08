using System;
using System.Collections.Generic;
using UnityEngine;

namespace VcGame.Gameplay
{
    [Serializable]
    public class ButtonMapping
    {
        public BoosterType type;
        public BoosterButtonView buttonView;
        public BoosterPreUseUI preUseUI;
    }
    
    public class BoosterButtonContainer : MonoBehaviour
    {
        [SerializeField] private BoosterConfigData configData;
        [SerializeField] private List<ButtonMapping> buttonMappings;

        private bool _isInitialized;

        private void Start()
        {
            if (!_isInitialized)
            {
                Initialize();
            }
        }

        public void Initialize()
        {
            if (_isInitialized) return;
            _isInitialized = true;

            if (buttonMappings == null || configData == null) return;

            foreach (var buttonMapping in buttonMappings)
            {
                var button = buttonMapping.buttonView;
                if (button != null)
                {
                    var data = configData.GetConfig(buttonMapping.type);
                    button.Initialize(buttonMapping.type, data);
                }

                if (buttonMapping.preUseUI != null)
                {
                    BoosterManager.Instance.RegisterPreUseUI(buttonMapping.type, buttonMapping.preUseUI);
                }
            }
        }
    }
}