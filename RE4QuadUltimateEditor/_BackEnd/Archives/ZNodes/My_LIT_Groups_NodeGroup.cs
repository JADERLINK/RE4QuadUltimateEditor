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
    public class My_LIT_Groups_NodeGroup(My_LIT_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.LIT_GROUPS), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IGetPropDataSource
    {
        public My_LIT_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_LIT_GROUPS);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorLIT_GROUPS;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileLIT?.LightGroups?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileLIT?.LightGroups?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileLIT?.LightGroups?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileLIT?.LightGroups?.MoveMethods;
        }
    }
}