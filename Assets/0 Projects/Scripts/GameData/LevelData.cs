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
        public float speedMoving = 8f;
        public float defaultOutOfDuration;
        public LevelType levelType = LevelType.Normal;
        public List<HolderData> holders;
        public List<HolderData> continueHolders;

        public List<TrackData> pathData;
        public LightData lightData;
        
        public List<CamouflageData> camouflageData;

        public List<GlassConveyorData> glassConveyors;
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
        public int extraNumber;
        public float scale;
        public Vector3Data position;
    }

}