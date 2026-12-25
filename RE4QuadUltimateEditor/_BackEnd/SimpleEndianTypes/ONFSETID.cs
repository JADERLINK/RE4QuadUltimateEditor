using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    /// <summary>
    /// Usado para diferenciar IDs de OnfsetID
    /// </summary>
    [StructLayout(LayoutKind.Explicit)]
    public readonly struct ONFSETID(ushort onfsetID) : IEquatable<ONFSETID>, IComparable<ONFSETID>, IEquatable<ushort>, IComparable<ushort>
    {
        [FieldOffset(0)] private readonly ushort onfsetID = onfsetID;
        public static implicit operator ONFSETID(ushort nun) => new ONFSETID(nun);
        public static implicit operator ushort(ONFSETID nun) => nun.onfsetID;

        public ushort Get() => onfsetID;

        public override bool Equals([NotNullWhen(true)] object obj)
        {
            return obj is ONFSETID i && i.onfsetID == onfsetID;
        }

        public override int GetHashCode()
        {
            return onfsetID;
        }

        public override string ToString()
        {
            return onfsetID.ToString();
        }

        public bool Equals(ONFSETID other)
        {
           return other.onfsetID == onfsetID;
        }

        public int CompareTo(ONFSETID other)
        {
           return onfsetID.CompareTo(other.onfsetID);
        }

        public bool Equals(ushort other)
        {
            return other == onfsetID;
        }

        public int CompareTo(ushort other)
        {
            return onfsetID.CompareTo(other);
        }

        public static bool operator ==(ONFSETID left, ONFSETID right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ONFSETID left, ONFSETID right)
        {
            return !(left == right);
        }

        public static ONFSETID operator +(ONFSETID left, ONFSETID right)
        {
            unchecked { return new ONFSETID((ushort)(left.onfsetID + right.onfsetID)); }
        }

        public static ONFSETID operator -(ONFSETID left, ONFSETID right)
        {
            unchecked { return new ONFSETID((ushort)(left.onfsetID - right.onfsetID)); }
        }

        public static ONFSETID operator +(ONFSETID left, int right)
        {
            unchecked { return new ONFSETID((ushort)(left.onfsetID + right)); }
          
        }

        public static ONFSETID operator -(ONFSETID left, int right)
        {
            unchecked { return new ONFSETID((ushort)(left.onfsetID - right)); }
        }
    }
}
