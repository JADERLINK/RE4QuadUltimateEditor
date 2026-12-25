using ImGuiNET;
using System;

namespace PropertyGrid.Drawers.Widget
{
    public unsafe class ScalarWidget(string label)
    {     
        private readonly Utf8StringReadOnly _label = label;

        private bool InputScalar<T>(ImGuiDataType data_type, ref T value, ReadOnlySpan<byte> format, ImGuiInputTextFlags flags) where T : unmanaged
        {
            byte res = 0;
            fixed (byte* lab = _label.AsSpan())
            fixed (byte* ptr_format = format)
            fixed (void* p_value = &value)
            {
               res = ImGuiNative.igInputScalar(lab, data_type, p_value, null, null, ptr_format, flags);
            }

            return res != 0;
        }

        private bool InputScalarN<T>(ImGuiDataType data_type, ref T value, int components, ReadOnlySpan<byte> format, ImGuiInputTextFlags flags) where T : unmanaged
        {
            byte res = 0;
            fixed (byte* lab = _label.AsSpan())
            fixed (byte* ptr_format = format)
            fixed (void* p_value = &value)
            {
                res = ImGuiNative.igInputScalarN(lab, data_type, p_value, components, null, null, ptr_format, flags);
            }

            return res != 0;
        }

        #region integer decimal

        public bool DrawS8Dec(ref sbyte value)
        {
            return InputScalar(ImGuiDataType.S8, ref value, "%d\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        public bool DrawU8Dec(ref byte value)
        {
            return InputScalar(ImGuiDataType.U8, ref value, "%u\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        public bool DrawS16Dec(ref short value)
        {
            return InputScalar(ImGuiDataType.S16, ref value, "%d\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        public bool DrawU16Dec(ref ushort value)
        {
            return InputScalar(ImGuiDataType.U16, ref value, "%u\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        public bool DrawS32Dec(ref int value)
        {
            return InputScalar(ImGuiDataType.S32, ref value, "%d\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        public bool DrawU32Dec(ref uint value)
        {
            return InputScalar(ImGuiDataType.U32, ref value, "%u\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        public bool DrawS64Dec(ref long value)
        {
            return InputScalar(ImGuiDataType.S64, ref value, "%d\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        public bool DrawU64Dec(ref ulong value)
        {
            return InputScalar(ImGuiDataType.U64, ref value, "%u\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        #endregion

        #region integer hex

        public bool DrawS8Hex(ref sbyte value)
        {
            return InputScalar(ImGuiDataType.S8, ref value, "%02X\0"u8, ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase);
        }

        public bool DrawU8Hex(ref byte value)
        {
            return InputScalar(ImGuiDataType.U8, ref value, "%02X\0"u8, ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase);
        }

        public bool DrawS16Hex(ref short value)
        {
            return InputScalar(ImGuiDataType.S16, ref value, "%04X\0"u8, ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase);
        }

        public bool DrawU16Hex(ref ushort value)
        {
            return InputScalar(ImGuiDataType.U16, ref value, "%04X\0"u8, ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase);
        }

        public bool DrawS32Hex(ref int value)
        {
            return InputScalar(ImGuiDataType.S32, ref value, "%08X\0"u8, ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase);
        }

        public bool DrawU32Hex(ref uint value)
        {
            return InputScalar(ImGuiDataType.U32, ref value, "%08X\0"u8, ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase);
        }

        public bool DrawS64Hex(ref long value)
        {
            return InputScalar(ImGuiDataType.S64, ref value, "%016llX\0"u8, ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase);
        }

        public bool DrawU64Hex(ref ulong value)
        {
            return InputScalar(ImGuiDataType.U64, ref value, "%016llX\0"u8, ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase);
        }

        #endregion

        #region float

        public bool DrawFloat(ref float value)
        {
            return InputScalar(ImGuiDataType.Float, ref value, "%.6g\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        public bool DrawFloatN(ref float value, int count)
        {
            return InputScalarN(ImGuiDataType.Float, ref value, count, "%.6g\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        public bool DrawFloatN(ref OtkVector2 value)
        {
            return InputScalarN(ImGuiDataType.Float, ref value.X, 2, "%.6g\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        public bool DrawFloatN(ref OtkVector3 value)
        {
            return InputScalarN(ImGuiDataType.Float, ref value.X, 3, "%.6g\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        public bool DrawFloatN(ref OtkVector4 value)
        {
            return InputScalarN(ImGuiDataType.Float, ref value.X, 4, "%.6g\0"u8, ImGuiInputTextFlags.CharsDecimal);
        }

        #endregion

    }
}
