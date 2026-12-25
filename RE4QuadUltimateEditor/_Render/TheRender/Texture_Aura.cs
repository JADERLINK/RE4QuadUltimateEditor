using OpenTK.Graphics.OpenGL4;
using SkiaSharp;
using System;
using System.IO;
using System.Reflection;

namespace NsTheRender
{
    public class Texture_Aura
    {
        private int Handle;

        public Texture_Aura()
        {
            using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("RE4QuadUltimateEditor.Assets.AuraTex.png");
            using var bitmap = SKBitmap.Decode(stream);
            Handle = GetTextureIdGL(bitmap);
            IsLoaded = true;
        }

        private static int GetTextureIdGL(SKBitmap skBitmap)
        {
            int ID = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, ID);

            int width = skBitmap.Width;
            int height = skBitmap.Height;

            IntPtr pixelsPtr = skBitmap.GetPixels();

            GL.PixelStore(PixelStoreParameter.UnpackAlignment, 4);
            GL.PixelStore(PixelStoreParameter.UnpackRowLength, 0);

            GL.TexImage2D(TextureTarget.Texture2D, 0,
                PixelInternalFormat.Rgba,
                width, height, 0,
                PixelFormat.Bgra,
                PixelType.UnsignedByte,
                pixelsPtr);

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
