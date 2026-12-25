using SimpleEndianTypes.BigTypes;
using System;

namespace SimpleEndianTypes.FantasyType.SubType.SubBig
{
    public class SubInt32Big(Action<Int32Big> SetValue, Func<Int32Big> GetValue)
        : BaseType<int, Int32Big>(SetValue, GetValue), IFantasy<int>
    {
        public override int GetValue()
        {
            return GetValueFunc().GetValue();
        }

        public override void SetValue(int value)
        {
            Int32Big v = new Int32Big();
            v.SetValue(value);
            SetValueAction(v);
        }
    }
}
