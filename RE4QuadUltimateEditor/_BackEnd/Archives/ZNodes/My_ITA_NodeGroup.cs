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
    public class My_ITA_NodeGroup(My_Special_Container MyContainer) 
        : My_Special_NodeGroup(GroupType.ITA), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IGetPropDataSource
    {
        public My_Special_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_ITA);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorITA;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileITA?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileITA?.DisplayMethods;
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileITA?.MoveMethods;
        }

        public override SpecialMethodsForGL MethodsForGL()
        {
            return MyContainer?.FileITA?.MethodsForGL;
        }

        public override ExtrasMethodsForGL ExtrasMethodsForGL()
        {
            return MyContainer?.FileITA?.ExtrasMethodsForGL;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileITA?.GetPropDataSource(nodeObjLineRef);
        }
    }
}
