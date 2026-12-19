using System;
using System.Collections.Generic;
using UnityEngine;

namespace CampusLockdown.EditorTools
{
    /// <summary>One cross-section of a lofted tube.</summary>
    public struct Ring
    {
        public Vector3 centre;
        public float side, front;   // radii

        public Ring(float x, float y, float z, float side, float front)
        {
            centre = new Vector3(x, y, z);
            this.side = side;
            this.front = front;
        }
    }

    /// <summary>Builds smooth skinned meshes from tubes, ellipsoid patches and boxes.</summary>
    public class MeshBuilder
    {
        readonly List<Vector3> vertices = new();
        readonly List<BoneWeight> weights = new();
        readonly List<List<int>> submeshes = new() { new List<int>() };
        int submesh;

        /// <summary>Bone weighting applied to every vertex added after it is set.</summary>
        public Func<Vector3, BoneWeight> Skin = _ => new BoneWeight { weight0 = 1f };

        public static BoneWeight Blend(int a, int b, float towardsB)
        {
            towardsB = Mathf.Clamp01(towardsB);
            return new BoneWeight { boneIndex0 = a, weight0 = 1f - towardsB, boneIndex1 = b, weight1 = towardsB };
        }

        public MeshBuilder Bone(int bone)
        {
            Skin = _ => new BoneWeight { boneIndex0 = bone, weight0 = 1f };
            return this;
        }

        public MeshBuilder Sub(int index)
        {
            while (submeshes.Count <= index) submeshes.Add(new List<int>());
            submesh = index;
            return this;
        }

        int Add(Vector3 vertex)
        {
            vertices.Add(vertex);
            weights.Add(Skin(vertex));
            return vertices.Count - 1;
        }

