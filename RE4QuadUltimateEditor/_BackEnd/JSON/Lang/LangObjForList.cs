namespace Re4QuadJSON
{
    public class LangObjForList
    {
        public string LangName { get; }
        public string JsonFileName { get; }

        public LangObjForList(string LangName, string LangJsonFileName) 
        {
            this.JsonFileName = LangJsonFileName;
            this.LangName = LangName;
            _ToString = LangName + " {" + JsonFileName + "}";
        }

        public override bool Equals(object obj)
        {
            return obj is LangObjForList lang && lang.JsonFileName == JsonFileName;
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
