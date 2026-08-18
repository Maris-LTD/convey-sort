using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;
using Dreamteck.Splines;
using UnityEngine;

namespace BallSort.Utils
{
    public class MapExtractor : MonoBehaviour
    {
        [SerializeField] private List<SplineComputer> pathTracks;
        [SerializeField] private List<Transform> holders;
        [SerializeField] private float width;
        [SerializeField] private float height;
        [SerializeField] private int moveDir;
        [SerializeField] private int number;
        [SerializeField] private int extraNumber;
        [SerializeField] private GameObject lightObject;

        [SerializeField] private GameplayBoostrap gameplayBoostrap;
        
        [ContextMenu("Extract Map")]
        public void ExtractMap()
        {
            LightData lightData = new LightData()
            {
                number = number,
                extraNumber = extraNumber,
                position =  new Vector3Data(),
            };

            List<HolderData> holdersData = new List<HolderData>();
            
            foreach (var holder in holders)
            {
                var holderData = new HolderData()
                {
                    linkedTrack =  0,
                    position =  new Vector3Data()
                    {
                        x = holder.position.x,
                        y = holder.position.y,
                        z = holder.position.z,
                    },
                    rotation = (int)holder.transform.eulerAngles.z
                };
                
                holdersData.Add(holderData);

                List<MoverData> movers = new List<MoverData>();
                var moverContainer = holder.GetChild(holder.childCount - 1);
                var moverRenderers = moverContainer.GetComponentsInChildren<Renderer>();
                foreach (var r in moverRenderers)
                {
                    Debug.Log(r.sharedMaterial.name);
                    var colorId = int.Parse(r.sharedMaterial.name);
                    movers.Add(new MoverData()
                    {
                        colorId = colorId,
                    });
                }
                
                holderData.movers = movers;
            }

            List<TrackData> tracks = new List<TrackData>();
            
            int counter = 0;
            foreach (var pathTrack in pathTracks)
            {
                bool isClosed = pathTrack.isClosed;
                int id = counter;
                List<NodeOnPathData> nodes = new List<NodeOnPathData>();

                foreach (var point in pathTrack.GetPoints())
                {
                    var node = new NodeOnPathData()
                    {
                        position = new Vector3Data()
                            { x = point.position.x, y = point.position.y, z = point.position.z },
                        tangent1 = new Vector3Data() { x = point.tangent.x, y = point.tangent.y, z = point.tangent.z },
                        tangent2 = new Vector3Data()
                            { x = point.tangent2.x, y = point.tangent2.y, z = point.tangent2.z },
                    };
                    
                    nodes.Add(node);
                }
                
                var track = new TrackData()
                {
                    isClosed = isClosed,
                    nodes =  nodes,
                    trackId = id
                };
                
                tracks.Add(track);
            }

            LevelData levelData = new LevelData()
            {
                width = width,
                height = height,
                moveDir = moveDir,
                holders = holdersData,
                pathData = tracks,
                lightData = lightData,
            };
            
            gameplayBoostrap.LevelData = levelData;
        }
    }
}