using System;
using DG.Tweening;
using Dreamteck.Splines;
using TMPro;
using UnityEngine;

namespace BallSort.Gameplay
{
    /// <summary>
    /// The glass tunnel visual. Inherits the count text and unlock plumbing from
    /// <see cref="GlassRoomView"/> and adds the two things that are specific to it: stretching its
    /// spline mesh across a stretch of road, and a fade+scale open FX (this prefab has no Animator).
    /// </summary>
    public class GlassConveyorView : GlassRoomView
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [Header("Tunnel")]
        [Tooltip("Optional. Left empty, these resolve from the children on first use, so reshuffling the " +
                 "art hierarchy does not break the prefab.")]
        [SerializeField] private SplineComputer tunnelSpline;
        [SerializeField] private SplineMesh tunnelMesh;
        [SerializeField] private Renderer tunnelRenderer;

        [Tooltip("The bow / count-text group (e.g. 'Main'). Fit re-centers it over the middle of the tunnel, " +
                 "keeping its authored depth and rotation. Left empty it resolves to whichever child holds " +
                 "the count text, so the number always ends up on the road.")]
        [SerializeField] private Transform decor;

        [Header("Ends")]
        [Tooltip("Art dropped on the tunnel's mouths. Fit snaps each one onto its end of the fitted spline " +
                 "and turns it to face along the road, using the road's up as the roll reference.")]
        [SerializeField] private Transform startCap;
        [SerializeField] private Transform endCap;

        [Tooltip("Off: both caps point the way the road runs. On: each cap points away from the tunnel, " +
                 "so mouth art mirrors itself at the two ends.")]
        [SerializeField] private bool capsFaceOutward;

        [Tooltip("Slide each cap along the road, away from the tunnel when positive. Use it to sink the " +
                 "mouth art into the glass or to pull it clear.")]
        [SerializeField] private float capDistanceOffset;

        [Header("Open FX")]
        [SerializeField] private float openDuration = 0.35f;
        [SerializeField] private Ease openEase = Ease.InBack;

        private Sequence _openSequence;
        private Material _tunnelMaterial;
        private Vector3 _baseScale = Vector3.one;
        private bool _baseScaleCaptured;


        public bool Fit(RoadSampler road, double startDistance, double endDistance, int nodeCount = 0,
            float widthScale = 1f, float depthOffset = GlassConveyorFitter.DefaultDepthOffset,
            float lateralOffset = 0f)
        {
            EnsureRefs();

            if (!GlassConveyorFitter.Fit(road, tunnelSpline, tunnelMesh, startDistance, endDistance,
                    nodeCount, widthScale, depthOffset, lateralOffset,
                    GlassConveyorFitter.AuthoredCenterX(tunnelMesh)))
            {
                return false;
            }

            AlignDecor(road, startDistance, endDistance, depthOffset);
            AlignCaps();
            return true;
        }

        public float AuthoredWidth
        {
            get
            {
                EnsureRefs();
                return GlassConveyorFitter.AuthoredWidth(tunnelMesh);
            }
        }


        public float WidthScaleFor(float targetWidth)
        {
            EnsureRefs();
            return GlassConveyorFitter.WidthScaleFor(tunnelMesh, targetWidth);
        }


        public float AuthoredCenterX
        {
            get
            {
                EnsureRefs();
                return GlassConveyorFitter.AuthoredCenterX(tunnelMesh);
            }
        }

        /// <summary>Whether the channel mesh can actually be extruded along a curve, and why not.</summary>
        public GlassConveyorFitter.SectionReport InspectSection()
        {
            EnsureRefs();
            return GlassConveyorFitter.InspectSection(tunnelMesh);
        }


        private void AlignDecor(RoadSampler road, double startDistance, double endDistance, float depthOffset)
        {
            if (decor == null || decor.parent == null) return;

            double span = GlassConveyorFitter.SpanOf(road, startDistance, endDistance);
            if (!road.TryEvaluate(startDistance + span * 0.5, out Vector3 mid)) return;

            decor.position = mid + Vector3.forward * depthOffset;
        }

