using SimpleEndianTypes.BigTypes;
using System;

namespace SimpleEndianTypes.FantasyType.SubType.SubBig
{
    public class SubInt64Big(Action<Int64Big> SetValue, Func<Int64Big> GetValue)
        : BaseType<long, Int64Big>(SetValue, GetValue), IFantasy<long>
    {
        public override long GetValue()
        {
            return GetValueFunc().GetValue();
        }

        public override void SetValue(long value)
        {
            Int64Big v = new Int64Big();
            v.SetValue(value);
            SetValueAction(v);
        }
    }
}
