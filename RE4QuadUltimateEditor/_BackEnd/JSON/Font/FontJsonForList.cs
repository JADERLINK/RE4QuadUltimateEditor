namespace Re4QuadJSON
{
    public class FontJsonForList
    {
        public string MainFontName { get; }
        public string BoldFontName { get; }
        public string JsonFileName { get; }
        public string TextGlyphRanges { get; }
        public ushort[] UshortGlyphRanges { get; }

        public FontJsonForList(string MainFontName, string BoldFontName, string LangJsonFileName, string TextGlyphRanges, ushort[] UshortGlyphRanges)
        {
            this.JsonFileName = LangJsonFileName;
            this.MainFontName = MainFontName;
            this.BoldFontName = BoldFontName;
            this.TextGlyphRanges = TextGlyphRanges;
            this.UshortGlyphRanges = UshortGlyphRanges;
            _ToString = MainFontName + " [" + BoldFontName + "] {" + JsonFileName + "}";
        }

        public override bool Equals(object obj)
        {
            return obj is FontJsonForList lang && lang.JsonFileName == JsonFileName;
        }

        public override int GetHashCode()
        {
            return JsonFileName.GetHashCode();
        }

        private readonly string _ToString;

        public override string ToString()
        {
            return _ToString;
        }
    }
}
