namespace Re4QuadJSON
{
    public class NamingInfo
    {
        /// <summary>
        /// ID do objeto no jogo
        /// </summary>
        public ushort HexID { get; }

        /// <summary>
        /// Nome usados nos nodes
        /// </summary>
        public string ShortName { get; }

        /// <summary>
        /// Nome usados nas Listbox
        /// </summary>
        public string LongName { get; }

        public NamingInfo(ushort HexID, string ShortName, string LongName)
        {
            this.HexID = HexID;
            this.ShortName = ShortName;
            this.LongName = LongName;
        }

        public override string ToString()
        {
            return HexID.ToString("X4") + ": " + ShortName;
        }

        public override bool Equals(object obj)
        {
            return (obj is NamingInfo r && r.HexID == HexID);
        }

        public override int GetHashCode()
        {
            return HexID.GetHashCode();
        }

    }
}
