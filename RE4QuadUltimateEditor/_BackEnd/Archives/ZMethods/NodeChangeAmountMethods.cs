namespace Archives.ZMethods
{
    // add novo ObjectNode
    public delegate ushort AddNewLineID(byte initType);
    // exclui ObjectNode selecionado
    public delegate void RemoveLineID(ushort ID);

    public class NodeChangeAmountMethods
    {
        /// <summary>
        ///  adiciona nova linha, retorna ID da linha;
        /// </summary>
        public AddNewLineID AddNewLineID { get; init; }

        /// <summary>
        /// exclui linha;
        /// </summary>
        public RemoveLineID RemoveLineID { get; init; }

    }
}
