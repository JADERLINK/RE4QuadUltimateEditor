using System.Collections.Generic;
using SimpleEndianBinaryIO;
using Re4QuadSRC.Enums;
using Archives.ZFiles.EFF;
using Archives.ZContainer;

namespace Archives.ZFiles
{
    public sealed class ZFile_EFFBLOB_Archive
    {
        /// <summary>
        /// Endian do arquivo
        /// </summary>
        public Endianness Endian { get; }

        /// <summary>
        /// Table_0_TPL_Texture_IDs, (byte[8] Line, ushort OrderID)
        /// </summary>
        public EffTable0 _Table0 { get; }

        /// <summary>
        /// Table_1_Ref_Effect_0, (byte[8] Line, ushort OrderID)
        /// </summary>
        public EffTable1 _Table1 { get; }

        /// <summary>
        /// Table_2_EAR_Links, (byte[8] Line, ushort OrderID)
        /// </summary>
        public EffTable2 _Table2 { get; }

        /// <summary>
        /// Table_3_Effect_Path_IDs, (byte[8] Line, ushort OrderID)
        /// </summary>
        public EffTable3 _Table3 { get; }

        /// <summary>
        /// Table_4_BIN_Model_IDs, (byte[8] Line, ushort OrderID)
        /// </summary>
        public EffTable4 _Table4 { get; }

        /// <summary>
        /// Table_6_TextureData, (byte[32] Line, ushort OrderID)
        /// </summary>
        public EffTable6 _Table6 { get; }

        /// <summary>
        /// Table_7_Effect_0_Group, byte[48 -2] //não tem os bytes do campo quantidade;
        /// </summary>
        public EffTableEffectGroup _Table7_Effect0_Group { get; }

        /// <summary>
        /// Table_8_Effect_1_Group, byte[48 -2] //não tem os bytes do campo quantidade;
        /// </summary>
        public EffTableEffectGroup _Table8_Effect1_Group { get; }

        /// <summary>
        /// entries dos groups das tables 7 e 8
        /// <para>Ordem das entrys</para>
        /// <para>internalID, (byte[300] Line, ushort EntryOrder{Indice}, ushort GroupID{Indice}, byte tableID{7 ou 8})</para>
        /// </summary>
        public EffTableEffectEntry _TableEffectEntry { get; }

        /// <summary>
        /// Table_9_Paths_Entry, byte[40], listagem com as entry
        /// <para> Table_9_Paths_Order_Group (groups, e ordem das entry) </para>
        /// <para> ushort internal_Id_da_Table_9_Paths_Entry, (ushort Order_index, ushort GroupID_ordem_dos_grupos) </para>
        /// </summary>
        public EffTable9 _Table9 { get; }

        public Dictionary<EffectEntryTableID, EffTableEffectGroup> _TableEffectGroups { get; }

        public My_EFF_Container MyContainer { get; }

        public ZFile_EFFBLOB_Archive(Endianness Endian, My_EFF_Container MyContainer)
        {
            this.Endian = Endian;
            this.MyContainer = MyContainer;
            _Table0 = new EffTable0(this);
            _Table1 = new EffTable1(this);
            _Table2 = new EffTable2(this);
            _Table3 = new EffTable3(this);
            _Table4 = new EffTable4(this);
            _Table6 = new EffTable6(this);
            _Table9 = new EffTable9(this);
            _Table7_Effect0_Group = new EffTableEffectGroup(this, EffectEntryTableID.Table7);
            _Table8_Effect1_Group = new EffTableEffectGroup(this, EffectEntryTableID.Table8);
            _TableEffectEntry = new EffTableEffectEntry(this);

            _TableEffectGroups = new Dictionary<EffectEntryTableID, EffTableEffectGroup>
            {
                { EffectEntryTableID.Table7, _Table7_Effect0_Group },
                { EffectEntryTableID.Table8, _Table8_Effect1_Group }
            };
        }
    
    }
}
