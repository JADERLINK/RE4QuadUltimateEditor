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
    public class My_LIT_Entrys_NodeGroup(My_LIT_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.LIT_ENTRYS), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IChangeAmountIndexFix, IGetPropDataSource
    {
        public My_LIT_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_LIT_ENTRYS);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorLIT_ENTRYS;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileLIT?.LightEntrys?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileLIT?.LightEntrys?.DisplayMethods;
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileLIT?.LightEntrys?.MoveMethods;
        }
        public My_LIT_Entry_MethodsForGL MethodsForGL()
        {
            return MyContainer?.FileLIT?.LightEntrys?.MethodsForGL;
        }

        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileLIT?.LightEntrys?.ChangeAmountCallbackMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileLIT?.LightEntrys?.GetPropDataSource(nodeObjLineRef);
        }
    }
}
