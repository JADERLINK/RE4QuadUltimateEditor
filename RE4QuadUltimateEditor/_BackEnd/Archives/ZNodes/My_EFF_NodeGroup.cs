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
    public abstract class My_EFF_NodeGroup(My_EFF_Container MyContainer, GroupType GroupType) 
        : ZTreeNodeGroup(GroupType), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IChangeAmountIndexFix, IGetPropDataSource
    {
        public My_EFF_Container MyContainer { get; private init; } = MyContainer;

        public abstract NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods();

        public abstract NodeChangeAmountMethods ChangeAmountMethods();

    }

    public class My_EFF_Table0_NodeGroup(My_EFF_Container MyContainer) : My_EFF_NodeGroup(MyContainer, GroupType.EFF_Table0)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_EFF_Table0);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorEFF_Table0;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileEFF?._Table0?.ChangeAmountCallbackMethods;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileEFF?._Table0?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileEFF?._Table0?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileEFF?._Table0?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return NodeMoveMethods.GetMoveMethodNull;
        }
    }

    public class My_EFF_Table1_NodeGroup(My_EFF_Container MyContainer) : My_EFF_NodeGroup(MyContainer, GroupType.EFF_Table1)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_EFF_Table1);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorEFF_Table1;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileEFF?._Table1?.ChangeAmountCallbackMethods;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileEFF?._Table1?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileEFF?._Table1?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileEFF?._Table1?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return NodeMoveMethods.GetMoveMethodNull;
        }
    }

    public class My_EFF_Table2_NodeGroup(My_EFF_Container MyContainer) : My_EFF_NodeGroup(MyContainer, GroupType.EFF_Table2)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_EFF_Table2);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorEFF_Table2;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileEFF?._Table2?.ChangeAmountCallbackMethods;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileEFF?._Table2?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileEFF?._Table2?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileEFF?._Table2?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return NodeMoveMethods.GetMoveMethodNull;
        }
    }

    public class My_EFF_Table3_NodeGroup(My_EFF_Container MyContainer) : My_EFF_NodeGroup(MyContainer, GroupType.EFF_Table3)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_EFF_Table3);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorEFF_Table3;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileEFF?._Table3?.ChangeAmountCallbackMethods;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileEFF?._Table3?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileEFF?._Table3?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileEFF?._Table3?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return NodeMoveMethods.GetMoveMethodNull;
        }
    }

    public class My_EFF_Table4_NodeGroup(My_EFF_Container MyContainer) : My_EFF_NodeGroup(MyContainer, GroupType.EFF_Table4)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_EFF_Table4);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorEFF_Table4;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileEFF?._Table4?.ChangeAmountCallbackMethods;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileEFF?._Table4?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileEFF?._Table4?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileEFF?._Table4?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return NodeMoveMethods.GetMoveMethodNull;
        }
    }

    public class My_EFF_Table6_NodeGroup(My_EFF_Container MyContainer) : My_EFF_NodeGroup(MyContainer, GroupType.EFF_Table6)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_EFF_Table6);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorEFF_Table6;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileEFF?._Table6?.ChangeAmountCallbackMethods;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileEFF?._Table6?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileEFF?._Table6?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileEFF?._Table6?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return NodeMoveMethods.GetMoveMethodNull;
        }
    }


    public abstract class My_EFF_EffectGroup_NodeGroup(My_EFF_Container MyContainer, GroupType GroupType) 
        : ZTreeNodeGroup(GroupType), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IChangeAmountIndexFix, IGetPropDataSource
    {
        public My_EFF_Container MyContainer { get; private init; } = MyContainer;

        public abstract NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods();

        public abstract NodeChangeAmountMethods ChangeAmountMethods();

        public abstract My_EFF_EffectGroup_MethodsForGL MethodsForGL();
    }

    public class My_EFF_EffectGroup7_NodeGroup(My_EFF_Container MyContainer) 
        : My_EFF_EffectGroup_NodeGroup(MyContainer, GroupType.EFF_Table7_Effect_0)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_EFF_Table7_Effect_0);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorEFF_Table7_Effect_0;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer.FileEFF._Table7_Effect0_Group.ChangeAmountCallbackMethods;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer.FileEFF._Table7_Effect0_Group.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer.FileEFF._Table7_Effect0_Group.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer.FileEFF._Table7_Effect0_Group.GetPropDataSource(nodeObjLineRef);
        }

        public override My_EFF_EffectGroup_MethodsForGL MethodsForGL()
        {
            return MyContainer.FileEFF._Table7_Effect0_Group.MethodsForGL;
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer.FileEFF._Table7_Effect0_Group.MoveMethods;
        }
    }

    public class My_EFF_EffectGroup8_NodeGroup(My_EFF_Container MyContainer) 
        : My_EFF_EffectGroup_NodeGroup(MyContainer, GroupType.EFF_Table8_Effect_1)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_EFF_Table8_Effect_1);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorEFF_Table8_Effect_1;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer.FileEFF._Table8_Effect1_Group.ChangeAmountCallbackMethods;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer.FileEFF._Table8_Effect1_Group.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer.FileEFF._Table8_Effect1_Group.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer.FileEFF._Table8_Effect1_Group.GetPropDataSource(nodeObjLineRef);
        }

        public override My_EFF_EffectGroup_MethodsForGL MethodsForGL()
        {
            return MyContainer.FileEFF._Table8_Effect1_Group.MethodsForGL;
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer.FileEFF._Table8_Effect1_Group.MoveMethods;
        }
    }

    public class My_EFF_EffectEntry_NodeGroup(My_EFF_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.EFF_EffectEntry), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IChangeAmountIndexFix, IGetPropDataSource
    {
        public My_EFF_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_EFF_EffectEntry);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorEFF_EffectEntry;
        }

        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer.FileEFF._TableEffectEntry.ChangeAmountCallbackMethods;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer.FileEFF._TableEffectEntry.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer.FileEFF._TableEffectEntry.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer.FileEFF._TableEffectEntry.GetPropDataSource(nodeObjLineRef);
        }

        public My_EFF_EffectEntry_MethodsForGL MethodsForGL() 
        {
            return MyContainer.FileEFF._TableEffectEntry.MethodsForGL;
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer.FileEFF._TableEffectEntry.MoveMethods;
        }
    }

    public class My_EFF_Table9Entry_NodeGroup(My_EFF_Container MyContainer) 
        : ZTreeNodeGroup(GroupType.EFF_Table9), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IChangeAmountIndexFix, IGetPropDataSource
    {
        public My_EFF_Container MyContainer { get; private init; } = MyContainer;

        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_EFF_Table9);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorEFF_Table9;
        }

        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer.FileEFF._Table9.ChangeAmountCallbackMethods;
        }

        public NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer.FileEFF._Table9.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer.FileEFF._Table9.DisplayMethods;
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer.FileEFF._Table9.MoveMethods;
        }

        public My_EFF_Table9Entry_MethodsForGL MethodsForGL() 
        {
            return MyContainer.FileEFF._Table9.MethodsForGL;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer.FileEFF._Table9.GetPropDataSource(nodeObjLineRef);
        }
    }
}