        private void AlignCaps()
        {
            if (tunnelSpline == null || (startCap == null && endCap == null)) return;

            PlaceCap(startCap, tunnelSpline.Evaluate(0.0), -1f);
            PlaceCap(endCap, tunnelSpline.Evaluate(1.0), 1f);
        }

        // outwardSign points away from the tunnel: back off the start node, on past the end node.
        private void PlaceCap(Transform cap, SplineSample sample, float outwardSign)
        {
            if (cap == null) return;

            Vector3 along = sample.forward;
            if (along.sqrMagnitude < 0.0001f) return;

            Vector3 up = sample.up.sqrMagnitude > 0.0001f ? sample.up : Vector3.back;
            Vector3 facing = capsFaceOutward ? along * outwardSign : along;

            cap.SetPositionAndRotation(
                sample.position + along * (outwardSign * capDistanceOffset),
                Quaternion.LookRotation(facing, up));
        }

        /// <summary>The tunnel's own spline, so the map tool can list/frame its nodes like a path's.</summary>
        public SplineComputer TunnelSpline
        {
            get
            {
                EnsureRefs();
                return tunnelSpline;
            }
        }

        public override void SetUp(int requiredCompletions)
        {
            base.SetUp(requiredCompletions);
            EnsureRefs();


            CaptureBaseScale();
            _openSequence?.Kill();
            _openSequence = null;
            transform.localScale = _baseScale;
            SetTunnelAlpha(1f);
        }

        public override void Open(Action onComplete = null)
        {
            CaptureBaseScale();
            _openSequence?.Kill();

            _openSequence = DOTween.Sequence();
            _openSequence.Join(transform.DOScale(Vector3.zero, openDuration).SetEase(openEase));

            Material material = ResolveTunnelMaterial();
            if (material != null)
            {
                _openSequence.Join(DOVirtual.Float(1f, 0f, openDuration, SetTunnelAlpha));
            }

            _openSequence.OnComplete(() =>
            {
                _openSequence = null;
                onComplete?.Invoke();
            });
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _openSequence?.Kill();
            _openSequence = null;
        }


        private void EnsureRefs()
        {
            if (tunnelMesh == null) tunnelMesh = GetComponentInChildren<SplineMesh>(true);

            // Prefer the computer the mesh is actually subscribed to over a hierarchy guess.
            if (tunnelSpline == null && tunnelMesh != null) tunnelSpline = tunnelMesh.spline;
            if (tunnelSpline == null) tunnelSpline = GetComponentInChildren<SplineComputer>(true);

            if (tunnelMesh != null)
            {
                if (tunnelMesh.spline == null) tunnelMesh.spline = tunnelSpline;
                if (!tunnelMesh.enabled) tunnelMesh.enabled = true;

                if (tunnelRenderer == null) tunnelRenderer = tunnelMesh.GetComponent<Renderer>();
            }

            if (decor == null) decor = ResolveDecor();
        }


        private Transform ResolveDecor()
        {
            var text = GetComponentInChildren<TMP_Text>(true);
            if (text == null) return null;

            Transform current = text.transform;
            while (current.parent != null && current.parent != transform)
            {
                current = current.parent;
            }
            return current.parent == transform ? current : null;
        }

        private void CaptureBaseScale()
        {
            if (_baseScaleCaptured) return;
            _baseScale = transform.localScale;
            _baseScaleCaptured = true;
        }

        private void SetTunnelAlpha(float alpha)
        {
            Material material = ResolveTunnelMaterial();
            if (material == null) return;

            ApplyAlpha(material, BaseColorId, alpha);
            ApplyAlpha(material, ColorId, alpha);
        }

        private static void ApplyAlpha(Material material, int propertyId, float alpha)
        {
            if (!material.HasProperty(propertyId)) return;
            Color color = material.GetColor(propertyId);
            color.a = alpha;
            material.SetColor(propertyId, color);
        }


        private Material ResolveTunnelMaterial()
        {
            if (_tunnelMaterial != null) return _tunnelMaterial;
            if (tunnelRenderer == null || !Application.isPlaying) return null;
            _tunnelMaterial = tunnelRenderer.material;
            return _tunnelMaterial;
        }
    }
}
