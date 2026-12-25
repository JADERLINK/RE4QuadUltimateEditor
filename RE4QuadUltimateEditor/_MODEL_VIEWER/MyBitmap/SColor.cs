namespace MyBitmap
{
    public struct SColor
    {
        private readonly byte b;
        private readonly byte g;
        private readonly byte r;
        private readonly byte a;

        public readonly byte B => b; 
        public readonly byte G => g; 
        public readonly byte R => r; 
        public readonly byte A => a; 

        public SColor() 
        {
            b = 0;
            g = 0;
            r = 0;
            a = 0;
        }

        public SColor(byte alpha, byte red, byte green, byte blue)
        {
            b = blue;
            g = green;
            r = red;
            a = alpha;
        }

        public static SColor FromArgb(byte alpha, byte red, byte green, byte blue)
        {
            return new SColor(alpha, red, green, blue);
        }

        public static SColor FromArgb(uint val)
        {
            byte A = (byte)((val >> 24) & 0xFF);
            byte R = (byte)((val >> 16) & 0xFF);
            byte G = (byte)((val >> 8) & 0xFF);
            byte B = (byte)(val & 0xFF);
            return new SColor(A, R, G, B);
        }

        public uint ToArgb() 
        {
            uint value = (uint)((a << 24) & (r << 16) & (g << 8) & b); 
            return value;
        }
    }
}
