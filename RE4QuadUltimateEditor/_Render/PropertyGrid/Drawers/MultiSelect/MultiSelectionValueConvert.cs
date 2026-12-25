using SimpleEndianBinaryIO;
using System;
using System.Buffers.Binary;

namespace PropertyGrid.Drawers.MultiSelect
{
    public class MultiSelectionValueConvert(SetInAnyOffsetRef setInAnyOffsetRef)
    {
        private readonly SetInAnyOffsetRef _SetInAnyOffsetRef = setInAnyOffsetRef;

        #region Float
        public float GetFloat(int startOffset, Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[4];
            _SetInAnyOffsetRef.GetInAnyOffset(startOffset, buffer);

            return endianness == Endianness.BigEndian
                ? BinaryPrimitives.ReadSingleBigEndian(buffer)
                : BinaryPrimitives.ReadSingleLittleEndian(buffer);
        }

        public void SetFloat(float value, int startOffset, Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[4];
            if (endianness == Endianness.BigEndian)
            { 
                BinaryPrimitives.WriteSingleBigEndian(buffer, value); 
            }
            else
            { 
                BinaryPrimitives.WriteSingleLittleEndian(buffer, value); 
            }

            _SetInAnyOffsetRef.SetInAnyOffset(startOffset, buffer);
        }
        #endregion

        #region 8-bit
        public byte GetU8(int startOffset)
        {
            Span<byte> buffer = stackalloc byte[1];
            _SetInAnyOffsetRef.GetInAnyOffset(startOffset, buffer);
            return buffer[0];
        }

        public void SetU8(byte value, int startOffset)
        {
            Span<byte> buffer = stackalloc byte[1] { value };
            _SetInAnyOffsetRef.SetInAnyOffset(startOffset, buffer);
        }

        public sbyte GetS8(int startOffset) => (sbyte)GetU8(startOffset);

        public void SetS8(sbyte value, int startOffset) => SetU8((byte)value, startOffset);
        #endregion

        #region 16-bit
        public ushort GetU16(int startOffset, Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[2];
            _SetInAnyOffsetRef.GetInAnyOffset(startOffset, buffer);

            return endianness == Endianness.BigEndian
                ? BinaryPrimitives.ReadUInt16BigEndian(buffer)
                : BinaryPrimitives.ReadUInt16LittleEndian(buffer);
        }

        public void SetU16(ushort value, int startOffset, Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[2];
            if (endianness == Endianness.BigEndian)
            { 
                BinaryPrimitives.WriteUInt16BigEndian(buffer, value); 
            }
            else
            { 
                BinaryPrimitives.WriteUInt16LittleEndian(buffer, value); 
            }

            _SetInAnyOffsetRef.SetInAnyOffset(startOffset, buffer);
        }

        public short GetS16(int startOffset, Endianness endianness) => (short)GetU16(startOffset, endianness);

        public void SetS16(short value, int startOffset, Endianness endianness) => SetU16((ushort)value, startOffset, endianness);
        #endregion

        #region 32-bit
        public uint GetU32(int startOffset, Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[4];
            _SetInAnyOffsetRef.GetInAnyOffset(startOffset, buffer);

            return endianness == Endianness.BigEndian
                ? BinaryPrimitives.ReadUInt32BigEndian(buffer)
                : BinaryPrimitives.ReadUInt32LittleEndian(buffer);
        }

        public void SetU32(uint value, int startOffset, Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[4];
            if (endianness == Endianness.BigEndian)
            {
                BinaryPrimitives.WriteUInt32BigEndian(buffer, value);
            }
            else
            {
                BinaryPrimitives.WriteUInt32LittleEndian(buffer, value); 
            }

            _SetInAnyOffsetRef.SetInAnyOffset(startOffset, buffer);
        }

        public int GetS32(int startOffset, Endianness endianness) => (int)GetU32(startOffset, endianness);

        public void SetS32(int value, int startOffset, Endianness endianness) => SetU32((uint)value, startOffset, endianness);
        #endregion

        #region 64-bit
        public ulong GetU64(int startOffset, Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[8];
            _SetInAnyOffsetRef.GetInAnyOffset(startOffset, buffer);

            return endianness == Endianness.BigEndian
                ? BinaryPrimitives.ReadUInt64BigEndian(buffer)
                : BinaryPrimitives.ReadUInt64LittleEndian(buffer);
        }

        public void SetU64(ulong value, int startOffset, Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[8];
            if (endianness == Endianness.BigEndian)
            {
                BinaryPrimitives.WriteUInt64BigEndian(buffer, value);
            }
            else
            {
                BinaryPrimitives.WriteUInt64LittleEndian(buffer, value);
            }

            _SetInAnyOffsetRef.SetInAnyOffset(startOffset, buffer);
        }

        public long GetS64(int startOffset, Endianness endianness) => (long)GetU64(startOffset, endianness);

        public void SetS64(long value, int startOffset, Endianness endianness) => SetU64((ulong)value, startOffset, endianness);
        #endregion
    }
}
