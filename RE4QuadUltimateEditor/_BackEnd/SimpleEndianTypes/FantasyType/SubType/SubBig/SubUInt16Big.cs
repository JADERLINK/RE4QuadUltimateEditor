using SimpleEndianTypes.BigTypes;
using System;

namespace SimpleEndianTypes.FantasyType.SubType.SubBig
{
    public class SubUInt16Big(Action<UInt16Big> SetValue, Func<UInt16Big> GetValue) 
        : BaseType<ushort, UInt16Big>(SetValue, GetValue), IFantasy<ushort>
    {
        public override ushort GetValue()
        {
            return GetValueFunc().GetValue();
        }

        public override void SetValue(ushort value)
        {
            UInt16Big v = new UInt16Big();
            v.SetValue(value);
            SetValueAction(v);
        }
    }
}
