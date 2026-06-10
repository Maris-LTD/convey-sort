using System;
using System.Reflection;

namespace MNV
{
    public static class PopupUtility
    {
        public static string GetPopupPath(Type type)
        {
            var attribute =
                type.GetCustomAttribute<PopupPathAttribute>();

            if (attribute == null)
            {
                throw new Exception(
                    $"{type.Name} missing PopupPathAttribute");
            }

            return attribute.Path;
        }
    }
}