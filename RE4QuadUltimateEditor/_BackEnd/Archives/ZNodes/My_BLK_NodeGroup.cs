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
    public class My_BLK_Table1_NodeGroup(My_BLK_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.BLK_Table1), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IChangeAmountIndexFix, IGetPropDataSource
    {
        public My_BLK_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_BLK_Table1);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorBLK;
        }

        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileBLK?.BLK_Table1?.ChangeAmountCallbackMethods;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileBLK?.BLK_Table1?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileBLK?.BLK_Table1?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileBLK?.BLK_Table1?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return NodeMoveMethods.GetMoveMethodNull;
        }
    }

    public class My_BLK_Table2_NodeGroup(My_BLK_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.BLK_Table2), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IChangeAmountIndexFix, IGetPropDataSource
    {
        public My_BLK_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_BLK_Table2);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorBLK;
        }

        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileBLK?.BLK_Table2?.ChangeAmountCallbackMethods;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileBLK?.BLK_Table2?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileBLK?.BLK_Table2?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileBLK?.BLK_Table2?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileBLK?.BLK_Table2?.MoveMethods;
        }

        public My_BLK_MethodsForGL MethodsForGL()
        {
            return MyContainer?.FileBLK?.BLK_Table2?.MethodsForGL;
        }

    }

    public class My_BLK_Table3_NodeGroup(My_BLK_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.BLK_Table3), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IChangeAmountIndexFix, IGetPropDataSource
    {
        public My_BLK_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_BLK_Table3);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorBLK;
        }

        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileBLK?.BLK_Table3?.ChangeAmountCallbackMethods;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileBLK?.BLK_Table3?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileBLK?.BLK_Table3?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileBLK?.BLK_Table3?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return NodeMoveMethods.GetMoveMethodNull;
        }
    }
}
