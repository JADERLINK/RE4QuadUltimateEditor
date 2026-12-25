using SimpleEndianTypes.BigTypes;
using System;

namespace SimpleEndianTypes.FantasyType.SubType.SubBig
{
    public class SubUInt64Big(Action<UInt64Big> SetValue, Func<UInt64Big> GetValue)
        : BaseType<ulong, UInt64Big>(SetValue, GetValue), IFantasy<ulong>
    {
        public override ulong GetValue()
        {
            return GetValueFunc().GetValue();
        }

        public override void SetValue(ulong value)
        {
            UInt64Big v = new UInt64Big();
            v.SetValue(value);
            SetValueAction(v);
        }
    }
}
