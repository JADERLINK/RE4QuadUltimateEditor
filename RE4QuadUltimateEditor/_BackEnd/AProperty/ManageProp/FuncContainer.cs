using System;

namespace AProperty.ManageProp
{
    public class FuncContainer<T>(Func<T> func)
    {
        private Func<T> _func = func;

        public void SetFunc(Func<T> func) { _func = func; }

        public T CallFunc() { return _func(); }
    }

    public static class FuncUtils 
    {
        public static Func<bool> ReturnTrue { get; private set; } = () => true;
        public static Func<bool> ReturnFalse { get; private set; } = () => false;
    }

}
