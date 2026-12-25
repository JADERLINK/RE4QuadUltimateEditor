using SimpleEndianBinaryIO;
using System;

namespace SimpleEndianTypes.FantasyType.SubType
{
    public class SubInt32End(Action<Int32End> SetValue, Func<Int32End> GetValue, Func<Endianness> GetEndianness) 
        : BaseTypeEnd<int, Int32End>(SetValue, GetValue, GetEndianness), IFantasy<int>
    {
        public override int GetValue()
        {
            return GetValueFunc().GetValue(GetEndianFunc());
        }

        public override void SetValue(int value)
        {
            Int32End v = new Int32End();
            v.SetValue(value, GetEndianFunc());
            SetValueAction(v);
        }
    }
}
