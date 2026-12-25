#nullable enable
using SimpleEndianTypes;
using System;
using System.Globalization;

namespace Archives.Others
{
    public ref struct TinyUtf16
    {
        [ThreadStatic]
        private static char[]? buffer;

        private InterpolatedTinyUtf16Handler handler;

        private const int bufferSize = 8192;

        public TinyUtf16()
        {
            buffer ??= new char[bufferSize];
            handler = new InterpolatedTinyUtf16Handler(buffer);
        }

        public TinyUtf16 Add(string literal)
        {
            handler.AppendLiteral(literal);
            return this;
        }

        public TinyUtf16 Add(scoped ReadOnlySpan<char> text)
        {
            handler.AppendFormatted(text);
            return this;
        }

        public TinyUtf16 Add<T>(T value) where T : ISpanFormattable
        {
            handler.AppendFormatted(value);
            return this;
        }

        public TinyUtf16 Add<T>(T value, string? format) where T : ISpanFormattable
        {
            handler.AppendFormatted(value, format);
            return this;
        }

        public TinyUtf16 Reset { get { handler.Reset(); return this; } }

        public ReadOnlySpan<char> Text { get { var text = handler.Text; handler.Reset(); return text; } }

        public ReadOnlySpan<char> TextNoReset { get => handler.Text; }

        public static TinyUtf16 operator +(TinyUtf16 left, string right) { left.Add(right); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, ReadOnlySpan<char> right) { left.Add(right); return left; }

        public static TinyUtf16 operator +(TinyUtf16 left, byte right) { left.Add(right); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, sbyte right) { left.Add(right); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, short right) { left.Add(right); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, ushort right) { left.Add(right); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, int right) { left.Add(right); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, uint right) { left.Add(right); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, long right) { left.Add(right); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, ulong right) { left.Add(right); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, float right) { left.Add(right); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, double right) { left.Add(right); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, decimal right) { left.Add(right); return left; }

        public static TinyUtf16 operator +(TinyUtf16 left, (byte v, string f) right) { left.Add(right.v, right.f); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, (sbyte v, string f) right) { left.Add(right.v, right.f); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, (short v, string f) right) { left.Add(right.v, right.f); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, (ushort v, string f) right) { left.Add(right.v, right.f); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, (int v, string f) right) { left.Add(right.v, right.f); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, (uint v, string f) right) { left.Add(right.v, right.f); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, (long v, string f) right) { left.Add(right.v, right.f); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, (ulong v, string f) right) { left.Add(right.v, right.f); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, (float v, string f) right) { left.Add(right.v, right.f); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, (double v, string f) right) { left.Add(right.v, right.f); return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, (decimal v, string f) right) { left.Add(right.v, right.f); return left; }

        public static TinyUtf16 operator +(TinyUtf16 left, int? right) { if (right.HasValue) { left.Add(right.Value); } else { left.Add('?'); } return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, uint? right) { if (right.HasValue) { left.Add(right.Value); } else { left.Add('?'); } return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, INDEX? right) { if (right.HasValue) { left.Add(right.Value.Get()); } else { left.Add('?'); } return left; }
        public static TinyUtf16 operator +(TinyUtf16 left, ONFSETID? right) { if (right.HasValue) { left.Add(right.Value.Get()); } else { left.Add('?'); } return left; }

        private ref struct InterpolatedTinyUtf16Handler
        {
            private readonly Span<char> _chars;
            private int _pos;

            public InterpolatedTinyUtf16Handler(Span<char> initialBuffer)
            {
                _chars = initialBuffer;
                _pos = 0;
            }

            public void Reset()
            {
                _pos = 0;
            }

            public readonly ReadOnlySpan<char> Text => _chars.Slice(0, _pos);

            public void AppendLiteral(string? value)
            {
                if (value is not null && value.TryCopyTo(_chars.Slice(_pos)))
                {
                    _pos += value.Length;
                }
                else
                {
                    throw new InvalidOperationException("Size exceeded");
                }
            }

            public void AppendFormatted(scoped ReadOnlySpan<char> value)
            {
                if (value.TryCopyTo(_chars.Slice(_pos)))
                {
                    _pos += value.Length;
                }
                else
                {
                    throw new InvalidOperationException("Size exceeded");
                }
            }

            public void AppendFormatted<T>(T value, string? format = null) where T : ISpanFormattable
            {
                if (value.TryFormat(_chars.Slice(_pos), out int charsWritten, format ?? default, CultureInfo.InvariantCulture))
                {
                    _pos += charsWritten;
                }
                else
                {
                    throw new InvalidOperationException("Size exceeded");
                }
            }

        }

    }
}
