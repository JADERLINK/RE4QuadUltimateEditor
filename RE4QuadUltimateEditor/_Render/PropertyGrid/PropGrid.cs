using AProperty.ZDatasets;
using AProperty.ZDatasets.EFF_Dataset;
using AProperty.ZDatasets.CAM_Dataset;
using AProperty.ZDatasets.BLK_Dataset;
using Archives.AProject;
using Archives.Interfaces;
using Archives.ZNodes;
using Archives.ZNodes.TreeNode;
using GuiControl.Controls.PopupPanel;
using GuiControl.Utility;
using ImGuiNET;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using Re4QuadLangSRC;
using Re4QuadSRC.Enums;
using System;
using System.Collections.Generic;

namespace PropertyGrid
{
    public static class PropGrid
    {
        public static Dictionary<GroupType, PropertiesSet> PropertiesSets { get; private set; }

        public static Action ClearAllPropertiesSets { get; private set; }

        public static void SetPropertyGridData(ItemNode node) 
        {
            ObjectNode ObjectNode = node as ObjectNode;
            if (node.Parent is IGetPropDataSource parent && ObjectNode != null && PropertiesSets.TryGetValue(parent.Group, out PropertiesSet value))
            {
                value.Data.DefineData(parent.GetPropDataSource(ObjectNode.ObjLineRef));
            }
        }

        public static void InitPropGrid()
        {
            PropertiesSets = new Dictionary<GroupType, PropertiesSet>();

            var specialAEV = My_Special_Dataset.GetPropertiesSet();
            var specialITA = My_Special_Dataset.GetPropertiesSet();
            var specialEXTRAS = My_Special_Dataset.GetPropertiesSet();
            var ESE = My_ESE_Dataset.GetPropertiesSet();
            var ESL = My_ESL_Dataset.GetPropertiesSet();
            var ETS = My_ETS_Dataset.GetPropertiesSet();
            var EMI = My_EMI_Dataset.GetPropertiesSet();
            var LIT_GROUPS = My_LIT_Group_Dataset.GetPropertiesSet();
            var LIT_ENTRYS = My_LIT_Entry_Dataset.GetPropertiesSet();
            var DSE = My_DSE_Dataset.GetPropertiesSet();
            var FSE = My_FSE_Dataset.GetPropertiesSet();
            var SAR = My_SAR_Dataset.GetPropertiesSet();
            var EAR = My_EAR_Dataset.GetPropertiesSet();
            var CAM_Table1 = My_CAM_Table1_Dataset.GetPropertiesSet();
            var CAM_Table2 = My_CAM_Table2_Dataset.GetPropertiesSet();
            var CAM_Table3 = My_CAM_Table3_Dataset.GetPropertiesSet();
            var CAM_Table4 = My_CAM_Table4_Dataset.GetPropertiesSet();
            var CAM_CAMERA_OBJECT = My_CAM_CAMERA_OBJECT_Dataset.GetPropertiesSet();
            var CAM_SUB_OBJECT = My_CAM_SUB_OBJECT_Dataset.GetPropertiesSet();
            var CAM_TRIGGERZONE_POINT = My_CAM_TRIGGERZONE_POINT_Dataset.GetPropertiesSet();
            var BLK_Table1 = My_BLK_Table1_Dataset.GetPropertiesSet();
            var BLK_Table2 = My_BLK_Table2_Dataset.GetPropertiesSet();
            var BLK_Table3 = My_BLK_Table3_Dataset.GetPropertiesSet();
            var QUAD_CUSTOM = QuadCustom_Dataset.GetPropertiesSet();
            var EFF_Table0 = EFF_Table0_Dataset.GetPropertiesSet();
            var EFF_Table1 = EFF_Table1_Dataset.GetPropertiesSet();
            var EFF_Table2 = EFF_Table2_Dataset.GetPropertiesSet();
            var EFF_Table3 = EFF_Table3_Dataset.GetPropertiesSet();
            var EFF_Table4 = EFF_Table4_Dataset.GetPropertiesSet();
            var EFF_Table6 = EFF_Table6_Dataset.GetPropertiesSet();
            var EFF_Table9 = EFF_Table9_Dataset.GetPropertiesSet();
            var EFF_EffectEntry = EFF_TableEffectEntry_Dataset.GetPropertiesSet();
            var EFF_TableEffectGroup = EFF_TableEffectGroup_Dataset.GetPropertiesSet();

            ClearAllPropertiesSets = () => {
                specialAEV.Data.ClearData();
                specialITA.Data.ClearData();
                specialEXTRAS.Data.ClearData();
                ESE.Data.ClearData();
                ESL.Data.ClearData();
                ETS.Data.ClearData();
                EMI.Data.ClearData();
                LIT_GROUPS.Data.ClearData();
                LIT_ENTRYS.Data.ClearData();
                DSE.Data.ClearData();
                FSE.Data.ClearData();
                SAR.Data.ClearData();
                EAR.Data.ClearData();
                CAM_Table1.Data.ClearData();
                CAM_Table2.Data.ClearData();
                CAM_Table3.Data.ClearData();
                CAM_Table4.Data.ClearData();
                CAM_CAMERA_OBJECT.Data.ClearData();
                CAM_SUB_OBJECT.Data.ClearData();
                CAM_TRIGGERZONE_POINT.Data.ClearData();
                BLK_Table1.Data.ClearData();
                BLK_Table2.Data.ClearData();
                BLK_Table3.Data.ClearData();
                QUAD_CUSTOM.Data.ClearData();
                EFF_Table0.Data.ClearData();
                EFF_Table1.Data.ClearData();
                EFF_Table2.Data.ClearData();
                EFF_Table3.Data.ClearData();
                EFF_Table4.Data.ClearData();
                EFF_Table6.Data.ClearData();
                EFF_Table9.Data.ClearData();
                EFF_EffectEntry.Data.ClearData();
                EFF_TableEffectGroup.Data.ClearData();
            };

            PropertiesSets.Add(GroupType.AEV, specialAEV);
            PropertiesSets.Add(GroupType.ITA, specialITA);
            PropertiesSets.Add(GroupType.EXTRAS, specialEXTRAS);
            PropertiesSets.Add(GroupType.ESE, ESE);
            PropertiesSets.Add(GroupType.ESL, ESL);
            PropertiesSets.Add(GroupType.ETS, ETS);
            PropertiesSets.Add(GroupType.EMI, EMI);
            PropertiesSets.Add(GroupType.LIT_GROUPS, LIT_GROUPS);
            PropertiesSets.Add(GroupType.LIT_ENTRYS, LIT_ENTRYS);
            PropertiesSets.Add(GroupType.DSE, DSE);
            PropertiesSets.Add(GroupType.FSE, FSE);
            PropertiesSets.Add(GroupType.SAR, SAR);
            PropertiesSets.Add(GroupType.EAR, EAR);
            PropertiesSets.Add(GroupType.CAM_Table1, CAM_Table1);
            PropertiesSets.Add(GroupType.CAM_Table2, CAM_Table2);
            PropertiesSets.Add(GroupType.CAM_Table3, CAM_Table3);
            PropertiesSets.Add(GroupType.CAM_Table4, CAM_Table4);
            PropertiesSets.Add(GroupType.CAM_CAMERA_OBJECT, CAM_CAMERA_OBJECT);
            PropertiesSets.Add(GroupType.CAM_SUB_OBJECT, CAM_SUB_OBJECT);
            PropertiesSets.Add(GroupType.CAM_TRIGGERZONE_POINT, CAM_TRIGGERZONE_POINT);
            PropertiesSets.Add(GroupType.CAM_TRIGGERZONE_WALL, CAM_TRIGGERZONE_POINT);
            PropertiesSets.Add(GroupType.BLK_Table1, BLK_Table1);
            PropertiesSets.Add(GroupType.BLK_Table2, BLK_Table2);
            PropertiesSets.Add(GroupType.BLK_Table3, BLK_Table3);
            PropertiesSets.Add(GroupType.QUAD_CUSTOM, QUAD_CUSTOM);
            PropertiesSets.Add(GroupType.EFF_Table0, EFF_Table0);
            PropertiesSets.Add(GroupType.EFF_Table1, EFF_Table1);
            PropertiesSets.Add(GroupType.EFF_Table2, EFF_Table2);
            PropertiesSets.Add(GroupType.EFF_Table3, EFF_Table3);
            PropertiesSets.Add(GroupType.EFF_Table4, EFF_Table4);
            PropertiesSets.Add(GroupType.EFF_Table6, EFF_Table6);
            PropertiesSets.Add(GroupType.EFF_Table9, EFF_Table9);
            PropertiesSets.Add(GroupType.EFF_EffectEntry, EFF_EffectEntry);
            PropertiesSets.Add(GroupType.EFF_Table7_Effect_0, EFF_TableEffectGroup);
            PropertiesSets.Add(GroupType.EFF_Table8_Effect_1, EFF_TableEffectGroup);
        }


