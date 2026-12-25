using Archives.Others;
using SimpleEndianBinaryIO;

namespace AProperty.ManageProp
{
    public unsafe interface IGetBoxAndEndian<T, ST, TData> 
    where T : Box<ST> 
    where ST : unmanaged 
    where TData : class
    {
        T GetBox();

        Endianness GetEndianness();

        TData GetData();
    }
}
