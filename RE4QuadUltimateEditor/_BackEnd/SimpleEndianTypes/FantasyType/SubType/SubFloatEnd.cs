using SimpleEndianBinaryIO;
using System;

namespace SimpleEndianTypes.FantasyType.SubType
{
    public class SubFloatEnd(Action<FloatEnd> SetValue, Func<FloatEnd> GetValue, Func<Endianness> GetEndianness) 
        : BaseTypeEnd<ufloat, FloatEnd>(SetValue, GetValue, GetEndianness), IFantasy<ufloat>
    {
        public override ufloat GetValue()
        {
            ufloat ufloat = new ufloat();
            ufloat.SetUInt32(GetValueFunc().GetUInt32(GetEndianFunc()));
            return ufloat;
        }

        public override void SetValue(ufloat value)
        {
            FloatEnd v = new FloatEnd();
            v.SetUInt32(value.GetUInt32(), GetEndianFunc());
            SetValueAction(v);
        }
    }
}
