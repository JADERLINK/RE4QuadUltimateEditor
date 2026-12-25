using Archives.Others;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ManageProp
{
    public unsafe class OneGetBoxAndEndian<T, ST, TData>(
        Func<T> box, 
        Func<Endianness> endianness, 
        Func<TData> data
        ) : IGetBoxAndEndian<T, ST, TData>
    where T : Box<ST>
    where ST : unmanaged
    where TData : class
    {
        public T GetBox() { return box(); }

        public TData GetData() { return data(); }

        public Endianness GetEndianness() { return endianness(); }
    }
}
