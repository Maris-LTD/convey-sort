using System.Collections.Generic;
using UnityEngine;
using VcGame.GameData;

namespace VcGame.Gameplay.Board
{
    public class BoardController : MonoBehaviour
    {
        [SerializeField] private PathTrack pathTrackPrefab;
        
        public void SetupPath(List<TrackData> tracksData)
        {
            foreach (var track in tracksData)
            {
                var pathObj = GetPathTrack();
                pathObj.Setup(track.nodes, track.isClosed);
            }
        }

        private PathTrack GetPathTrack()
        {
            return Instantiate(pathTrackPrefab, transform);
        }
    }
}