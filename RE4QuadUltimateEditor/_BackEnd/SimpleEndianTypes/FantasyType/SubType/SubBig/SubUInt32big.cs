using SimpleEndianTypes.BigTypes;
using System;

namespace SimpleEndianTypes.FantasyType.SubType.SubBig
{
    public class SubUInt32Big(Action<UInt32Big> SetValue, Func<UInt32Big> GetValue)
        : BaseType<uint, UInt32Big>(SetValue, GetValue), IFantasy<uint>
    {
        public override uint GetValue()
        {
            return GetValueFunc().GetValue();
        }

        public override void SetValue(uint value)
        {
            UInt32Big v = new UInt32Big();
            v.SetValue(value);
            SetValueAction(v);
        }
    }
}
