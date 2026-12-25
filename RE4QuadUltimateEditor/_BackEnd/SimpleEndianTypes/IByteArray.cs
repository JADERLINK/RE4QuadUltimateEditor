using System;

namespace SimpleEndianTypes
{
    public interface IByteArray
    {
        ReadOnlySpan<byte> GetValue();
        byte[] ToArray();
        void SetValue(ReadOnlySpan<byte> value);
    }
}
