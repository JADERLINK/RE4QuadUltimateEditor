using SimpleEndianBinaryIO;
using System;

namespace SimpleEndianTypes.FantasyType.SubType
{
    public abstract class BaseType<T, END>(Action<END> SetValue, Func<END> GetValue) : IFantasy<T>
    {
        protected Action<END> SetValueAction = SetValue;
        protected Func<END> GetValueFunc = GetValue;

        public abstract T GetValue();
        public abstract void SetValue(T value);
    }

    public abstract class BaseTypeEnd<T, END>(Action<END> SetValue, Func<END> GetValue, Func<Endianness> GetEndianness) : IFantasy<T>
    {
        protected Action<END> SetValueAction = SetValue;
        protected Func<END> GetValueFunc = GetValue;
        protected Func<Endianness> GetEndianFunc = GetEndianness;

        public abstract T GetValue();
        public abstract void SetValue(T value);
    }

}
