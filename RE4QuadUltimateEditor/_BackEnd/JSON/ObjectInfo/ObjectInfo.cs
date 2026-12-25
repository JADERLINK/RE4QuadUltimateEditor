namespace Re4QuadJSON
{
    public class ObjectInfo
    {
        /// <summary>
        /// ID do objeto no jogo
        /// </summary>
        public ushort HexID { get; }

        /// <summary>
        /// Key do modelo para ser procurado na lista de modelos
        /// </summary>
        public string ObjectModel { get; }

        public ObjectInfo(ushort HexID, string ObjectModel)
        {
            this.HexID = HexID;
            this.ObjectModel = ObjectModel;
        }

        public override string ToString()
        {
            return HexID.ToString("X4");
        }

        public override bool Equals(object obj)
        {
            return (obj is ObjectInfo r && r.HexID == HexID);
        }

        public override int GetHashCode()
        {
            return HexID.GetHashCode();
        }

    }
}
