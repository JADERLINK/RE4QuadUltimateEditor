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
    public class My_DSE_NodeGroup(My_DSE_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.DSE), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IGetPropDataSource
    {
        public My_DSE_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_DSE);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorDSE;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileDSE?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileDSE?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileDSE?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return NodeMoveMethods.GetMoveMethodNull;
        }
    }
}
