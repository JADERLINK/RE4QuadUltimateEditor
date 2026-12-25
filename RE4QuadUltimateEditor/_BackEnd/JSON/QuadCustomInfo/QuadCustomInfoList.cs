using System.Collections.Generic;

namespace Re4QuadJSON
{
    public class QuadCustomInfoList
    {
        /// <summary>
        /// Nome do arquivo
        /// </summary>
        public string JsonFileName { get; }

        /// <summary>
        /// Descrição dessa listagem
        /// </summary>
        public string ListName { get; }

        /// <summary>
        /// Nome da pasta em que estão os arquivos json
        /// </summary>
        public string Folder { get; }

        /// <summary>
        /// Dic com a Descrição para o objeto
        /// </summary>
        public Dictionary<uint, QuadCustomInfo> List { get; }

        public QuadCustomInfoList(string JsonFileName, string ListName, string Folder, Dictionary<uint, QuadCustomInfo> List)
        {
            this.JsonFileName = JsonFileName;
            this.ListName = ListName;
            this.Folder = Folder;
            this.List = List;
            _ToString = ListName + " {" + JsonFileName + "}";
        }

        private readonly string _ToString;

        public override string ToString()
        {
            return _ToString;
        }

        public override bool Equals(object obj)
        {
            return (obj is QuadCustomInfoList r && r.JsonFileName == JsonFileName);
        }

        public override int GetHashCode()
        {
            return JsonFileName.GetHashCode();
        }

    }
}