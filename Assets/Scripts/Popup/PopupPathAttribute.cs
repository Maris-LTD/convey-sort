using System;

namespace MNV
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