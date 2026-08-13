using System.Collections.Generic;
using Dreamteck.Splines;
using UnityEngine;

namespace BallSort.Gameplay
{
    public static class GlassConveyorFitter
    {
        private const int MinPoints = 2;
        private const int MaxPoints = 96;

        private const float FlatnessTolerance = 0.04f;

        private const int MaxSubdivisionDepth = 7;


        public const float DefaultDepthOffset = 0f;


        public static bool Fit(RoadSampler road, SplineComputer target, MeshGenerator generator,
            double startDistance, double endDistance, int nodeCount = 0, float pointSize = 1f,
            float depthOffset = DefaultDepthOffset, float lateralOffset = 0f,
            float meshCenterX = 0f)
        {
            if (target == null || road == null || !road.IsValid) return false;

            double span = SpanOf(road, startDistance, endDistance);
            if (span <= 0.001) return false;

            var distances = BuildDistances(road, startDistance, span, nodeCount);
            if (distances.Count < MinPoints) return false;

            var points = new SplinePoint[distances.Count];
            Transform targetTransform = target.transform;
            float size = pointSize > 0f ? pointSize : 1f;

            float lateral = -meshCenterX * size + lateralOffset;

            for (int i = 0; i < distances.Count; i++)
            {
                if (!road.TryEvaluateSample(distances[i], out SplineSample sample)) return false;

                Vector3 world = sample.position + Vector3.forward * depthOffset + sample.right * lateral;
                var point = new SplinePoint(targetTransform.InverseTransformPoint(world));

                point.normal = targetTransform.InverseTransformDirection(sample.up);

                point.size = size;

                points[i] = point;
            }

            target.type = Spline.Type.CatmullRom;
            target.SetPoints(points, SplineComputer.Space.Local);
            target.Break();


            target.RebuildImmediate();
            if (generator != null) generator.RebuildImmediate();
            return true;
        }

  
        public static List<double> BuildDistances(RoadSampler road, double startDistance, double span,
            int nodeCount)
        {
            var distances = new List<double>();

            // Explicit count: even spacing, the predictable escape hatch when a designer wants control.
            if (nodeCount >= MinPoints)
            {
                int count = Mathf.Min(nodeCount, MaxPoints);
                for (int i = 0; i < count; i++)
                {
                    distances.Add(startDistance + span * ((double)i / (count - 1)));
                }
                return distances;
            }

            double endDistance = startDistance + span;
            if (!road.TryEvaluate(startDistance, out Vector3 startPos) ||
                !road.TryEvaluate(endDistance, out Vector3 endPos))
            {
                return distances;
            }

            distances.Add(startDistance);
            Subdivide(road, startDistance, endDistance, startPos, endPos, distances, 0);
            distances.Add(endDistance);
            return distances;
        }


        private static void Subdivide(RoadSampler road, double d0, double d1, Vector3 p0, Vector3 p1,
            List<double> distances, int depth)
        {
            if (depth >= MaxSubdivisionDepth || distances.Count >= MaxPoints - 1) return;

            double dm = (d0 + d1) * 0.5;
            if (!road.TryEvaluate(dm, out Vector3 pm)) return;

            // How far the road bows away from the straight line between the ends. Flat enough => no node.
            Vector3 chordMid = (p0 + p1) * 0.5f;
            if ((pm - chordMid).sqrMagnitude <= FlatnessTolerance * FlatnessTolerance) return;

            Subdivide(road, d0, dm, p0, pm, distances, depth + 1);
            distances.Add(dm);
            Subdivide(road, dm, d1, pm, p1, distances, depth + 1);
        }

        public static double SpanOf(RoadSampler road, double startDistance, double endDistance)
        {
            if (road == null || !road.IsValid) return 0.0;

            double span = (endDistance - startDistance) % road.TotalLength;
            if (span < 0) span += road.TotalLength;
            return span;
        }

        public static float WidthScaleFor(SplineMesh mesh, float targetWidth)
        {
            float authored = AuthoredWidth(mesh);
            return authored > 0.0001f ? targetWidth / authored : 0f;
        }

