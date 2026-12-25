using AProperty.ZDatasets;
using AProperty.ZDatasets.EFF_Dataset;
using Archives.Others;
using Archives.ZFiles.common;
using Archives.ZNodes;
using Archives.ZStructs.EFF;
using GuiControl;
using Re4QuadSRC;
using SimpleEndianBinaryIO;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Archives.ZFiles.EFF
{

    public sealed class EffTable6 : EffTableBase<EffTable6_LineEntry>
    {
        public EffTable6(ZFile_EFFBLOB_Archive parent) : base(parent)
        {
            _ = new Set_Eff_Table_Base_AdvancedProps<EffTable6_LineEntry>(GetLine, GetEntryOrderID, AdvancedProps);
        }

        protected override void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && LinesContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(TableLines[ID].Line.AsSpan());
            }
            else if (LinesContainsKey(ID))
            {
                text.WriteText("$:"u8)
                .WriteDec((ushort)TableLines[ID].OrderID)
                .WriteText("  ("u8)
                .WriteDec(TableLines[ID].Line.Value.Texture_Width__EffTable6.GetValue(Endian))
                .WriteText(" x "u8)
                .WriteDec(TableLines[ID].Line.Value.Texture_Height__EffTable6.GetValue(Endian))
                .WriteText(")  ("u8)
                .WriteDec(TableLines[ID].Line.Value.Effect_Width__EffTable6.GetValue(Endian))
                .WriteText(" x "u8)
                .WriteDec(TableLines[ID].Line.Value.Effect_Height__EffTable6.GetValue(Endian))
                .WriteText(")  Count: "u8)
                .WriteDec(TableLines[ID].Line.Value.Texture_Count__EffTable6.GetValue(Endian))
                .WriteText("  [hx"u8)
                .WriteHexX2(TableLines[ID].Line.Value.Offset0x0A__EffTable6)
                .WriteText("][hx"u8)
                .WriteHexX2(TableLines[ID].Line.Value.Offset0x0B__EffTable6)
                .WriteText("]  (EFF TABLE 6)   {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("EFF TABLE 6 Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        protected override SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileEFFBLOB)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        protected override void RemoveLineID(ushort ID)
        {
            TableLines.Remove(ID);
        }

        protected override ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => TableLines);

            ushort newEntryOrderID = GetNewValidEntryOrderID();

            byte[] content = new byte[32];

            TableLines.Add(newID, (new EffTable6_LineEntry(newID, Endian, content), newEntryOrderID));
            return newID;
        }

        public override IsDataContent GetPropDataSource(ushort LineID)
        {
            return new EFF_Table6_DataContent((text) => DefineNodeText(LineID, text), TableLines[LineID].Line, AdvancedProps);
        }

        protected override ZTreeNodeGroup NodeEFF_Table()
        {
            return Parent.MyContainer.NodeEFF_Table6;
        }
    }

    public sealed unsafe class EffTable6_LineEntry : Box<My_EFF_Table6_LineStruct>, IZ__Line
    {
        private const int MAX_LINE_LENGTH = ZFileConsts.LineArrayLength_EFF_TABLE_6;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public unsafe EffTable6_LineEntry(ushort InternalLineID, Endianness Endianness, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            GetEndianness = Endianness;
            Z__SetLine_AnyOffset(0, init);
        }

        #region full line

        public ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in Value.FullArray[0]), MAX_LINE_LENGTH);
        }

        public int Z__ReturnLineHasFillMe(Span<byte> fillMe)
        {
            for (int i = 0; i < MAX_LINE_LENGTH && i < fillMe.Length; i++)
            {
                fillMe[i] = Value.FullArray[i];
            }
            return MAX_LINE_LENGTH;
        }


        public byte[] Z__ReturnLineClone()
        {
            byte[] arr = new byte[MAX_LINE_LENGTH];
            for (int i = 0; i < MAX_LINE_LENGTH; i++)
            {
                arr[i] = Value.FullArray[i];
            }
            return arr;
        }

        public int Z__ReturnLine_AnyOffset(int offsetStart, Span<byte> fillMeToGet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < MAX_LINE_LENGTH && i < offsetStart + fillMeToGet.Length; i++, j++)
            {
                fillMeToGet[j] = Value.FullArray[i];
                counter++;
            }
            return counter;
        }

        public int Z__SetLine_AnyOffset(int offsetStart, ReadOnlySpan<byte> contentToSet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < offsetStart + contentToSet.Length && i < MAX_LINE_LENGTH; i++, j++)
            {
                Value.FullArray[i] = contentToSet[j];
                counter++;
            }
            return counter;
        }

        #endregion
    }
}
