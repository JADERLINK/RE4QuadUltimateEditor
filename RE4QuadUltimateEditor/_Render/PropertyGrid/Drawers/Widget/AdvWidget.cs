using ImGuiNET;
using Re4QuadSRC;
using SimpleEndianTypes;
using System;
using System.Runtime.InteropServices;

namespace PropertyGrid.Drawers.Widget
{
    public unsafe class AdvWidget
    {
        public AdvWidget(string label) 
        {
            _label = label;
            TryToUIntDec = (out uint value) => _valueBuffer.TryToUIntDec(out value);
            TryToIntDec = (out int value) => _valueBuffer.TryToIntDec(out value);
            TryToLongDec = (out long value) => _valueBuffer.TryToLongDec(out value);
            TryToULongDec = (out ulong value) => _valueBuffer.TryToULongDec(out value);
            TryToShortDec = (out short value) => _valueBuffer.TryToShortDec(out value);
            TryToUShortDec = (out ushort value) => _valueBuffer.TryToUShortDec(out value);
            TryToByteDec = (out byte value) => _valueBuffer.TryToByteDec(out value);
            TryToSByteDec = (out sbyte value) => _valueBuffer.TryToSByteDec(out value);
        }

        const int limit = 60;

        private readonly Utf8StringReadOnly _label;
        private Utf8StringEditValue _valueBuffer = new Utf8StringEditValue();

        public unsafe bool DrawDecimal(ref decimal value)
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteDecimal(value);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CallbackCharFilter | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, InsertMode.callbackFloatDelegate, null) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (_valueBuffer.TryToDecimal(out decimal newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }

            return false;
        }

