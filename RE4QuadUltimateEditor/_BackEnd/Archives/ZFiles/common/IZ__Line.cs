using System;

namespace Archives.ZFiles.common
{
    public interface IZ__Line
    {
        /// <summary>
        /// conteudo somente leitura pra o texto do node
        /// </summary>
        ReadOnlySpan<byte> AsSpan();

        /// <summary>
        /// Não usar esse metodo nas propriedades, usar o da classe ZFile_**_Archive; (usado no prop grid)
        /// </summary>
        unsafe int Z__ReturnLineHasFillMe(Span<byte> fillMe);

        /// <summary>
        /// Não usar esse metodo nas propriedades, usar o da classe ZFile_**_Archive; (usado ao salvar o arquivo)
        /// </summary>
        unsafe byte[] Z__ReturnLineClone();

        /// <summary>
        /// Não usar esse metodo nas propriedades, usar o da classe ZFile_**_Archive;
        /// </summary>
        unsafe int Z__ReturnLine_AnyOffset(int offsetStart, Span<byte> fillMeToGet);

        /// <summary>
        /// Não usar esse metodo nas propriedades, usar o da classe ZFile_**_Archive;
        /// </summary>
        unsafe int Z__SetLine_AnyOffset(int offsetStart, ReadOnlySpan<byte> contentToSet);
    }
}
