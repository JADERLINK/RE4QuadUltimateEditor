namespace MyBitmap
{
    public class SimpleBitmap
    {
        public int Width { get => width; }
        public int Height { get => height; }
        public byte[] BitmapData { get => bitmapData; }

        private int width;
        private int height;
        private byte[] bitmapData;
       
        public SimpleBitmap(int width, int height)
        {
            this.width = width;
            this.height = height;
            bitmapData = new byte[width * height * 4];
        }

        public SimpleBitmap(int width, int height, byte[] Data)
        {
            this.width = width;
            this.height = height;
            bitmapData = Data;
        }

        public SColor GetPixel(int x, int y)
        {
            int index = (y * 4 * width) + (x * 4); 
            return SColor.FromArgb(bitmapData[index + 3], bitmapData[index + 2], bitmapData[index + 1], bitmapData[index + 0]);
        }

        public void SetPixel(int x, int y, SColor color)
        {
            int index = (y * 4 * width) + (x * 4);
            bitmapData[index + 0] = color.B;
            bitmapData[index + 1] = color.G;
            bitmapData[index + 2] = color.R;
            bitmapData[index + 3] = color.A;
        }
    }

}
