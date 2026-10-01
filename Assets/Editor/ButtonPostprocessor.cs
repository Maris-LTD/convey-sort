using Games.Core.Ui;
using MNV;
using UnityEditor;
using UnityEngine.UI;

namespace MNV
{
    [InitializeOnLoad]
    public static class ButtonPostprocessor
    {
        static ButtonPostprocessor()
        {
            ObjectFactory.componentWasAdded += OnComponentAdded;
        }

        private static void OnComponentAdded(UnityEngine.Component component)
        {
            if (component is Button button)
            {
                if (!button.TryGetComponent<MyButton>(out _))
                {
                    button.gameObject.AddComponent<MyButton>();
                }
            }
        }
    }
}