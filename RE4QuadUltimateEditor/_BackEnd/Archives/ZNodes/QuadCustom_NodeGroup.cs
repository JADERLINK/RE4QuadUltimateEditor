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
    public class QuadCustom_NodeGroup(QuadCustom_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.QUAD_CUSTOM), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IGetPropDataSource
    {
        public QuadCustom_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_QuadCustom);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorQuadCustom;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileQuadCustom?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileQuadCustom?.DisplayMethods;
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileQuadCustom?.MoveMethods;
        }

        public QuadCustomMethodsForGL MethodsForGL()
        {
            return MyContainer?.FileQuadCustom?.MethodsForGL;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileQuadCustom?.GetPropDataSource(nodeObjLineRef);
        }
    }
}