        // Winds the triangle so that it faces away from 'inside'.
        void Triangle(int a, int b, int c, Vector3 inside)
        {
            Vector3 normal = Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]);
            if (normal.sqrMagnitude < 1e-16f) return;
            if (Vector3.Dot(normal, (vertices[a] + vertices[b] + vertices[c]) / 3f - inside) < 0f) (b, c) = (c, b);
            submeshes[submesh].Add(a);
            submeshes[submesh].Add(b);
            submeshes[submesh].Add(c);
        }

        /// <summary>A tube through the rings. 'opening' gives the half-width of a front gap at each height.</summary>
        public MeshBuilder Loft(Ring[] rings, int segments = 24, bool capStart = true, bool capEnd = true,
            Func<float, float> opening = null)
        {
            // An open front needs one extra column, because the two edges no longer meet.
            int columns = opening == null ? segments : segments + 1;
            var index = new int[rings.Length, columns];
            for (int r = 0; r < rings.Length; r++)
            {
                Vector3 axis = (rings[Mathf.Min(r + 1, rings.Length - 1)].centre - rings[Mathf.Max(r - 1, 0)].centre).normalized;
                Vector3 front = Vector3.ProjectOnPlane(Vector3.forward, axis);
                if (front.sqrMagnitude < 0.01f) front = Vector3.ProjectOnPlane(Vector3.up, axis);
                front.Normalize();
                Vector3 side = Vector3.Cross(axis, front).normalized;
                float gap = opening == null ? 0f : Mathf.Asin(Mathf.Clamp01(opening(rings[r].centre.y) / rings[r].side));
                for (int s = 0; s < columns; s++)
                {
                    float angle = gap + s * (Mathf.PI * 2f - 2f * gap) / segments;
                    index[r, s] = Add(rings[r].centre + side * (Mathf.Sin(angle) * rings[r].side) +
                                      front * (Mathf.Cos(angle) * rings[r].front));
                }
            }
            for (int r = 0; r < rings.Length - 1; r++)
            for (int s = 0; s < segments; s++)
            {
                int n = (s + 1) % columns;
                Vector3 inside = (rings[r].centre + rings[r + 1].centre) / 2f;
                Triangle(index[r, s], index[r, n], index[r + 1, n], inside);
                Triangle(index[r, s], index[r + 1, n], index[r + 1, s], inside);
            }
            if (capStart) Cap(rings[0].centre, rings[1].centre, index, 0, segments);
            if (capEnd) Cap(rings[^1].centre, rings[^2].centre, index, rings.Length - 1, segments);
            return this;
        }

        void Cap(Vector3 centre, Vector3 neighbour, int[,] index, int row, int segments)
        {
            int middle = Add(centre);
            var rim = new int[segments];
            for (int s = 0; s < segments; s++) rim[s] = Add(vertices[index[row, s]]);
            Vector3 inside = centre + (neighbour - centre).normalized * 0.01f;
            for (int s = 0; s < segments; s++) Triangle(middle, rim[s], rim[(s + 1) % segments], inside);
        }

        /// <summary>
        /// Part of an ellipsoid. Longitude 0 faces forward; latitude limits (degrees) may vary with longitude,
        /// which shapes hairlines and beards with a smooth edge.
        /// </summary>
        public MeshBuilder Ellipsoid(Vector3 centre, Vector3 radii, int columns = 24, int rows = 14,
            float lonFrom = -180f, float lonTo = 180f, Func<float, float> latFrom = null, Func<float, float> latTo = null,
            Func<Vector3, Vector3> shape = null)
        {
            var index = new int[columns + 1, rows + 1];
            bool closed = lonTo - lonFrom >= 359.9f;
            for (int c = 0; c <= columns; c++)
            {
                if (closed && c == columns)
                {
                    for (int r = 0; r <= rows; r++) index[c, r] = index[0, r];
                    continue;
                }
                float lon = Mathf.Lerp(lonFrom, lonTo, (float)c / columns);
                float low = latFrom?.Invoke(lon) ?? -90f, high = latTo?.Invoke(lon) ?? 90f;
                for (int r = 0; r <= rows; r++)
                {
                    float lat = Mathf.Lerp(low, high, (float)r / rows) * Mathf.Deg2Rad, a = lon * Mathf.Deg2Rad;
                    var point = centre + Vector3.Scale(radii,
                        new Vector3(Mathf.Cos(lat) * Mathf.Sin(a), Mathf.Sin(lat), Mathf.Cos(lat) * Mathf.Cos(a)));
                    index[c, r] = Add(shape?.Invoke(point) ?? point);
                }
            }
            for (int c = 0; c < columns; c++)
            for (int r = 0; r < rows; r++)
            {
                Triangle(index[c, r], index[c + 1, r], index[c + 1, r + 1], centre);
                Triangle(index[c, r], index[c + 1, r + 1], index[c, r + 1], centre);
            }
            return this;
        }

        public MeshBuilder Box(Vector3 centre, Vector3 size, Quaternion? rotation = null)
        {
            Quaternion turn = rotation ?? Quaternion.identity;
            Vector3 h = size / 2f;
            Vector3 P(float x, float y, float z) => centre + turn * new Vector3(x * h.x, y * h.y, z * h.z);
            void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                int i = Add(a), j = Add(b), k = Add(c), l = Add(d);
                Triangle(i, j, k, centre);
                Triangle(i, k, l, centre);
            }
            Face(P(-1, -1, -1), P(1, -1, -1), P(1, 1, -1), P(-1, 1, -1));
            Face(P(-1, -1, 1), P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1));
            Face(P(-1, -1, -1), P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1));
            Face(P(1, -1, -1), P(1, -1, 1), P(1, 1, 1), P(1, 1, -1));
            Face(P(-1, 1, -1), P(1, 1, -1), P(1, 1, 1), P(-1, 1, 1));
            Face(P(-1, -1, -1), P(1, -1, -1), P(1, -1, 1), P(-1, -1, 1));
            return this;
        }

        public Mesh Build(Matrix4x4[] bindposes = null)
        {
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.subMeshCount = submeshes.Count;
            for (int i = 0; i < submeshes.Count; i++) mesh.SetTriangles(submeshes[i], i);
            if (bindposes != null)
            {
                mesh.boneWeights = weights.ToArray();
                mesh.bindposes = bindposes;
            }
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
