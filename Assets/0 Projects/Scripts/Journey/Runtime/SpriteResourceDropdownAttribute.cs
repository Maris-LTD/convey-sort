using System;

namespace BallSort.Journey
{
    /// Dropdown chọn sprite từ một Assets folder bất kỳ.
    /// Dùng cùng SpriteResourceDropdownDrawer (Odin custom drawer).
    ///
    /// Ví dụ:
    ///   [SerializeField, SpriteResourceDropdown("Assets/Resources/UI/Journey/ChapterImage")]
    ///   private string imageIndex;
    [AttributeUsage(AttributeTargets.Field)]
    public class SpriteResourceDropdownAttribute : Attribute
    {
        public string AssetFolderPath { get; }

        public SpriteResourceDropdownAttribute(string assetFolderPath)
        {
            AssetFolderPath = assetFolderPath;
        }
    }
}
