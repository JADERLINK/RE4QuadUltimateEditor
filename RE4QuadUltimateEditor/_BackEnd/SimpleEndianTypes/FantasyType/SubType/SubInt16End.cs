using SimpleEndianBinaryIO;
using System;

namespace SimpleEndianTypes.FantasyType.SubType
{
    public class SubInt16End(Action<Int16End> SetValue, Func<Int16End> GetValue, Func<Endianness> GetEndianness) 
        : BaseTypeEnd<short, Int16End>(SetValue, GetValue, GetEndianness), IFantasy<short>
    {
        public override short GetValue()
        {
            return GetValueFunc().GetValue(GetEndianFunc());
        }

        public override void SetValue(short value)
        {
            Int16End v = new Int16End();
            v.SetValue(value, GetEndianFunc());
            SetValueAction(v);
        }
    }
}
