using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct AnyNumber
    {
        [FieldOffset(0)] public fixed byte ByteArray[8];
        [FieldOffset(0)] public ulong U64;
        [FieldOffset(0)] public long S64;
        [FieldOffset(0)] public uint U32;
        [FieldOffset(0)] public int S32;
        [FieldOffset(0)] public ushort U16;
        [FieldOffset(0)] public short S16;
        [FieldOffset(0)] public byte U8;
        [FieldOffset(0)] public sbyte S8;
        [FieldOffset(0)] public float FLOAT;
        [FieldOffset(0)] public ByteArray2 BYTEARRAY2;
        [FieldOffset(0)] public ByteArray3 BYTEARRAY3;
        [FieldOffset(0)] public ByteArray4 BYTEARRAY4;
        [FieldOffset(0)] public ByteArray8 BYTEARRAY8;
        [FieldOffset(0)] public INDEX _INDEX;
        [FieldOffset(0)] public ONFSETID _ONFSETID;


        // --- OPERADORES DE ENTRADA (Implicit from primitive to AnyNumber) ---

        public static implicit operator AnyNumber(ulong v) => new AnyNumber { U64 = v };
        public static implicit operator AnyNumber(long v) => new AnyNumber { S64 = v };
        public static implicit operator AnyNumber(uint v) => new AnyNumber { U32 = v };
        public static implicit operator AnyNumber(int v) => new AnyNumber { S32 = v };
        public static implicit operator AnyNumber(ushort v) => new AnyNumber { U16 = v };
        public static implicit operator AnyNumber(short v) => new AnyNumber { S16 = v };
        public static implicit operator AnyNumber(byte v) => new AnyNumber { U8 = v };
        public static implicit operator AnyNumber(sbyte v) => new AnyNumber { S8 = v };
        public static implicit operator AnyNumber(float v) => new AnyNumber { FLOAT = v };

        // --- OPERADORES DE SAÍDA (Implicit from AnyNumber to primitive) ---

        public static implicit operator ulong(AnyNumber n) => n.U64;
        public static implicit operator long(AnyNumber n) => n.S64;
        public static implicit operator uint(AnyNumber n) => n.U32;
        public static implicit operator int(AnyNumber n) => n.S32;
        public static implicit operator ushort(AnyNumber n) => n.U16;
        public static implicit operator short(AnyNumber n) => n.S16;
        public static implicit operator byte(AnyNumber n) => n.U8;
        public static implicit operator sbyte(AnyNumber n) => n.S8;
        public static implicit operator float(AnyNumber n) => n.FLOAT;
        public static implicit operator byte[](AnyNumber n) => n.ToArray();

        public byte[] ToArray()
        {
            byte[] destination = new byte[8];
            fixed (byte* source = ByteArray)
            {
                Marshal.Copy((IntPtr)source, destination, 0, 8);
            }
            return destination;
        }

        public ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in ByteArray[0]), 8);
        }
    }
}
