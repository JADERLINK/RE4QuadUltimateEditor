using System;

namespace Archives.ZFiles.common
{
    public abstract class Abstract_AdvancedProps
    {
        public Func<ushort, Span<byte>, int> Adv_ReturnLineHasFillMe;
        public Action<ushort, ReadOnlySpan<byte>> Adv_SetLine;
        public Func<ushort, int, ReadOnlySpan<byte>, int> Adv_SetLine_AnyOffset;
        public Func<ushort, int, Span<byte>, int> Adv_ReturnLine_AnyOffset;
    }
}
