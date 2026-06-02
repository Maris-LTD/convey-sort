using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VcGame.GameData;

namespace VcGame.Gameplay.Board
{
    public class BoardController : MonoBehaviour
    {
        [SerializeField] private PathTrack pathTrackPrefab;
        
        private readonly Dictionary<int, PathTrack> _pathTracks = new ();
        
        public float Segment { get; private set; }
        
        public void SetupPath(List<TrackData> tracksData, int totalSlots)
        {
            foreach (var track in tracksData)
            {
                var pathObj = GetPathTrack();
                pathObj.Setup(track.nodes, track.isClosed);
                _pathTracks.Add(track.trackId, pathObj);
            }
            
            var totalLength = _pathTracks.Sum(x => x.Value.Length());
            Segment = totalLength / totalSlots;
        }

        public PathTrack GetPath(int pathId)
        {
            if (! _pathTracks.TryGetValue(pathId, out PathTrack pathTrack))
            {
                throw new KeyNotFoundException($"Path with id {pathId} does not exist");
            }
            
            return pathTrack;
        }

        public PathTrack GetNextPath(int pathId)
        {
            bool isFound = false;
            foreach (var pathTrack in _pathTracks)
            {
                if (isFound)
                {
                    return pathTrack.Value;
                }

                if (pathTrack.Key == pathId)
                {
                    isFound = true;
                }
            }

            if (isFound)
            {
                return _pathTracks.First().Value;
            }

            return null;
        }
        
        public int GetPathId(PathTrack pathTrack)
        {
            foreach (var pair in _pathTracks)
            {
                if (pair.Value == pathTrack)
                {
                    return pair.Key;
                }
            }
            return -1;
        }

        private PathTrack GetPathTrack()
        {
            return Instantiate(pathTrackPrefab, transform);
        }
    }
}