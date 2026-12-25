using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    /// <summary>
    /// Usado para diferenciar indices de internalID
    /// </summary>
    [StructLayout(LayoutKind.Explicit)]
    public readonly struct INDEX(ushort index) : IEquatable<INDEX>, IComparable<INDEX>, IEquatable<ushort>, IComparable<ushort>
    {
        [FieldOffset(0)] private readonly ushort index = index;
        public static implicit operator INDEX(ushort nun) => new INDEX(nun);
        public static implicit operator ushort(INDEX nun) => nun.index;

        public ushort Get() => index;

        public override bool Equals([NotNullWhen(true)] object obj)
        {
            return obj is INDEX i && i.index == index;
        }

        public override int GetHashCode()
        {
            return index;
        }

        public override string ToString()
        {
            return index.ToString();
        }

        public bool Equals(INDEX other)
        {
           return other.index == index;
        }

        public int CompareTo(INDEX other)
        {
           return index.CompareTo(other.index);
        }

        public bool Equals(ushort other)
        {
            return other == index;
        }

        public int CompareTo(ushort other)
        {
            return index.CompareTo(other);
        }

        public static bool operator ==(INDEX left, INDEX right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(INDEX left, INDEX right)
        {
            return !(left == right);
        }

        public static INDEX operator +(INDEX left, INDEX right)
        {
            unchecked { return new INDEX((ushort)(left.index + right.index)); }
        }

        public static INDEX operator -(INDEX left, INDEX right)
        {
            unchecked { return new INDEX((ushort)(left.index - right.index)); }
        }

        public static INDEX operator +(INDEX left, int right)
        {
            unchecked { return new INDEX((ushort)(left.index + right)); }
          
        }

        public static INDEX operator -(INDEX left, int right)
        {
            unchecked { return new INDEX((ushort)(left.index - right)); }
        }
    }
}
