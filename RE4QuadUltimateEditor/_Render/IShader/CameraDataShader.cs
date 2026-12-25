using OpenTK.Graphics.OpenGL4;
using System;
using System.Runtime.InteropServices;

namespace Re4QuadShaders
{
    [StructLayout(LayoutKind.Sequential)]
    public struct CameraDataUBO
    {
        public OtkMatrix4 projection;
        public OtkMatrix4 view;
    }

    public unsafe class CameraDataShader
    {
        private int UboHandle;

        public int UBO { get => UboHandle; }

        public unsafe void SetCamera(ref CameraDataUBO cameraData) 
        {
            if (UboHandle == 0) { return; }
            GL.BindBuffer(BufferTarget.UniformBuffer, UboHandle);
            GL.BufferSubData(BufferTarget.UniformBuffer, 0, sizeof(CameraDataUBO), ref cameraData);
            GL.BindBuffer(BufferTarget.UniformBuffer, 0);
        }

        public unsafe CameraDataShader()
        {
            UboHandle = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.UniformBuffer, UboHandle);
            GL.BufferData(BufferTarget.UniformBuffer, sizeof(CameraDataUBO), IntPtr.Zero, BufferUsageHint.DynamicDraw);
            GL.BindBuffer(BufferTarget.UniformBuffer, 0);
        }

        public void Unload()
        {
            if (UboHandle != 0)
            {
                GL.BindBuffer(BufferTarget.UniformBuffer, UboHandle);
                GL.DeleteBuffer(UboHandle);
                GL.BindBuffer(BufferTarget.UniformBuffer, 0);
            }
            UboHandle = 0;  
        }

    }
}
