using SimpleEndianBinaryIO;
using System;

namespace SimpleEndianTypes.FantasyType.SubType
{
    public class SubUInt32End(Action<UInt32End> SetValue, Func<UInt32End> GetValue, Func<Endianness> GetEndianness) 
        : BaseTypeEnd<uint, UInt32End>(SetValue, GetValue, GetEndianness), IFantasy<uint>
    {
        public override uint GetValue()
        {
            return GetValueFunc().GetValue(GetEndianFunc());
        }

        public override void SetValue(uint value)
        {
            UInt32End v = new UInt32End();
            v.SetValue(value, GetEndianFunc());
            SetValueAction(v);
        }
    }
}
