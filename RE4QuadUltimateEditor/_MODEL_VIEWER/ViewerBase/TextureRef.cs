using MyBitmap;
using OpenTK.Graphics.OpenGL4;
using SkiaSharp;
using System;

namespace ViewerBase
{
    public class TextureRef
    {
        public static bool LoadTextureLinear = true;

        private int Handle;

        public TextureRef(SimpleBitmap sBitmap)
        {
            Handle = GetTextureIdGL(sBitmap);

            IsLoaded = true;
        }

        private unsafe static int GetTextureIdGL(SimpleBitmap sBitmap)
        {
            int ID = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, ID);

            int width = sBitmap.Width;
            int height = sBitmap.Height;

            GL.PixelStore(PixelStoreParameter.UnpackAlignment, 4);
            GL.PixelStore(PixelStoreParameter.UnpackRowLength, 0);

            fixed (byte* ptr = sBitmap.BitmapData)
            {
                GL.TexImage2D(TextureTarget.Texture2D, 0,
                     PixelInternalFormat.Rgba,
                     width, height, 0,
                     PixelFormat.Bgra,
                     PixelType.UnsignedByte,
                     (nint)ptr);
            }

            DefineTextureProperty();

            GL.BindTexture(TextureTarget.Texture2D, 0);
            return ID;
        }

        public TextureRef(SKBitmap skBitmap)
        {
            Handle = GetTextureIdGL(skBitmap);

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

            DefineTextureProperty();

            GL.BindTexture(TextureTarget.Texture2D, 0);
            return ID;
        }

        private static void DefineTextureProperty() 
        {
            //TEXTURE PROPERTY
            if (LoadTextureLinear)
            {
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            }
            else
            {
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
            }

            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
        }

        public void Use(TextureUnit unit)
        {
            if (IsLoaded)
            {
                GL.ActiveTexture(unit);
                GL.BindTexture(TextureTarget.Texture2D, Handle);
            }
        }
        ~TextureRef()
        {
            Unload();
        }

        private bool IsLoaded = false;

        public void Unload() 
        {
            if (!IsLoaded) { return; }

            IsLoaded = false;
            int tex = Handle;
            Handle = 0;

            GlBufferManager.AddUnloadAction(() => {
                GL.DeleteTexture(tex);
            });
        }

        public void SetLinear()
        {
            if (IsLoaded)
            {
                GL.BindTexture(TextureTarget.Texture2D, Handle);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
                GL.BindTexture(TextureTarget.Texture2D, 0);
            }
        }

        public void SetNearest() 
        {
            if (IsLoaded)
            {
                GL.BindTexture(TextureTarget.Texture2D, Handle);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
                GL.BindTexture(TextureTarget.Texture2D, 0);
            }
        }
    }
}

