using OpenTK.Graphics.OpenGL4;
using Re4QuadShaders;
using ViewerBase;

namespace NsTheRender
{
    public class Grid
    {
        public static void RenderViewer(float PosY, int SpaceBetween, OtkVector4 Color)
        {
            GL.Disable(EnableCap.CullFace);
            GL.CullFace(TriangleFace.FrontAndBack);
            GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Line);

            DataShader.ShaderGrid.Use();
            DataShader.ShaderGrid.SetVector4("mColor", Color);
            DataShader.ShaderGrid.SetFloat("PositionY", PosY);
            DataShader.ShaderGrid.SetInt("SpaceBetween", SpaceBetween);

            DataShader.ShaderGrid.SetInt("Flip", 0);
            DataShader.ShaderGrid.SetMatrix4("RspFixRotation", OtkMatrix4.CreateRotationY(0));
            DataShader.GridLine_Model.Render();
            DataShader.ShaderGrid.SetMatrix4("RspFixRotation", OtkMatrix4.CreateRotationY(OtkMath.DegreesToRadians(90)));
            DataShader.GridLine_Model.Render();

            DataShader.ShaderGrid.SetInt("Flip", 1);
            DataShader.ShaderGrid.SetMatrix4("RspFixRotation", OtkMatrix4.CreateRotationY(0));
            DataShader.GridLine_Model.Render();
            DataShader.ShaderGrid.SetMatrix4("RspFixRotation", OtkMatrix4.CreateRotationY(OtkMath.DegreesToRadians(90)));
            DataShader.GridLine_Model.Render();
        }

        private readonly GLMeshPart _mesh;

        public Grid()
        {
            int numberLines = 3277;
            uint indexPos = 0;
            float spaceBetweenTheLines = 1f;
            float endPoint = numberLines - 1;
            float positionX = 0;

            int finalIndexCount = numberLines * 3;
            int indexArr = finalIndexCount + (finalIndexCount  % 4);
            uint[] indices = new uint[indexArr];

            int finalvertCount = numberLines * 2 * 12;
            int vertArr = finalvertCount + (finalvertCount % 4);
            float[] vert = new float[vertArr];

            int iic = 0;
            int vvc = 0;

            for (int i = 0; i < numberLines; i++)
            {
                vert[vvc] = positionX;
                vert[vvc + 1] = 0;
                vert[vvc + 2] = -endPoint;
                vert[vvc + 3] = 0;
                vert[vvc + 4] = 1;
                vert[vvc + 5] = 0;
                vert[vvc + 6] = 0;
                vert[vvc + 7] = 0;
                vert[vvc + 8] = 1;
                vert[vvc + 9] = 1;
                vert[vvc + 10] = 1;
                vert[vvc + 11] = 1;

                vert[vvc + 12] = positionX;
                vert[vvc + 12 + 1] = 0;
                vert[vvc + 12 + 2] = endPoint;
                vert[vvc + 12 + 3] = 0;
                vert[vvc + 12 + 4] = 1;
                vert[vvc + 12 + 5] = 0;
                vert[vvc + 12 + 6] = 0;
                vert[vvc + 12 + 7] = 0;
                vert[vvc + 12 + 8] = 1;
                vert[vvc + 12 + 9] = 1;
                vert[vvc + 12 + 10] = 1;
                vert[vvc + 12 + 11] = 1;

                positionX += spaceBetweenTheLines;

                indices[iic] = (indexPos);
                indices[iic+1] = (indexPos + 1);
                indices[iic+2] = (indexPos + 1);

                indexPos += 2;
                iic += 3;
                vvc += 24;
            }

            MeshPart meshPart = new MeshPart
            {
                RefModelID = "null",
                MeshID = "null",
                MaterialRef = "null",
                IndexesLength = finalIndexCount,
                Indexes = indices,
                Vertex = vert
            };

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
