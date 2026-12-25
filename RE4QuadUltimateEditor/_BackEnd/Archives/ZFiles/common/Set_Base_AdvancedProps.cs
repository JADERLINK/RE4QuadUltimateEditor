using System;

namespace Archives.ZFiles.common
{
    public class Set_Base_AdvancedProps<TLine> where TLine : IZ__Line
    {
        protected readonly Func<ushort, TLine> GetLine;

        public Set_Base_AdvancedProps(Func<ushort, TLine> getLine, Abstract_AdvancedProps AdvancedProps) 
        {
            GetLine = getLine;
            AdvancedProps.Adv_ReturnLineHasFillMe = Adv_Z__ReturnLineHasFillMe;
            AdvancedProps.Adv_SetLine = Adv_SetLine;
            AdvancedProps.Adv_SetLine_AnyOffset = Adv_SetLine_AnyOffset;
            AdvancedProps.Adv_ReturnLine_AnyOffset = Adv_ReturnLine_AnyOffset;
        }

        #region AdvancedProps

        private int Adv_Z__ReturnLineHasFillMe(ushort ID, Span<byte> fillMe)    
        {
            return GetLine(ID).Z__ReturnLineHasFillMe(fillMe);
        }

        private int Adv_ReturnLine_AnyOffset(ushort ID, int offsetStart, Span<byte> fillMeToGet)
        {
            return GetLine(ID).Z__ReturnLine_AnyOffset(offsetStart, fillMeToGet);
        }

        private void Adv_SetLine(ushort ID, ReadOnlySpan<byte> value)
        {
            Adv_SetLine_AnyOffset(ID, 0, value);
        }

        private int Adv_SetLine_AnyOffset(ushort ID, int offsetStart, ReadOnlySpan<byte> contentToSet)
        {
            return GetLine(ID).Z__SetLine_AnyOffset(offsetStart, contentToSet);
        }

        #endregion

    }

    public class Set_None_AdvancedProps 
    {
        public Set_None_AdvancedProps(Abstract_AdvancedProps AdvancedProps)
        {
            AdvancedProps.Adv_ReturnLineHasFillMe = Adv_Z__ReturnLineHasFillMe;
            AdvancedProps.Adv_SetLine = Adv_SetLine;
            AdvancedProps.Adv_SetLine_AnyOffset = Adv_SetLine_AnyOffset;
            AdvancedProps.Adv_ReturnLine_AnyOffset = Adv_ReturnLine_AnyOffset;
        }

        private int Adv_Z__ReturnLineHasFillMe(ushort ID, Span<byte> fillMe) { return 0; }

        private int Adv_ReturnLine_AnyOffset(ushort ID, int offsetStart, Span<byte> fillMeToGet) { return 0; }

        private void Adv_SetLine(ushort ID, ReadOnlySpan<byte> value) { }

        private int Adv_SetLine_AnyOffset(ushort ID, int offsetStart, ReadOnlySpan<byte> contentToSet) { return 0; }
    }
}
