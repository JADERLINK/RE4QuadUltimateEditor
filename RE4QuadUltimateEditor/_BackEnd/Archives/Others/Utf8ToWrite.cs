using System;
using System.Runtime.InteropServices;

namespace Archives.Others
{
    public unsafe class Utf8ToWrite(int BufferLength)
    {
        private byte* _utf8Buffer = (byte*)NativeMemory.AllocZeroed((nuint)BufferLength);
        private readonly int _fullLen = BufferLength;
        private int _len = 0;

        public static implicit operator byte*(Utf8ToWrite a) => a.GetPtr();

        public byte* GetPtr()
        {
            return _utf8Buffer;
        }

        public byte* GetEndPtr() 
        {
            return _utf8Buffer + _len;
        }

        public int GetLen()
        {
            return _len;
        }

        public void SetLen(int len) 
        {
            _len = len;
        }

        public void AddLen(int addLen) 
        {
            _len += addLen;
        }

        public void Clear() 
        {
            _len = 0;
            _utf8Buffer[0] = 0;
        }

        public int FullLength() 
        {
            return _fullLen;
        }

        public Span<byte> GetAvailableSpace()
        {
            return new Span<byte>(GetEndPtr(), _fullLen -1 - _len);
        }

        public Span<byte> GetUsedSpace()
        {
            return new Span<byte>(GetPtr(), _len);
        }

        ~Utf8ToWrite()
        {
            if (_utf8Buffer != null)
            {
                NativeMemory.Free(_utf8Buffer);
                _utf8Buffer = null;
            }
        }
    }
}
