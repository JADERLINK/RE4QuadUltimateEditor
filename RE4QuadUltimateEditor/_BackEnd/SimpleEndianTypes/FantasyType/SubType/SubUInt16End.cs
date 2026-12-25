using SimpleEndianBinaryIO;
using System;

namespace SimpleEndianTypes.FantasyType.SubType
{
    public class SubUInt16End(Action<UInt16End> SetValue, Func<UInt16End> GetValue, Func<Endianness> GetEndianness) 
        : BaseTypeEnd<ushort, UInt16End>(SetValue, GetValue, GetEndianness), IFantasy<ushort>
    {
        public override ushort GetValue()
        {
            return GetValueFunc().GetValue(GetEndianFunc());
        }

        public override void SetValue(ushort value)
        {
            UInt16End v = new UInt16End();
            v.SetValue(value, GetEndianFunc());
            SetValueAction(v);
        }
    }
}
