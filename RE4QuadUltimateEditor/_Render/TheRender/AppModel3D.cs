using System;
using System.Buffers.Binary;
using ViewerBase;

namespace NsTheRender
{
    public class AppModel3D
    {
        private readonly GLMeshPart _mesh;

        public AppModel3D(ReadOnlySpan<byte> hex) 
        {
            MeshPart meshPart = new MeshPart();
            meshPart.RefModelID = "null";
            meshPart.MeshID = "null";
            meshPart.MaterialRef = "null";

            meshPart.IndexesLength = BinaryPrimitives.ReadInt32LittleEndian(hex.Slice(0xC));
            int verticesAmount = BinaryPrimitives.ReadInt32LittleEndian(hex.Slice(0x4));
            int IndexesAmount = BinaryPrimitives.ReadInt32LittleEndian(hex.Slice(0x8));

            float[] vertices = new float[verticesAmount];
            uint[] indexes = new uint[IndexesAmount];

            int tempOffset = 0x10;
            for (int i = 0; i < verticesAmount; i++)
            {
                vertices[i] = BinaryPrimitives.ReadSingleLittleEndian(hex.Slice(tempOffset));
                tempOffset += sizeof(int);
            }

            for (int i = 0; i < IndexesAmount; i++)
            {
                indexes[i] = BinaryPrimitives.ReadUInt32LittleEndian(hex.Slice(tempOffset));
                tempOffset += sizeof(int);
            }

            meshPart.Indexes = indexes;
            meshPart.Vertex = vertices;

            _mesh = new GLMeshPart(meshPart);
        }

        public void Render() 
        {
            _mesh.Render();
        }

        public void Unload() 
        {
            _mesh.Unload();
        }
    }
}
