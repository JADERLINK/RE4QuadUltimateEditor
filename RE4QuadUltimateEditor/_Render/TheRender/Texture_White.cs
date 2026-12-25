using OpenTK.Graphics.OpenGL4;
using System;

namespace NsTheRender
{
    public class Texture_White
    {
        private int Handle;

        public Texture_White()
        {
            Handle = GetTextureIdGL();
            IsLoaded = true;
        }

        private unsafe static int GetTextureIdGL()
        {
            int ID = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, ID);

            int width = 8;
            int height = 8;

            GL.PixelStore(PixelStoreParameter.UnpackAlignment, 4);
            GL.PixelStore(PixelStoreParameter.UnpackRowLength, 0);

            byte[] Data = new byte[width * height * 4];
            Array.Fill(Data, (byte)0xFF);

            fixed (byte* ptr = Data)
            {
                GL.TexImage2D(TextureTarget.Texture2D, 0,
                     PixelInternalFormat.Rgba,
                     width, height, 0,
                     PixelFormat.Bgra,
                     PixelType.UnsignedByte,
                     (nint)ptr);
            }

            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

            GL.BindTexture(TextureTarget.Texture2D, 0);
            return ID;
        }

        public void Use(TextureUnit unit)
        {
            if (IsLoaded)
            {
                GL.ActiveTexture(unit);
                GL.BindTexture(TextureTarget.Texture2D, Handle);
            }
        }

        private bool IsLoaded = false;

        public void Unload()
        {
            if (IsLoaded)
            {
                IsLoaded = false;
                GL.DeleteTexture(Handle);
                Handle = 0;
            }
        }


    }
}
