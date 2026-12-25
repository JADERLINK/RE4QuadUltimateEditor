using AProperty.ZDatasets;
using Archives.Others;
using Archives.ZFiles.common;
using Archives.ZMethods;
using Archives.ZStructs;
using GuiControl;
using Re4QuadSRC;
using SimpleEndianBinaryIO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Archives.ZFiles
{
    public sealed class ZFile_DSE_Archive
    {
        /// <summary>
        /// Especifica se é Big Endian ou Little Endian;
        /// </summary>
        public Endianness GetEndianness { get; }

        /// <summary>
        /// <para>aqui contem o conteudo de todos os DSE do arquivo;</para>
        /// <para>id da linha, sequencia de 12 bytes para re4 ambas as versões;</para>
        /// </summary>
        public Dictionary<ushort, My_DSE_LineEntry> Lines { get; }
        /// <summary>
        /// Id para ser usado para adicionar novas linhas;
        /// </summary>
        public ushort IdForNewLine = 0;

        public ZFile_DSE_Archive(Endianness endianness)
        {
            GetEndianness = endianness;
            Lines = [];

            DisplayMethods = new NodeDisplayMethods
            {
                DefineNodeText = DefineNodeText,
                DefineFakeNodeText = DefineFakeNodeText,
                GetNodeColor = GetNodeColor
            };

            ChangeAmountMethods = new NodeChangeAmountMethods
            {
                AddNewLineID = AddNewLineID,
                RemoveLineID = RemoveLineID
            };

            AdvancedProps = new AdvancedProps_DSE();
            _ = new Set_Base_AdvancedProps<My_DSE_LineEntry>((ushort ID) => Lines[ID], AdvancedProps);
        }


        /// <summary>
        /// classe com os metodos responsaveis pelo oque sera exibido no node;
        /// </summary>
        public NodeDisplayMethods DisplayMethods { get; }

        /// <summary>
        /// Classe com os metodos responsaveis para adicinar e remover linhas/lines
        /// </summary>
        public NodeChangeAmountMethods ChangeAmountMethods { get; }

        /// <summary>
        /// metodo para as propriedades avançadas
        /// </summary>
        public AdvancedProps_DSE AdvancedProps { get; }

        //metodos:

        #region metodos para os Nodes

        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Lines[ID].AsSpan());
            }
            else if (Lines.ContainsKey(ID))
            {
                ushort Room_ID = Lines[ID].Value.Room_ID.GetValue(GetEndianness);
                ushort Sound_ID_0 = Lines[ID].Value.Sound_ID_0.GetValue(GetEndianness);
                ushort Sound_ID_1 = Lines[ID].Value.Sound_ID_1.GetValue(GetEndianness);
                ushort Sound_ID_2 = Lines[ID].Value.Sound_ID_2.GetValue(GetEndianness);
                ushort Sound_ID_3 = Lines[ID].Value.Sound_ID_3.GetValue(GetEndianness);
                ushort Sound_ID_4 = Lines[ID].Value.Sound_ID_4.GetValue(GetEndianness);

                text.WriteText("RoomID R"u8).WriteHexX3(Room_ID).WriteText(" SoundID 0x"u8).WriteHex(Sound_ID_0);

                if (Sound_ID_1 != 0xFFFF) { text.WriteText(" SoundID1 0x"u8).WriteHex(Sound_ID_1); }
                if (Sound_ID_2 != 0xFFFF) { text.WriteText(" SoundID2 0x"u8).WriteHex(Sound_ID_2); }
                if (Sound_ID_3 != 0xFFFF) { text.WriteText(" SoundID3 0x"u8).WriteHex(Sound_ID_3); }
                if (Sound_ID_4 != 0xFFFF) { text.WriteText(" SoundID4 0x"u8).WriteHex(Sound_ID_4); }
            }
            else
            {
                text.WriteText("DSE Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            // aqui é sempre uma linha
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            return MyStyle.NodeColorEntry;
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);

            byte[] content = new byte[12];
            for (int i = 0; i < 8; i++)
            {
                content[i + 4] = 0xFF;
            }

            Lines.Add(newID, new My_DSE_LineEntry(newID, GetEndianness, content));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
        }

        #endregion


        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_DSE_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID], AdvancedProps);
        }
    }

    public sealed unsafe class My_DSE_LineEntry : Box<My_DSE_LineStruct>, IZ__Line
    {
        private const int MAX_LINE_LENGTH = ZFileConsts.LineArrayLength_DSE;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public unsafe My_DSE_LineEntry(ushort InternalLineID, Endianness Endianness, ReadOnlySpan<byte> init)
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

    public class AdvancedProps_DSE : Abstract_AdvancedProps { }
}
