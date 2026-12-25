using System.Collections.Generic;

namespace Re4QuadJSON
{
    public class NamingInfoList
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
        /// Dic com os nomes para o objeto
        /// </summary>
        public Dictionary<ushort, NamingInfo> Dic { get; }

        public NamingInfoList(string JsonFileName, string ListName, Dictionary<ushort, NamingInfo> Dic)
        {
            this.JsonFileName = JsonFileName;
            this.ListName = ListName;
            this.Dic = Dic;
        }

        public override string ToString()
        {
            return ListName + " {" + JsonFileName + "}";
        }

        public override bool Equals(object obj)
        {
            return (obj is NamingInfoList r && r.JsonFileName == JsonFileName);
        }

        public override int GetHashCode()
        {
            return JsonFileName.GetHashCode();
        }

    }
}
