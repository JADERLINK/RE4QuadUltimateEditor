using OpenTK.Mathematics;

namespace Re4QuadShaders
{
    public interface IShader
    {
        void Use();

        int GetAttribLocation(string attribName);

        void SetInt(string name, int data);

        void SetFloat(string name, float data);

        void SetMatrix4(string name, Matrix4 data);

        void SetMatrix3(string name, Matrix3 data);

        void SetVector3(string name, Vector3 data);

        void SetVector4(string name, Vector4 data);

        void SetVector2(string name, Vector2 data);

        void BindUniformBuffer(string uboName, int ubo, int bindingPoint);
    }
}
