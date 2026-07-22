using System.Collections.Generic;
using BallSort.GameData;
using Dreamteck.Splines;
using UnityEngine;

namespace BallSort.Gameplay.Board
{
    public class PathTrack : MonoBehaviour
    {
        [SerializeField] private GameObject startPoint;
        [SerializeField] private GameObject endPoint;
        [SerializeField] private SplineComputer splineComputer;
        [SerializeField] private MeshGenerator pathGenerator;

        public void Setup(List<NodeOnPathData> points, bool isClosed)
        {
            startPoint.transform.localPosition = new Vector3(points[0].position.x, points[0].position.y, startPoint.transform.localPosition.z);
            endPoint.transform.localPosition = new Vector3(points[^1].position.x, points[^1].position.y, endPoint.transform.localPosition.z);
            
            int k = points.Count;
            
            SplinePoint[] pathPoints = new SplinePoint[k];

            for (int i = 0; i < k; i++)
            {
                pathPoints[i] = new SplinePoint
                {
                    position = new Vector3(points[i].position.x, points[i].position.y, points[i].position.z),
                    tangent = new Vector3(points[i].tangent1.x, points[i].tangent1.y, points[i].tangent1.z),
                    tangent2 = new Vector3(points[i].tangent2.x, points[i].tangent2.y, points[i].tangent2.z),
                    size = 1f,
                    color = Color.white,
                    normal = Vector3.forward,
                    type = SplinePoint.Type.SmoothMirrored
                };
            }
            
            splineComputer.SetPoints(pathPoints);

            var startForward = pathPoints[1].position - pathPoints[0].position;
            var endForward = pathPoints[^2].position - pathPoints[^1].position;
            var startUpward = Vector3.Cross(startForward, Vector3.forward);
            var endUpward = Vector3.Cross(endForward, Vector3.forward);
            
            startPoint.transform.rotation = Quaternion.LookRotation(startForward, startUpward);
            endPoint.transform.rotation = Quaternion.LookRotation(endForward, endUpward);
            
            if (isClosed)
            {
                splineComputer.Close();
                startPoint.gameObject.SetActive(false);
                endPoint.gameObject.SetActive(false);
            }
            else
            {
                splineComputer.Break();
                startPoint.gameObject.SetActive(true);
                endPoint.gameObject.SetActive(true);
            }

            splineComputer.RebuildImmediate();
            pathGenerator.RebuildImmediate();

            int inSplinesLayer = LayerMask.NameToLayer("InSplines");
            if (inSplinesLayer != -1)
            {
                SetLayerRecursively(gameObject, inSplinesLayer);
            }
        }

        public float Length()
        {
            return splineComputer.CalculateLength();
        }

        public SplineComputer SplineComputer => splineComputer;

        public bool IsClosed => splineComputer != null && splineComputer.isClosed;


        #region  Testing

        [Header("Testing")]
        [SerializeField] private List<NodeOnPathData> nodes = new List<NodeOnPathData>();
        [SerializeField] private bool testClosed;
        
        [ContextMenu("Setup")]
        public void Setup()
        {
            Setup(nodes, testClosed);
        }

        #endregion
        
        
        
        
        private void SetLayerRecursively(GameObject obj, int newLayer)
        {
            obj.layer = newLayer;
            foreach (Transform child in obj.transform)
            {
                SetLayerRecursively(child.gameObject, newLayer);
            }
        }
    }
}