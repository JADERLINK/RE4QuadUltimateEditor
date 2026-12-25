using SimpleEndianBinaryIO;
using System;

namespace SimpleEndianTypes.FantasyType.SubType
{
    public class SubUInt64End(Action<UInt64End> SetValue, Func<UInt64End> GetValue, Func<Endianness> GetEndianness) 
        : BaseTypeEnd<ulong, UInt64End>(SetValue, GetValue, GetEndianness), IFantasy<ulong>
    {
        public override ulong GetValue()
        {
            return GetValueFunc().GetValue(GetEndianFunc());
        }

        public override void SetValue(ulong value)
        {
            UInt64End v = new UInt64End();
            v.SetValue(value, GetEndianFunc());
            SetValueAction(v);
        }
    }
}
