using SimpleEndianTypes.BigTypes;
using System;

namespace SimpleEndianTypes.FantasyType.SubType.SubBig
{
    public class SubInt16Big(Action<Int16Big> SetValue, Func<Int16Big> GetValue) 
        : BaseType<short, Int16Big>(SetValue, GetValue), IFantasy<short>
    {
        public override short GetValue()
        {
            return GetValueFunc().GetValue();
        }

        public override void SetValue(short value)
        {
            Int16Big v = new Int16Big();
            v.SetValue(value);
            SetValueAction(v);
        }
    }
}
