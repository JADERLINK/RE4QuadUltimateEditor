using Archives.Others;
using System.Numerics;

namespace Archives.ZMethods
{
    /// <summary>
    /// classe com os metodos responsaveis pelo oque sera exibido no node;
    /// </summary>
    public class NodeDisplayMethods
    {
        /// <summary>
        /// Define o texto do node;
        /// </summary>
        public DefineText DefineNodeText { get; init; }

        /// <summary>
        /// Retorna a cor para o node;
        /// </summary>
        public ReturnColor GetNodeColor { get; init; }

        /// <summary>
        /// Define o texto não visivel do node, para não bugar o scrool;
        /// </summary>
        public DefineText DefineFakeNodeText { get; init; }
    }

    public delegate void DefineText(ushort ID, Utf8ToWrite text);

    public delegate Vector4 ReturnColor(ushort ID);
}
