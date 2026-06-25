using BallSort.GameData;

namespace BallSort.MapTool.Editor
{
    /// <summary>Builds/writes a <see cref="LevelData"/> from the authored map. (DIP for the window.)</summary>
    public interface ILevelExportService
    {
        LevelData BuildLevelData(MapAuthoringContext context);

        /// <summary>Serializes + gzip-compresses the level and writes it to folder/fileName(.txt).</summary>
        bool Export(MapAuthoringContext context, string folderPath, string fileName);
    }

    /// <summary>Rebuilds the authored map in the scene from a serialized level (round-trip).</summary>
    public interface ILevelImportService
    {
        /// <summary>Decompresses + deserializes the gzip text and rebuilds paths/holders/movers/light.</summary>
        bool LoadIntoScene(MapAuthoringContext context, string compressedText);
    }
}