        public static float MinBendRadius(RoadSampler road, double startDistance, double endDistance,
            int samples = 64)
        {
            if (road == null || !road.IsValid || samples < 3) return float.PositiveInfinity;

            double span = SpanOf(road, startDistance, endDistance);
            if (span <= 0.001) return float.PositiveInfinity;

            float min = float.PositiveInfinity;
            Vector3 a = default, b = default;

            for (int i = 0; i < samples; i++)
            {
                double distance = startDistance + span * ((double)i / (samples - 1));
                if (!road.TryEvaluate(distance, out Vector3 c)) continue;

                if (i >= 2)
                {
                    float radius = Circumradius(a, b, c);
                    if (radius > 0f && radius < min) min = radius;
                }

                a = b;
                b = c;
            }

            return min;
        }

        public static float MaxSafeWidth(float bendRadius) =>
            float.IsPositiveInfinity(bendRadius) ? float.PositiveInfinity : bendRadius * 2f;

        // Radius of the circle through three points: side lengths over four times the triangle area.
        private static float Circumradius(Vector3 a, Vector3 b, Vector3 c)
        {
            float ab = Vector3.Distance(a, b);
            float bc = Vector3.Distance(b, c);
            float ca = Vector3.Distance(c, a);

            float area = Vector3.Cross(b - a, c - a).magnitude * 0.5f;
            if (area < 1e-6f) return float.PositiveInfinity; // collinear: straight

            return ab * bc * ca / (4f * area);
        }

        /// <summary>Cross-section width of the channel mesh at point size 1, in world units.</summary>
        public static float AuthoredWidth(SplineMesh mesh)
        {
            // The extrude zeroes local Z (that is the along-path axis), so X is the cross-section width.
            return TryGetSectionBounds(mesh, out Bounds bounds, out float scaleX)
                ? bounds.size.x * scaleX
                : 0f;
        }

        public static float AuthoredCenterX(SplineMesh mesh)
        {
            return TryGetSectionBounds(mesh, out Bounds bounds, out float scaleX)
                ? bounds.center.x * scaleX
                : 0f;
        }

        public readonly struct SectionReport
        {
            public readonly int RingCount;
            public readonly float Length;
            public readonly float MaxRingGap;
            public readonly float Width;
            public readonly float CenterX;

            public float MaxRingGapFraction => Length > 0.0001f ? MaxRingGap / Length : 0f;
            public bool IsExtrudable => RingCount >= 4 && MaxRingGapFraction <= MaxHealthyGapFraction;

            public SectionReport(int ringCount, float length, float maxRingGap, float width, float centerX)
            {
                RingCount = ringCount;
                Length = length;
                MaxRingGap = maxRingGap;
                Width = width;
                CenterX = centerX;
            }
        }

        /// <summary>A ringless stretch beyond this share of the mesh cannot bend and shows as a gap.</summary>
        public const float MaxHealthyGapFraction = 0.15f;

        public static SectionReport InspectSection(SplineMesh mesh)
        {
            if (!TryGetSectionBounds(mesh, out Bounds bounds, out float scaleX))
            {
                return new SectionReport(0, 0f, 0f, 0f, 0f);
            }

            var groups = mesh.GetChannel(0).GetMesh(0).vertexGroups;
            int count = groups?.Count ?? 0;

            // vertexGroups is kept sorted by value (GroupVertices inserts in order), so consecutive
            // differences are the ring spacings.
            float maxGap = 0f;
            for (int i = 1; i < count; i++)
            {
                float gap = Mathf.Abs(groups[i].value - groups[i - 1].value);
                if (gap > maxGap) maxGap = gap;
            }

            return new SectionReport(count, bounds.size.z, maxGap, bounds.size.x * scaleX,
                bounds.center.x * scaleX);
        }

        private static bool TryGetSectionBounds(SplineMesh mesh, out Bounds bounds, out float scaleX)
        {
            bounds = default;
            scaleX = 0f;

            if (mesh == null || mesh.GetChannelCount() == 0) return false;

            var channel = mesh.GetChannel(0);
            if (channel == null || channel.GetMeshCount() == 0) return false;

            var definition = channel.GetMesh(0);
            if (definition?.mesh == null) return false;

            bounds = definition.mesh.bounds;
            scaleX = Mathf.Abs(definition.scale.x);
            return true;
        }
    }
}