        public static bool PropGridDrawer() 
        {
            int nodeCount = SceneManager.SelectedTreeView.SelectedNodes.Count;

            if (nodeCount == 1 && SceneManager.SelectedTreeView.LastSelectedNode is ObjectNode selectedNode 
                && PropertiesSets.TryGetValue(selectedNode.Group, out var propertiesSet) && propertiesSet != null) //somente um selecionado
            {
                ExplicitDrawer.Draw(propertiesSet.Component());
                return true;
            }
            else if (nodeCount > 1) // mais de um selecionado
            {
                var width = ImGui.GetContentRegionAvail().X;

                ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, new SysVector2(6, 6));

                ImGui.SetCursorPosY(ImGui.GetCursorPosY() + 8);
                ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 6);

                ImGui.PushFont(UtilityFont.mainFontBold);
                ImGui.Text(LangText.Prop_AdvancedOptionsToMultiSelectedNodes);

                ImGui.SetCursorPosY(ImGui.GetCursorPosY() + 6);
                ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 6);

                if (ImGui.Button(LangText.Prop_Button_Text_OpenMultiSelectEditor, new SysVector2(width -12, 0)))
                {
                    MultiSelectEditorPopup.ShowMultiSelectEditorPopup = true;
                }

                ImGui.SetCursorPosY(ImGui.GetCursorPosY() + 6);
                ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 6);

                if (ImGui.Button(LangText.Prop_Button_Text_OpenSetInAnyOffsetEditor, new SysVector2(width - 12, 0)))
                {
                    SetInAnyOffsetEditorPopup.ShowSetInAnyOffsetEditorPopup = true;
                }

                ImGui.PopStyleVar();
                ImGui.PopFont();

                return true;
            }


            return false;
        }


    }
}
