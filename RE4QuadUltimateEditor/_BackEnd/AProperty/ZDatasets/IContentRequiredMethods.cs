using Archives.Others;
using Archives.ZFiles.common;
using SimpleEndianBinaryIO;

namespace AProperty.ZDatasets
{
    public interface IContentRequiredMethods<AdvancedProps> where AdvancedProps : Abstract_AdvancedProps
    {
        void DefineNodeName(Utf8ToWrite text);
        Endianness GetEndianness();
        ushort InternalID();
        AdvancedProps GetAdvancedProps();
    }
}
