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
    public class My_ESE_NodeGroup(My_ESE_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.ESE), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IGetPropDataSource
    {
        public My_ESE_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_ESE);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorESE;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileESE?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileESE?.DisplayMethods;
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileESE?.MoveMethods;
        }

        public My_ESE_MethodsForGL MethodsForGL()
        {
            return MyContainer?.FileESE?.MethodsForGL;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileESE?.GetPropDataSource(nodeObjLineRef);
        }
    }
}
