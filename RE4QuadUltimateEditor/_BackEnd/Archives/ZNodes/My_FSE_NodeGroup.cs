using AProperty.ZDatasets;
using Archives.Interfaces;
using Archives.Others;
using Archives.ZContainer;
using Archives.ZMethods;
using Archives.ZMethodsForGL;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadSRC.Enums;

namespace Archives.ZNodes
{
    public class My_FSE_NodeGroup(My_FSE_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.FSE), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IGetPropDataSource
    {
        public My_FSE_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_FSE);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorFSE;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileFSE?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileFSE?.DisplayMethods;
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileFSE?.MoveMethods;
        }

        public My_FSE_MethodsForGL MethodsForGL()
        {
            return MyContainer?.FileFSE?.MethodsForGL;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileFSE?.GetPropDataSource(nodeObjLineRef);
        }
    }
}
