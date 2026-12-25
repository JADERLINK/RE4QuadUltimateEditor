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
    public abstract class My_CAM_NodeGroup(My_CAM_Container MyContainer, GroupType group)
        : ZTreeNodeGroup(group), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IGetPropDataSource
    {
        public My_CAM_Container MyContainer { get; private init; } = MyContainer;

        public abstract NodeChangeAmountMethods ChangeAmountMethods();

        public abstract override NodeDisplayMethods DisplayMethods();

        public abstract override NodeMoveMethods MoveMethods();
     
    }

    public abstract class My_CAM_NodeIndexGroup(My_CAM_Container MyContainer, GroupType group) : My_CAM_NodeGroup(MyContainer, group), IChangeAmountIndexFix
    {
        public abstract NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods();
    }

    public class My_CAM_Table1_NodeGroup(My_CAM_Container MyContainer) : My_CAM_NodeIndexGroup(MyContainer, GroupType.CAM_Table1)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_CAM_Table1);

            if (Items.Count != MyContainer.NodeCAM_Table2.Items.Count)
            {
                TextUtf8.WriteText("  |  ").WriteText(LangText.CAM_Table1and2_Warning);
            }
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorCAM_Table1;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table1?.ChangeAmountCallbackMethods;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table1?.ChangeAmountMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table1?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileCAM?.CAM_Table1?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return NodeMoveMethods.GetMoveMethodNull;
        }
    }

    public class My_CAM_Table2_NodeGroup(My_CAM_Container MyContainer) : My_CAM_NodeIndexGroup(MyContainer, GroupType.CAM_Table2)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_CAM_Table2);

            if (Items.Count != MyContainer.NodeCAM_Table1.Items.Count)
            {
                TextUtf8.WriteText("  |  ").WriteText(LangText.CAM_Table1and2_Warning);
            }
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorCAM_Table2;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table2?.ChangeAmountMethods;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table2?.ChangeAmountCallbackMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table2?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileCAM?.CAM_Table2?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table2?.MoveMethods;
        }

        public My_CAM_Table2_MethodsForGL MethodsForGL => MyContainer?.FileCAM?.CAM_Table2?.MethodsForGL;
    }

    public class My_CAM_Table3_NodeGroup(My_CAM_Container MyContainer) : My_CAM_NodeIndexGroup(MyContainer, GroupType.CAM_Table3)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_CAM_Table3);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorCAM_Table3;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table3?.ChangeAmountMethods;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table3?.ChangeAmountCallbackMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table3?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileCAM?.CAM_Table3?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table3?.MoveMethods;
        }
    }

    public class My_CAM_Table4_NodeGroup(My_CAM_Container MyContainer) : My_CAM_NodeIndexGroup(MyContainer, GroupType.CAM_Table4)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_CAM_Table4);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorCAM_Table4;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table4?.ChangeAmountMethods;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table4?.ChangeAmountCallbackMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileCAM?.CAM_Table4?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileCAM?.CAM_Table4?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return NodeMoveMethods.GetMoveMethodNull;
        }
    }

    public class My_CAM_TriggerZonePoints_NodeGroup(My_CAM_Container MyContainer) : My_CAM_NodeIndexGroup(MyContainer, GroupType.CAM_TRIGGERZONE_POINT)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_CAM_TriggerZonePoints);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorCAM_Table2;
        }
        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileCAM?.CAM_TriggerZone_Points?.ChangeAmountMethods;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileCAM?.CAM_TriggerZone_Points?.ChangeAmountCallbackMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileCAM?.CAM_TriggerZone_Points?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileCAM?.CAM_TriggerZone_Points?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileCAM?.CAM_TriggerZone_Points?.MoveMethods;
        }

        public My_CAM_TriggerZone_Points_MethodsForGL MethodsForGL => MyContainer?.FileCAM?.CAM_TriggerZone_Points?.MethodsForGL;
    }

    public class My_CAM_Camera_Objects_NodeGroup(My_CAM_Container MyContainer) : My_CAM_NodeIndexGroup(MyContainer, GroupType.CAM_CAMERA_OBJECT)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_CAM_Camera_Objects);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorCAM_Table3;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileCAM?.CAM_Camera_Objects?.ChangeAmountMethods;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileCAM?.CAM_Camera_Objects?.ChangeAmountCallbackMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileCAM?.CAM_Camera_Objects?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileCAM?.CAM_Camera_Objects?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileCAM?.CAM_Camera_Objects?.MoveMethods;
        }

        public My_CAM_Camera_Objects_MethodsForGL MethodsForGL => MyContainer?.FileCAM?.CAM_Camera_Objects?.MethodsForGL;
    }

    public class My_CAM_Sub_Objects_NodeGroup(My_CAM_Container MyContainer) : My_CAM_NodeIndexGroup(MyContainer, GroupType.CAM_SUB_OBJECT)
    {
        public override void DefineNodeTextInFrame(Utf8ToWrite TextUtf8)
        {
            TextUtf8.WriteText(LangText.Node_CAM_Sub_Objects);
        }

        public override SysVector4 ForeColor()
        {
            return Globals.NodeColorCAM_Table3;
        }

        public override NodeChangeAmountMethods ChangeAmountMethods()
        {
            return MyContainer?.FileCAM?.CAM_Camera_SubParts?.ChangeAmountMethods;
        }

        public override NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods()
        {
            return MyContainer?.FileCAM?.CAM_Camera_SubParts?.ChangeAmountCallbackMethods;
        }

        public override NodeDisplayMethods DisplayMethods()
        {
            return MyContainer?.FileCAM?.CAM_Camera_SubParts?.DisplayMethods;
        }

        public override IsDataContent GetPropDataSource(ushort nodeObjLineRef)
        {
            return MyContainer?.FileCAM?.CAM_Camera_SubParts?.GetPropDataSource(nodeObjLineRef);
        }

        public override NodeMoveMethods MoveMethods()
        {
            return MyContainer?.FileCAM?.CAM_Camera_SubParts?.MoveMethods;
        }

        public My_CAM_Sub_Parts_MethodsForGL MethodsForGL => MyContainer?.FileCAM?.CAM_Camera_SubParts?.MethodsForGL;
    }
}