        public unsafe bool DrawFloat(ref float value)
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteFloat(value);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CallbackCharFilter | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, InsertMode.callbackFloatDelegate, null) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (_valueBuffer.TryToFloat(out float newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public bool DrawUFloat(ref ufloat value) 
        {
            return DrawUFloat(ref value, Globals.PropertyGridUseHexFloat);
        }

        public unsafe bool DrawUFloat(ref ufloat value, bool useHex)
        {
            _valueBuffer.Clear();

            if (useHex)
            {
                _valueBuffer.WriteHex(value.GetUInt32());
            }
            else
            {
                _valueBuffer.WriteFloat(value.GetFloat());
            }

            bool changed = false;
            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = useHex
                    ? ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways
                    : ImGuiInputTextFlags.CallbackCharFilter | ImGuiInputTextFlags.CallbackAlways;
                var cb = useHex ? InsertMode.callbackHexDelegate : InsertMode.callbackFloatDelegate;
                void* maxLen = useHex ? (void*)8 : null;

                // igInputText retorna != 0 se o usuário alterou o campo
                if (ImGuiNative.igInputText(lab, buf, limit, flags, cb, maxLen) != 0)
                {
                    // Sincroniza o tamanho do buffer editado pelo ImGui
                    _valueBuffer.UpdateLength();

                    if (useHex)
                    {
                        if (_valueBuffer.TryToUIntHex(out uint parsed))
                        {
                            value.SetUInt32(parsed);
                            changed = true;
                        }
                    }
                    else
                    {
                        if (_valueBuffer.TryToFloat(out float parsed))
                        {
                            value.SetFloat(parsed);
                            changed = true;
                        }
                    }
                }
            }
            return changed;
        }

    

        // --- Helpers ---
        private delegate bool Parser<TValue>(out TValue value);
        private unsafe bool DrawIntegerDec<T>(ref T value, Parser<T> parser, ImGuiInputTextCallback callback) where T : struct, IFormattable
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteIntegerDec(value);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CallbackCharFilter | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, callback, null) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (parser(out var newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }
            return false;
        }

        private readonly Parser<uint> TryToUIntDec;
        private readonly Parser<int> TryToIntDec;
        private readonly Parser<long> TryToLongDec;
        private readonly Parser<ulong> TryToULongDec;
        private readonly Parser<short> TryToShortDec;
        private readonly Parser<ushort> TryToUShortDec;
        private readonly Parser<byte> TryToByteDec;
        private readonly Parser<sbyte> TryToSByteDec;

        // --- Widget Decimal
        public bool DrawU32Dec(ref uint value) => DrawIntegerDec(ref value, TryToUIntDec, InsertMode.callbackUnsignedIntDelegate);
        public bool DrawS32Dec(ref int value) => DrawIntegerDec(ref value, TryToIntDec, InsertMode.callbackSignedIntDelegate);
        public bool DrawS64Dec(ref long value) => DrawIntegerDec(ref value, TryToLongDec, InsertMode.callbackSignedIntDelegate);
        public bool DrawU64Dec(ref ulong value) => DrawIntegerDec(ref value, TryToULongDec, InsertMode.callbackUnsignedIntDelegate);
        public bool DrawS16Dec(ref short value) => DrawIntegerDec(ref value, TryToShortDec, InsertMode.callbackSignedIntDelegate);
        public bool DrawU16Dec(ref ushort value) => DrawIntegerDec(ref value, TryToUShortDec, InsertMode.callbackUnsignedIntDelegate);
        public bool DrawU8Dec(ref byte value) => DrawIntegerDec(ref value, TryToByteDec, InsertMode.callbackUnsignedIntDelegate);
        public bool DrawS8Dec(ref sbyte value) => DrawIntegerDec(ref value, TryToSByteDec, InsertMode.callbackSignedIntDelegate);


        // --- Widget Hexadecimal
        public unsafe bool DrawU64Hex(ref ulong value)
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteHex(value);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, InsertMode.callbackHexDelegate, (void*)16) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (_valueBuffer.TryToULongHex(out ulong newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public unsafe bool DrawS64Hex(ref long value)
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteHex(value);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, InsertMode.callbackHexDelegate, (void*)16) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (_valueBuffer.TryToLongHex(out long newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public unsafe bool DrawU32Hex(ref uint value)
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteHex(value);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, InsertMode.callbackHexDelegate, (void*)8) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (_valueBuffer.TryToUIntHex(out uint newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public unsafe bool DrawS32Hex(ref int value)
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteHex(value);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, InsertMode.callbackHexDelegate, (void*)8) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (_valueBuffer.TryToIntHex(out int newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public unsafe bool DrawU16Hex(ref ushort value)
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteHex(value);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, InsertMode.callbackHexDelegate, (void*)4) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (_valueBuffer.TryToUShortHex(out ushort newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public unsafe bool DrawS16Hex(ref short value)
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteHex(value);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, InsertMode.callbackHexDelegate, (void*)4) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (_valueBuffer.TryToShortHex(out short newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public unsafe bool DrawU8Hex(ref byte value)
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteHex(value);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, InsertMode.callbackHexDelegate, (void*)2) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (_valueBuffer.TryToByteHex(out byte newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public unsafe bool DrawS8Hex(ref sbyte value)
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteHex(value);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, InsertMode.callbackHexDelegate, (void*)2) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (_valueBuffer.TryToSByteHex(out sbyte newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public unsafe bool DrawArrayHex<TByteArray>(ref TByteArray value) where TByteArray : struct, IByteArray
        {
            _valueBuffer.Clear();
            var span = value.GetValue();
            int maxHex = span.Length * 2;
            uint bufLimit = (uint)Math.Clamp(maxHex + 32, limit, 511);
            _valueBuffer.WriteBytesHex(span);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, bufLimit, flags, InsertMode.callbackHexDelegate, (void*)maxHex) != 0)
                {
                    _valueBuffer.UpdateLength();
                    var changed = value.ToArray();
                    if (_valueBuffer.TryParseHexToBytesPartial(changed))
                    {
                        value.SetValue(changed);
                        return true;
                    }
                }
            }
            return false;
        }

        public unsafe bool DrawArrayHexUnsafe(byte* _value, int _length)
        {
            _valueBuffer.Clear();
            _valueBuffer.WriteBytesHexUnsafe(_value, _length);
            int maxHex = _length * 2;
            uint bufLimit = (uint)Math.Clamp(maxHex + 32, limit, 511);

            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, bufLimit, flags, InsertMode.callbackHexDelegate, (void*)maxHex) != 0)
                {
                    _valueBuffer.UpdateLength();
                    var changed = new byte[_length];
                    if (_valueBuffer.TryParseHexToBytesPartial(changed))
                    {
                        Marshal.Copy(changed, 0, (IntPtr)_value, _length);
                        return true;
                    }
                }
            }
            return false;
        }

        public unsafe bool DrawNullableINDEX(ref INDEX? value) 
        {
            _valueBuffer.Clear();
            if (value.HasValue)
            {
                _valueBuffer.WriteIntegerDec((ushort)value.Value);
            }
            
            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _valueBuffer.ByteArray)
            {
                var flags = ImGuiInputTextFlags.CallbackCharFilter | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, limit, flags, InsertMode.callbackUnsignedIntDelegate, null) != 0)
                {
                    _valueBuffer.UpdateLength();
                    if (_valueBuffer.TryToUShortDec(out var newValue))
                    {
                        value = newValue;
                        return true;
                    }
                }
            }
            return false;
        }

    }
}
