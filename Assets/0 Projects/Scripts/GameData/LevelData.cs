using System;
using System.Collections.Generic;
using BallSort.Gameplay;

namespace BallSort.GameData
{
    public enum LevelType
    {
        Normal,
        Hard,
        SuperHard
    }

    [Serializable]
    public class LevelData
    {
        public float width;
        public float height;
        public int moveDir;
        public float speedMoving = 10f;
        public LevelType levelType = LevelType.Normal;
        public List<HolderData> holders;
        public List<HolderData> continueHolders;

        public List<TrackData> pathData;
        public LightData lightData;
        
        public List<CamouflageData> camouflageData;
        
    }

    [Serializable]
    public class MoverData
    {
        public int colorId;
        public string metaData;
    }

    [Serializable]
    public class HolderData
    {
        public int linkedTrack;
        public Vector3Data position;
        public int rotation;
        public bool flipped;
        public int width = 2;
        public int height = 4;
        public List<MoverData> movers = new();
        public string metaData;
    }

    [Serializable]
    public class TrackData
    {
        public int trackId;
        public List<NodeOnPathData> nodes = new List<NodeOnPathData>();
        public bool isClosed;
    }

    [Serializable]
    public class NodeOnPathData
    {
        public Vector3Data position;
        public Vector3Data tangent1;
        public Vector3Data tangent2;
    }

    [Serializable]
    public class Vector3Data
    {
        public float x;
        public float y;
        public float z;
    }

    [Serializable]
    public class LightData
    {
        public int number;
        public Vector3Data position;
    }

    /// <summary>
    /// Bảng lộ diện của một màu ngụy trang, khoá bằng chính màu đó (<see cref="colorId"/> — mỗi màu camo
    /// chỉ xuất hiện một lần trong level). Camo ball chơi như ball thường mang màu này; khi một holder
    /// được lấp đầy toàn camo ball màu này thì các ball trong đó nhận entry theo đúng thứ tự
    /// <see cref="ballRevealData"/>, không gắn với ball hay holder cụ thể nào.
    /// </summary>
    [Serializable]
    public class CamouflageData
    {
        public int colorId;

        // Lần hoàn thành giả (holder đầy camo ball) có tính là một lần hoàn thành holder không —
        // Frozen đếm tan băng, GlassRoom/Container mở khoá đều dựa vào đó.
        public bool countsAsCompletion;

        public List<BallRevealData>  ballRevealData;
    }

    [Serializable]
    public class BallRevealData
    {
        public int colorId;

        // Chỉ None/Hidden/Star: ba mechanic không tham số nên biểu diễn được bằng đúng enum này.
        public MechanicType mechanicType;
    }
}