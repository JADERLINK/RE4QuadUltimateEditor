using OpenTK.Graphics.OpenGL4;
using SkiaSharp;
using System;
using System.IO;
using System.Reflection;

namespace GuiControl.Utility
{
    public static class EmbeddedTexture
    {
        #region sprite

        public static IntPtr LoadEmbeddedTexture(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            using Stream stream = assembly.GetManifestResourceStream(resourceName) ?? throw new ApplicationException($"Error missing resource: {resourceName}");

            SKBitmap skBitmap = SKBitmap.Decode(stream);

            int tex;
            GL.GenTextures(1, out tex);
            GL.BindTexture(TextureTarget.Texture2D, tex);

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

            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

            return (IntPtr)tex;
        }

        public static void FreeEmbeddedTexture(ref IntPtr img)
        {
            if (img != IntPtr.Zero)
            {
                GL.DeleteTexture((int)img);
                img = IntPtr.Zero;
            }
        }

        #endregion
    }
}
