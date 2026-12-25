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
    public class My_SAR_NodeGroup(My_SAR_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.SAR), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IGetPropDataSource
    {
        public My_SAR_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_SAR);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorSAR;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileSAR?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileSAR?.DisplayMethods;
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileSAR?.MoveMethods;
        }

        public My_SAR_MethodsForGL MethodsForGL()
        {
            return MyContainer?.FileSAR?.MethodsForGL;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileSAR?.GetPropDataSource(nodeObjLineRef);
        }

        
    }
}
