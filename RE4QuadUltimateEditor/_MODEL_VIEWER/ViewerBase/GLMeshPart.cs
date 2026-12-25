using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System;

namespace ViewerBase
{
    public class GLMeshPart
    {
        //etapa 1;
        public string RefModelID { get; private set; } // ID do modelo que usa essa mesh

        //Id exclusivo da Mesh, tem que ser diferente de todos os outros
        public string MeshID { get; private set; }

        // nome do material que faz referencia
        public string MaterialRef { get; private set; }

        // conjunto de vertices, normals, UVs, e colors
        //public float[] Vertex { get; private set; }

        // conjunto de Índices
        //public uint[] Indexes { get; private set; }

        // quantidade de Índices
        public int IndexesLength { get; private set; }

        //coordenadas dos limites da mesh
        public Vector3 MinBoundary { get; private set; }
        public Vector3 MaxBoundary { get; private set; }
        public Vector3 CenterBoundary { get; private set; }
        //-----------------

        // etapa 2;
        private int vertexBufferObject; // vertex  VBO
        private int elementBufferObject; // Indexes  EBO
        private int vertexArrayObject; // VAO (conjunto dos dois)

        //----------
        public GLMeshPart(MeshPart mesh)
        {
            if (mesh.Vertex == null || mesh.Vertex.Length == 0 || mesh.Indexes == null || mesh.Indexes.Length == 0)
            { throw new ArgumentException("Mesh without valid vertices or indices."); }

            //copy
            RefModelID = mesh.RefModelID;
            MeshID = mesh.MeshID;
            MaterialRef = mesh.MaterialRef;
            //Vertex = mesh.Vertex;
            //Indexes = mesh.Indexes;
            IndexesLength = mesh.IndexesLength;
            MinBoundary = mesh.MinBoundary;
            MaxBoundary = mesh.MaxBoundary;
            CenterBoundary = mesh.CenterBoundary;

            //openGL

            vertexArrayObject = GL.GenVertexArray();
            GL.BindVertexArray(vertexArrayObject);

            vertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, vertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, mesh.Vertex.Length * sizeof(float), mesh.Vertex, BufferUsageHint.StaticDraw);

            elementBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, elementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, mesh.Indexes.Length * sizeof(uint), mesh.Indexes, BufferUsageHint.StaticDraw);

            const int stride = 12 * sizeof(float);

            var positionLocation = (int)AttribLocation.aPosition;
            GL.EnableVertexAttribArray(positionLocation);
            GL.VertexAttribPointer(positionLocation, 3, VertexAttribPointerType.Float, false, stride, 0);

            var normalLocation = (int)AttribLocation.aNormal;
            GL.EnableVertexAttribArray(normalLocation);
            GL.VertexAttribPointer(normalLocation, 3, VertexAttribPointerType.Float, false, stride, 3 * sizeof(float));

            var texCoordLocation = (int)AttribLocation.aTexCoord;
            GL.EnableVertexAttribArray(texCoordLocation);
            GL.VertexAttribPointer(texCoordLocation, 2, VertexAttribPointerType.Float, false, stride, 6 * sizeof(float));

            var colorLocation = (int)AttribLocation.aColor;
            GL.EnableVertexAttribArray(colorLocation);
            GL.VertexAttribPointer(colorLocation, 4, VertexAttribPointerType.Float, false, stride, 8 * sizeof(float));

            // Solta o VAO primeiro (o EBO fica salvo dentro dele)
            GL.BindVertexArray(0);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);

            IsLoaded = true;
        }

        public void Render()
        {
            if (IsLoaded)
            {
                if (_currentVAO != vertexArrayObject || _currentVAO == 0)
                {
                    GL.BindVertexArray(vertexArrayObject);
                    _currentVAO = vertexArrayObject;
                }
               
                GL.DrawElements(PrimitiveType.Triangles, IndexesLength, DrawElementsType.UnsignedInt, 0);
            }
        
        }

        private bool IsLoaded = false;

        public void Unload()
        {
            if (!IsLoaded) { return; }

            IsLoaded = false;

            int vao = vertexArrayObject;
            int vbo = vertexBufferObject;
            int ebo = elementBufferObject;

            vertexArrayObject = 0;
            vertexBufferObject = 0;
            elementBufferObject = 0;

            GlBufferManager.AddUnloadAction(() =>
            {
                // Garante que não há VAO/VBO/EBO ativos antes de liberar
                GL.BindVertexArray(0);
                GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
                GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);

                if (vbo != 0) { GL.DeleteBuffer(vbo); }
                if (ebo != 0) { GL.DeleteBuffer(ebo); }
                if (vao != 0) { GL.DeleteVertexArray(vao); }
            });
        }

        ~GLMeshPart()
        {
            Unload();
        }


        private static int _currentVAO = 0;
        public static void ResetCurrentVAO() => _currentVAO = 0;

    }

}
