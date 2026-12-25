using System;
using System.Collections.Generic;

namespace Scarlet.IO.ImageFormats
{
    public abstract class ImageFormat : FileFormat
    {
        protected ImageFormat() : base() { }

        public abstract int GetImageCount();
        public abstract int GetPaletteCount();

        public virtual string GetImageName(int imageIndex)
        {
            return null;
        }

        public (int Width, int Height, byte[] Data) GetBitmap()
        {
            return OnGetBitmap(0, 0);
        }

        public (int Width, int Height, byte[] Data) GetBitmap(int imageIndex, int paletteIndex)
        {
            if (imageIndex < 0 || (GetImageCount() != 0 && imageIndex >= GetImageCount())) throw new IndexOutOfRangeException("Image index out of range");
            if (paletteIndex < 0 || (GetPaletteCount() != 0 && paletteIndex >= GetPaletteCount())) throw new IndexOutOfRangeException("Palette index out of range");

            return OnGetBitmap(imageIndex, paletteIndex);
        }

        public IEnumerable<(int Width, int Height, byte[] Data)> GetBitmaps(int paletteIndex)
        {
            if (paletteIndex < 0 || (GetPaletteCount() != 0 && paletteIndex >= GetPaletteCount())) throw new IndexOutOfRangeException("Palette index out of range");

            List<(int Width, int Height, byte[] Data)> images = new List<(int Width, int Height, byte[] Data)>();
            for (int i = 0; i < GetImageCount(); i++) images.Add(OnGetBitmap(i, paletteIndex));
            return images;
        }

        protected abstract (int Width, int Height, byte[] Data) OnGetBitmap(int imageIndex, int paletteIndex);
    }
}
