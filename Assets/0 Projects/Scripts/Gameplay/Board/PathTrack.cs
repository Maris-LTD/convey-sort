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

        private float _cachedLength = -1f;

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

            _cachedLength = -1f;

            int inSplinesLayer = LayerMask.NameToLayer("InSplines");
            if (inSplinesLayer != -1)
            {
                SetLayerRecursively(gameObject, inSplinesLayer);
            }
        }

        // CalculateLength walks every spline sample, and this is queried per slot per frame.
        // The spline geometry is only rebuilt in Setup, so the result is cached until then.
        public float Length()
        {
#if UNITY_EDITOR
            // Map-authoring tools read lengths while the spline is being edited without going
            // through Setup, so never serve a cached value outside play mode.
            if (!Application.isPlaying) return splineComputer.CalculateLength();
#endif
            if (_cachedLength >= 0f) return _cachedLength;

            float length = splineComputer.CalculateLength();
            if (length > 0f) _cachedLength = length;
            return length;
        }

        public SplineComputer SplineComputer => splineComputer;

        /// <summary>The road ribbon generator. Its size is the road's full width, in world units.</summary>
        public MeshGenerator PathGenerator => pathGenerator;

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