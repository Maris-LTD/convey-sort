using System;

namespace Games.Core.Ui
{
    [AttributeUsage(AttributeTargets.Class)]
    public class PopupPathAttribute : Attribute
    {
        public string Path { get; }

        public PopupPathAttribute(string path)
        {
            Path = path;
        }
    }
}