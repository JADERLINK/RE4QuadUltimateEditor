using SimpleEndianBinaryIO;
using System;

namespace SimpleEndianTypes.FantasyType.SubType
{
    public class SubInt64End(Action<Int64End> SetValue, Func<Int64End> GetValue, Func<Endianness> GetEndianness) 
        : BaseTypeEnd<long, Int64End>(SetValue, GetValue, GetEndianness), IFantasy<long>
    {
        public override long GetValue()
        {
            return GetValueFunc().GetValue(GetEndianFunc());
        }

        public override void SetValue(long value)
        {
            Int64End v = new Int64End();
            v.SetValue(value, GetEndianFunc());
            SetValueAction(v);
        }
    }
}
