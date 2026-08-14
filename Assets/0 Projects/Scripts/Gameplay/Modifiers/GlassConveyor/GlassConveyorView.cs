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

        /// <summary>How the tunnel surface is built along the fitted spline.</summary>
        public enum RenderMode
        {
            /// <summary>Procedural half-tube. Bends perfectly at any radius; needs no art.</summary>
            Tube = 0,

            /// <summary>Extrude the SplineMesh channel art. Needs a proper tunnel-section mesh.</summary>
            ExtrudedMesh = 1,
        }

        [Header("Tunnel")]
        [Tooltip("Tube = procedural arch, bends cleanly at any radius. Extruded Mesh = the SplineMesh " +
                 "channel art, which needs a mesh with a constant cross-section along local +Z.")]
        [SerializeField] private RenderMode renderMode = RenderMode.Tube;

        [Tooltip("Optional. Left empty, these resolve from the children on first use, so reshuffling the " +
                 "art hierarchy does not break the prefab.")]
        [SerializeField] private SplineComputer tunnelSpline;
        [SerializeField] private SplineMesh tunnelMesh;
        [SerializeField] private Renderer tunnelRenderer;

        [Tooltip("Optional. Created automatically beside the spline when Render Mode is Tube.")]
        [SerializeField] private TubeGenerator tunnelTube;

        [Header("Tube Shape")]
        [Tooltip("Arc of the cross-section, in degrees. 180 = a half dome over the road, 360 = a full pipe.")]
        [SerializeField, Range(10f, 360f)] private float tubeRevolve = 180f;

        [Tooltip("Segments around the arc. 16 keeps a 180-degree dome smooth.")]
        [SerializeField, Range(3, 48)] private int tubeSides = 16;

        [Tooltip("Close the tunnel's ends. None leaves it open, which is what a road tunnel wants.")]
        [SerializeField] private TubeGenerator.CapMethod tubeCaps = TubeGenerator.CapMethod.None;

        [Tooltip("On for glass: an open half-dome shows its inside face too, and it removes any chance of " +
                 "the arc being culled away and looking invisible.")]
        [SerializeField] private bool tubeDoubleSided = true;

        [Tooltip("Flip the winding if the dome renders inside-out.")]
        [SerializeField] private bool tubeFlipFaces;

        [Tooltip("The bow / count-text group (e.g. 'Main'). Fit re-centers it over the middle of the tunnel, " +
                 "keeping its authored depth and rotation. Left empty it resolves to whichever child holds " +
                 "the count text, so the number always ends up on the road.")]
        [SerializeField] private Transform decor;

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

            MeshGenerator generator;
            float pointSize;
            float meshCenterX;

            if (renderMode == RenderMode.Tube)
            {
                ConfigureTube(widthScale);
                generator = tunnelTube;

                // The tube carries its width on its own size, and is centred by construction.
                pointSize = 1f;
                meshCenterX = 0f;
            }
            else
            {
                generator = tunnelMesh;
                pointSize = widthScale;
                meshCenterX = GlassConveyorFitter.AuthoredCenterX(tunnelMesh);
            }

            if (!GlassConveyorFitter.Fit(road, tunnelSpline, generator, startDistance, endDistance,
                    nodeCount, pointSize, depthOffset, lateralOffset, meshCenterX))
            {
                return false;
            }

            AlignDecor(road, startDistance, endDistance, depthOffset);
            return true;
        }

        public bool UsesTube => renderMode == RenderMode.Tube;

        public float AuthoredWidth
        {
            get
            {
                EnsureRefs();
                return renderMode == RenderMode.Tube ? 1f : GlassConveyorFitter.AuthoredWidth(tunnelMesh);
            }
        }


        public float WidthScaleFor(float targetWidth)
        {
            EnsureRefs();


            return renderMode == RenderMode.Tube
                ? targetWidth
                : GlassConveyorFitter.WidthScaleFor(tunnelMesh, targetWidth);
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

            if (tunnelRenderer == null && tunnelMesh != null)
            {
                tunnelRenderer = tunnelMesh.GetComponent<Renderer>();
            }

            if (renderMode == RenderMode.Tube) EnsureTube();

            if (decor == null) decor = ResolveDecor();
        }

        private void EnsureTube()
        {
            if (tunnelTube == null) tunnelTube = GetComponentInChildren<TubeGenerator>(true);

            if (tunnelTube == null)
            {
                if (tunnelSpline == null) return;
                tunnelTube = tunnelSpline.gameObject.AddComponent<TubeGenerator>();
            }

            if (tunnelTube.spline == null) tunnelTube.spline = tunnelSpline;


            if (tunnelMesh != null && tunnelMesh.enabled) tunnelMesh.enabled = false;

            if (tunnelRenderer == null) tunnelRenderer = tunnelTube.GetComponent<Renderer>();
        }

        private void ConfigureTube(float width)
        {
            if (tunnelTube == null) return;


            tunnelTube.size = width > 0f ? width : 1f;
            tunnelTube.sides = tubeSides;
            tunnelTube.capMode = tubeCaps;
            tunnelTube.revolve = tubeRevolve;
            tunnelTube.doubleSided = tubeDoubleSided;
            tunnelTube.flipFaces = tubeFlipFaces;


            tunnelTube.rotation = 180f;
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
