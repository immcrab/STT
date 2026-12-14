using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace STT
{
    internal static class TungMesh
    {
        private const string Magic = "STMP";

        public static Mesh Read(Stream meshStream)
        {
            using (BinaryReader reader = new BinaryReader(meshStream))
            {
                if (new string(reader.ReadChars(4)) != Magic)
                    throw new InvalidDataException("tung.mesh has the wrong header");

                reader.ReadInt32();
                int vertexCount = reader.ReadInt32();

                Vector3[] vertices = ReadVectors(reader, vertexCount);
                Vector3[] normals = ReadVectors(reader, vertexCount);

                Vector2[] uvs = new Vector2[vertexCount];
                for (int i = 0; i < vertexCount; i++)
                    uvs[i] = new Vector2(reader.ReadSingle(), reader.ReadSingle());

                int[] triangles = new int[reader.ReadInt32()];
                for (int i = 0; i < triangles.Length; i++)
                    triangles[i] = reader.ReadInt32();

                Mesh mesh = new Mesh
                {
                    name = "Tung",
                    indexFormat = IndexFormat.UInt32,
                    vertices = vertices,
                    normals = normals,
                    uv = uvs,
                    triangles = triangles
                };
                mesh.RecalculateBounds();
                return mesh;
            }
        }

        private static Vector3[] ReadVectors(BinaryReader reader, int count)
        {
            Vector3[] vectors = new Vector3[count];
            for (int i = 0; i < count; i++)
                vectors[i] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
            return vectors;
        }
    }
}
