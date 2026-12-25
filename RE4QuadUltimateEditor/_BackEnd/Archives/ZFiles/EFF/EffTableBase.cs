using AProperty.ZDatasets;
using Archives.Others;
using Archives.ZFiles.common;
using Archives.ZMethods;
using Archives.ZNodes;
using SimpleEndianBinaryIO;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Archives.ZFiles.EFF
{
    public abstract class EffTableBase<EntryType>
    {
        public Dictionary<ushort, (EntryType Line, INDEX OrderID)> TableLines { get; }
       
        public ushort IdForNewLine = 0;

        /// <summary>
        /// A classe pai dessa;
        /// </summary>
        protected readonly ZFile_EFFBLOB_Archive Parent;

        /// <summary>
        /// representa o node que tem os ObjectNode
        /// </summary>
        protected abstract ZTreeNodeGroup NodeEFF_Table();

        /// <summary>
        /// Endian do arquivo;
        /// </summary>
        public Endianness Endian { get => Parent.Endian; }

        public EffTableBase(ZFile_EFFBLOB_Archive parent)
        {
            TableLines = [];
            Parent = parent;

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

            ChangeAmountCallbackMethods = new NodeChangeAmountCallbackMethods
            {
                OnDeleteNode = OnNodeChange,
                OnMoveNode = OnNodeChange
            };

            AdvancedProps = new AdvancedProps_EFF_TABLE_BASE();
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
        /// classe com os metodos usado para arrumar os index (ordem) das entrys
        /// </summary>
        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods { get; }

        public AdvancedProps_EFF_TABLE_BASE AdvancedProps { get; }


        protected virtual void OnNodeChange()
        {
            var Nodes = NodeEFF_Table().Items;
            for (int i = 0; i < Nodes.Count; i++)
            {
                ushort ObjLineRef = Nodes[i].ObjLineRef;
                SetEntryOrderID(ObjLineRef, (ushort)i);
            }
        }

        public Endianness GetEndianness()
        {
            return Endian;
        }

        protected bool LinesContainsKey(ushort InternalID)
        {
            return TableLines.ContainsKey(InternalID);
        }

        protected EntryType GetLine(ushort InternalID) 
        {
            return TableLines[InternalID].Line;
        }

        protected void SetEntryOrderID(ushort InternalID, INDEX EntryOrderID)
        {
            if (TableLines.ContainsKey(InternalID))
            {
                var o = TableLines[InternalID];
                o.OrderID = EntryOrderID;
                TableLines[InternalID] = o;
            }
        }

        protected INDEX GetEntryOrderID(ushort InternalID)
        {
            return TableLines[InternalID].OrderID;
        }

        protected INDEX GetNewValidEntryOrderID()
        {
            IEnumerable<INDEX> usedIndexs = TableLines.Values.Select(x => x.OrderID);

            ushort res = 0;
            while (true)
            {
                if (!usedIndexs.Contains(res))
                {
                    return res;
                }
                else
                {
                    res++;
                }
            }
        }

        protected abstract void RemoveLineID(ushort ID);
        protected abstract ushort AddNewLineID(byte initType);
        protected abstract SysVector4 GetNodeColor(ushort ID);
        protected abstract void DefineNodeText(ushort ID, Utf8ToWrite text);
        protected virtual void DefineFakeNodeText(ushort ID, Utf8ToWrite text) { } // todos os derifivados são uma linha
        public abstract IsDataContent GetPropDataSource(ushort LineID);
    }

    public class AdvancedProps_EFF_TABLE_BASE : Abstract_AdvancedProps 
    {
        public Func<ushort, INDEX> GetINDEX;
    }

    public class Set_Eff_Table_Base_AdvancedProps<TLine> : Set_Base_AdvancedProps<TLine> where TLine : IZ__Line
    {
        public Set_Eff_Table_Base_AdvancedProps(Func<ushort, TLine> getLine, Func<ushort, INDEX> getINDEX, AdvancedProps_EFF_TABLE_BASE AdvancedProps) : base(getLine, AdvancedProps)
        {
            AdvancedProps.GetINDEX = getINDEX;
        }
    }

}
