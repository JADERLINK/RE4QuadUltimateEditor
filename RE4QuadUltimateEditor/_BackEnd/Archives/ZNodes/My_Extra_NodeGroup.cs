using AProperty.ZDatasets;
using Archives.Interfaces;
using Archives.Others;
using Archives.ZContainer;
using Archives.ZMethods;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadSRC.Enums;

namespace Archives.ZNodes
{
    public class My_Extra_NodeGroup(My_Special_Container MyContainer)
        : ZTreeNodeGroup(GroupType.EXTRAS), INodeDisplayMethods, INodeMoveMethods, IGetPropDataSource
    {
        public My_Special_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_EXTRAS);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorEXTRAS;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.Extras?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            ZFiles.AssociationObj? r = MyContainer.Extras.GetAssociationObj(nodeObjLineRef);
            ushort rLineID = r?.LineID ?? ushort.MaxValue;
            if (r != null && r?.FileFormat == SpecialFileFormat.AEV)
            {
                return MyContainer?.FileAEV?.GetPropDataSource(rLineID, true, nodeObjLineRef);
            }
            else if (r != null && r?.FileFormat == SpecialFileFormat.ITA)
            {
                return MyContainer?.FileITA?.GetPropDataSource(rLineID, true, nodeObjLineRef);
            }
            else
            {
                return null;
            }
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.Extras?.MoveMethods;
        }  
    }
}
