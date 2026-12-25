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
    public class My_AEV_NodeGroup(My_Special_Container MyContainer) 
        : My_Special_NodeGroup(GroupType.AEV), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IGetPropDataSource
    {
        public My_Special_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_AEV);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorAEV;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileAEV?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileAEV?.DisplayMethods;
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileAEV?.MoveMethods;
        }

        public override SpecialMethodsForGL MethodsForGL()
        {
            return MyContainer?.FileAEV?.MethodsForGL;
        }

        public override ExtrasMethodsForGL ExtrasMethodsForGL() 
        {
            return MyContainer?.FileAEV?.ExtrasMethodsForGL;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileAEV?.GetPropDataSource(nodeObjLineRef);
        }
    }
}
