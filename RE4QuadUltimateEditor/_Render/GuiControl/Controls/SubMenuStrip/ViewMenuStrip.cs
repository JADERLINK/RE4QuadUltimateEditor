using Archives.AProject;
using GuiControl.Utility;
using ImGuiNET;
using ImGuizmoNET;
using NsTheRender;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using RE4QuadUltimateEditor;
using System;
using System.Linq;

namespace GuiControl.Controls.SubMenuStrip
{
    public static class ViewMenuStrip
    {
        public static bool Hotkey() 
        {
            if (Program.DEV_MODE)
            {
#pragma warning disable CS0162
                if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.F))
                {
                    Globals.RenderSelectViewer = !Globals.RenderSelectViewer;
                    Viewport3D.UpdateSceneGL();
                }
#pragma warning restore CS0162
            }

            //------------
            #region //F5RefreshDisplay
            //------------
            if (HotkeyHelper.IsKey(ImGuiKey.F5) && HotkeyHelper.NoSpecialKeyPressed())
            {
                F5RefreshDisplay();
            }
            #endregion

            //------------
            #region //HIDE OPTION
            //------------

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey._1))
            {
                Globals.RenderRoom = !Globals.RenderRoom;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey._2))
            {
                Globals.RenderEnemyESL = !Globals.RenderEnemyESL;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey._3))
            {
                Globals.RenderEtcmodelETS = !Globals.RenderEtcmodelETS;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey._4))
            {
                Globals.RenderItemsITA = !Globals.RenderItemsITA;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey._5))
            {
                Globals.RenderEventsAEV = !Globals.RenderEventsAEV;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlShiftPressed() && HotkeyHelper.IsKey(ImGuiKey._1))
            {
                Globals.RenderFileFSE = !Globals.RenderFileFSE;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlShiftPressed() && HotkeyHelper.IsKey(ImGuiKey._2))
            {
                Globals.RenderFileSAR = !Globals.RenderFileSAR;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlShiftPressed() && HotkeyHelper.IsKey(ImGuiKey._3))
            {
                Globals.RenderFileEAR = !Globals.RenderFileEAR;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlShiftPressed() && HotkeyHelper.IsKey(ImGuiKey._4))
            {
                Globals.RenderFileESE = !Globals.RenderFileESE;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlShiftPressed() && HotkeyHelper.IsKey(ImGuiKey._5))
            {
                Globals.RenderFileEMI = !Globals.RenderFileEMI;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey._1))
            {
                Globals.RenderFileQuadCustom = !Globals.RenderFileQuadCustom;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey._2))
            {
                Globals.RenderFileLIT = !Globals.RenderFileLIT;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey._3))
            {
                Globals.RenderFileEFFBLOB = !Globals.RenderFileEFFBLOB;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey._4))
            {
                Globals.RenderFileCAM = !Globals.RenderFileCAM;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey._5))
            {
                Globals.RenderFileBLK = !Globals.RenderFileBLK;
                Viewport3D.UpdateSceneGL();
            }
            #endregion

            //------------
            #region //ROOM OPTION
            //------------

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad1))
            {
                RoomSelectedObj.RenderTextures = !RoomSelectedObj.RenderTextures;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad2))
            {
                RoomSelectedObj.RenderWireframe = !RoomSelectedObj.RenderWireframe;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad3))
            {
                RoomSelectedObj.RenderNormals = !RoomSelectedObj.RenderNormals;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad4))
            {
                RoomSelectedObj.RenderOnlyFrontFace = !RoomSelectedObj.RenderOnlyFrontFace;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad5))
            {
                RoomSelectedObj.RenderVertexColor = !RoomSelectedObj.RenderVertexColor;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad6))
            {
                RoomSelectedObj.RenderAlphaChannel = !RoomSelectedObj.RenderAlphaChannel;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad7))
            {
                RoomSelectedObj.LoadTextureLinear = !RoomSelectedObj.LoadTextureLinear;
                Utils.ChangeTextureTypeFromRooms();
                Viewport3D.UpdateSceneGL();
            }
            #endregion

            //------------
            #region //MODEL OPTION
            //------------

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad1))
            {
                ObjModel3D.RenderTextures = !ObjModel3D.RenderTextures;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad2))
            {
                ObjModel3D.RenderWireframe = !ObjModel3D.RenderWireframe;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad3))
            {
                ObjModel3D.RenderNormals = !ObjModel3D.RenderNormals;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad4))
            {
                ObjModel3D.RenderOnlyFrontFace = !ObjModel3D.RenderOnlyFrontFace;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad5))
            {
                ObjModel3D.RenderVertexColor = !ObjModel3D.RenderVertexColor;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad6))
            {
                ObjModel3D.RenderAlphaChannel = !ObjModel3D.RenderAlphaChannel;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Keypad7))
            {
                ObjModel3D.LoadTextureLinear = !ObjModel3D.LoadTextureLinear;
                Utils.ChangeTextureTypeFromModels();
                Viewport3D.UpdateSceneGL();
            }
            #endregion

            //------------
            #region //SCENE OPTION
            //------------

            else if(HotkeyHelper.NoSpecialKeyPressed() && HotkeyHelper.IsKey(ImGuiKey.F1))
            {
                SCENE_Previous_Project();
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.NoSpecialKeyPressed() && HotkeyHelper.IsKey(ImGuiKey.F2))
            {
                SCENE_Next_Project();
                Viewport3D.UpdateSceneGL();
            }

            else if(HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.F1))
            {
                SCENE_Previous_Loaded_Room();
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.F2))
            {
                SCENE_Next_Loaded_Room();
                Viewport3D.UpdateSceneGL();
            }

            #endregion

            //------------
            #region //ENEMY OPTION
            //------------

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey._6))
            {
                Globals.RenderDisabledEnemy = !Globals.RenderDisabledEnemy;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlShiftPressed() && HotkeyHelper.IsKey(ImGuiKey._6))
            {
                Globals.RenderDontShowOnlyDefinedRoom = !Globals.RenderDontShowOnlyDefinedRoom;
                Viewport3D.UpdateSceneGL();
            }
            #endregion

            //------------
            #region //ITEM OPTION
            //------------

            else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey._6))
            {
                Globals.RenderItemPositionAtAssociatedObjectLocation = !Globals.RenderItemPositionAtAssociatedObjectLocation;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey._6))
            {
                Globals.RenderItemAura = !Globals.RenderItemAura;
                Viewport3D.UpdateSceneGL();
            }

            #endregion

            //------------
            #region //SPECIAL OPTION
            //------------

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.GraveAccent))
            {
                Globals.UseMoreSpecialColors = !Globals.UseMoreSpecialColors;
                Viewport3D.UpdateSceneGL();
            }
            #endregion

            //------------
            #region //LIGHT OPTION
            //------------

            else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey._0))
            {
                Globals.LIT_ShowOnlySelectedGroup = !Globals.LIT_ShowOnlySelectedGroup;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Equal))
            {
                LIT_SelectedGroupPlus();
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Minus))
            {
                LIT_SelectedGroupMinus();
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey._9))
            {
                Globals.LIT_EnableLightColor = !Globals.LIT_EnableLightColor;
                Viewport3D.UpdateSceneGL();
            }
            #endregion

            //------------
            #region //EFFECT OPTION
            //------------

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey._0))
            {
                Globals.EFF_ShowOnlySelectedGroup = !Globals.EFF_ShowOnlySelectedGroup;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Equal))
            {
                EFF_SelectedGroupPlus();
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Minus))
            {
                EFF_SelectedGroupMinus();
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey._7))
            {
                Globals.EFF_RenderTable7 = !Globals.EFF_RenderTable7;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey._8))
            {
                Globals.EFF_RenderTable8 = !Globals.EFF_RenderTable8;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey._9))
            {
                Globals.EFF_RenderTable9 = !Globals.EFF_RenderTable9;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlAltPressed() && HotkeyHelper.IsKey(ImGuiKey._6))
            {
                Globals.EFF_Use_Group_Position = !Globals.EFF_Use_Group_Position;
                Viewport3D.UpdateSceneGL();
            }
            #endregion

            //------------
            #region //VIEWPORT OPTION
            //------------

            else if (HotkeyHelper.IsKey(ImGuiKey.F4) && HotkeyHelper.NoSpecialKeyPressed())
            {
                Globals.HideImGuizmo = !Globals.HideImGuizmo;
                ImGuizmo.Enable(!Globals.HideImGuizmo);
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.F6))
            {
                Globals.RenderTriggerZonePoints = !Globals.RenderTriggerZonePoints;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.F7))
            {
                Globals.EnableTriggerZoneWallSelection = !Globals.EnableTriggerZoneWallSelection;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.F8))
            {
                Globals.RenderTriggerZoneBases = !Globals.RenderTriggerZoneBases;
                Viewport3D.UpdateSceneGL();
            }

            #endregion


            //------------
            #region  //CAMFILE OPTION
            //------------

            else if (HotkeyHelper.OnlyIsCtrlShiftPressed() && HotkeyHelper.IsKey(ImGuiKey._7))
            {
                Globals.RenderCamTriggerZone = !Globals.RenderCamTriggerZone;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlShiftPressed() && HotkeyHelper.IsKey(ImGuiKey._0))
            {
                Globals.RenderCamCameraObj = !Globals.RenderCamCameraObj;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlShiftPressed() && HotkeyHelper.IsKey(ImGuiKey.Minus))
            {
                Globals.RenderCamPosToTargetRep = !Globals.RenderCamPosToTargetRep;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlShiftPressed() && HotkeyHelper.IsKey(ImGuiKey.Equal))
            {
                Globals.RenderCamZonePoints = !Globals.RenderCamZonePoints;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey._7))
            {
                Globals.CAM_TABLE3_ShowOnlySelectedGroup = !Globals.CAM_TABLE3_ShowOnlySelectedGroup;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey._0))
            {
                Globals.CAM_TABLE3_ShowOnlySelectedOrderID = !Globals.CAM_TABLE3_ShowOnlySelectedOrderID;
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey._9))
            {
                CAM_TABLE3_SelectedGroupPlus();
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey._8))
            {
                CAM_TABLE3_SelectedGroupMinus();
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.Equal))
            {
                CAM_TABLE3_SelectedOrderIdPlus();
                Viewport3D.UpdateSceneGL();
            }

            else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.Minus))
            {
                CAM_TABLE3_SelectedOrderIdMinus();
                Viewport3D.UpdateSceneGL();
            }

            #endregion

            return false;
        }

        public static void Draw() 
        {
            if (ImGui.BeginMenu(LangText.Menu_View))
            {
                //------------
                //HIDE OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_Hide_Options))
                {
                    bool hideRoom = !Globals.RenderRoom;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_RoomModel, "Ctrl+1", ref hideRoom))
                    {
                        Globals.RenderRoom = !hideRoom;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideEnemy = !Globals.RenderEnemyESL;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_EnemyESL, "Ctrl+2", ref hideEnemy))
                    {
                        Globals.RenderEnemyESL = !hideEnemy;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideEtc = !Globals.RenderEtcmodelETS;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_EtcModelETS, "Ctrl+3", ref hideEtc))
                    {
                        Globals.RenderEtcmodelETS = !hideEtc;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideItem = !Globals.RenderItemsITA;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_ItemsITA, "Ctrl+4", ref hideItem))
                    {
                        Globals.RenderItemsITA = !hideItem;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideEvent = !Globals.RenderEventsAEV;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_EventsAEV, "Ctrl+5", ref hideEvent))
                    {
                        Globals.RenderEventsAEV = !hideEvent;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideFSE = !Globals.RenderFileFSE;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_FloorSoundFSE, "Ctrl+Shift+1", ref hideFSE))
                    {
                        Globals.RenderFileFSE = !hideFSE;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideSAR = !Globals.RenderFileSAR;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_CtrlLightGroupSAR, "Ctrl+Shift+2", ref hideSAR))
                    {
                        Globals.RenderFileSAR = !hideSAR;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideEAR = !Globals.RenderFileEAR;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_CtrlEffectGroupEAR, "Ctrl+Shift+3", ref hideEAR))
                    {
                        Globals.RenderFileEAR = !hideEAR;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideESE = !Globals.RenderFileESE;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_EnvironmentSoundESE, "Ctrl+Shift+4", ref hideESE))
                    {
                        Globals.RenderFileESE = !hideESE;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideEMI = !Globals.RenderFileEMI;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_InteractionPointEMI, "Ctrl+Shift+5", ref hideEMI))
                    {
                        Globals.RenderFileEMI = !hideEMI;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideQuad = !Globals.RenderFileQuadCustom;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_QuadCustom, "Alt+1", ref hideQuad))
                    {
                        Globals.RenderFileQuadCustom = !hideQuad;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideLIT = !Globals.RenderFileLIT;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_LightLIT, "Alt+2", ref hideLIT))
                    {
                        Globals.RenderFileLIT = !hideLIT;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideEFF = !Globals.RenderFileEFFBLOB;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_EffectEFF, "Alt+3", ref hideEFF))
                    {
                        Globals.RenderFileEFFBLOB = !hideEFF;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideCAM = !Globals.RenderFileCAM;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_CameraCAM, "Alt+4", ref hideCAM))
                    {
                        Globals.RenderFileCAM = !hideCAM;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideBLK = !Globals.RenderFileBLK;
                    if (ImGui.MenuItem(LangText.Menu_View_Hide_BlockAreaBLK, "Alt+5", ref hideBLK))
                    {
                        Globals.RenderFileBLK = !hideBLK;
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.EndMenu();
                }

                //------------
                //ROOM OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_Room_Options))
                {
                    bool hideTex = !RoomSelectedObj.RenderTextures;
                    if (ImGui.MenuItem(LangText.Menu_View_Room_HideTextures, "Ctrl+Num1", ref hideTex))
                    {
                        RoomSelectedObj.RenderTextures = !hideTex;
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Room_EnableWireframe, "Ctrl+Num2", ref RoomSelectedObj.RenderWireframe))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Room_EnableNormals, "Ctrl+Num3", ref RoomSelectedObj.RenderNormals))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Room_EnableOnlyFrontFace, "Ctrl+Num4", ref RoomSelectedObj.RenderOnlyFrontFace))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    bool disableVertCol = !RoomSelectedObj.RenderVertexColor;
                    if (ImGui.MenuItem(LangText.Menu_View_Room_DisableVertexColor, "Ctrl+Num5", ref disableVertCol))
                    {
                        RoomSelectedObj.RenderVertexColor = !disableVertCol;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool disableAlpha = !RoomSelectedObj.RenderAlphaChannel;
                    if (ImGui.MenuItem(LangText.Menu_View_Room_DisableAlphaChannel, "Ctrl+Num6", ref disableAlpha))
                    {
                        RoomSelectedObj.RenderAlphaChannel = !disableAlpha;
                        Viewport3D.UpdateSceneGL();
                    }

                    string LangText_Room_TextureIs;
                    if (RoomSelectedObj.LoadTextureLinear)
                    {
                        LangText_Room_TextureIs = LangText.Menu_View_Room_TextureIsLinear;
                    }
                    else
                    {
                        LangText_Room_TextureIs = LangText.Menu_View_Room_TextureIsNearest;
                    }
                    if (ImGui.MenuItem(LangText_Room_TextureIs, "Ctrl+Num7"))
                    {
                        RoomSelectedObj.LoadTextureLinear = !RoomSelectedObj.LoadTextureLinear;
                        Utils.ChangeTextureTypeFromRooms();
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.EndMenu();
                }

                //------------
                //MODEL OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_Model_Options))
                {
                    bool hideTex = !ObjModel3D.RenderTextures;
                    if (ImGui.MenuItem(LangText.Menu_View_Model_HideTextures, "Ctrl+Alt+Num1", ref hideTex))
                    {
                        ObjModel3D.RenderTextures = !hideTex;
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Model_EnableWireframe, "Ctrl+Alt+Num2", ref ObjModel3D.RenderWireframe))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Model_EnableNormals, "Ctrl+Alt+Num3", ref ObjModel3D.RenderNormals))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Model_EnableOnlyFrontFace, "Ctrl+Alt+Num4", ref ObjModel3D.RenderOnlyFrontFace))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    bool disableVertCol = !ObjModel3D.RenderVertexColor;
                    if (ImGui.MenuItem(LangText.Menu_View_Model_DisableVertexColor, "Ctrl+Alt+Num5", ref disableVertCol))
                    {
                        ObjModel3D.RenderVertexColor = !disableVertCol;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool disableAlpha = !ObjModel3D.RenderAlphaChannel;
                    if (ImGui.MenuItem(LangText.Menu_View_Model_DisableAlphaChannel, "Ctrl+Alt+Num6", ref disableAlpha))
                    {
                        ObjModel3D.RenderAlphaChannel = !disableAlpha;
                        Viewport3D.UpdateSceneGL();
                    }

                    string LangText_Model_TextureIs;
                    if (ObjModel3D.LoadTextureLinear)
                    {
                        LangText_Model_TextureIs = LangText.Menu_View_Model_TextureIsLinear;
                    }
                    else
                    {
                        LangText_Model_TextureIs = LangText.Menu_View_Model_TextureIsNearest;
                    }
                    if (ImGui.MenuItem(LangText_Model_TextureIs, "Ctrl+Alt+Num7"))
                    {
                        ObjModel3D.LoadTextureLinear = !ObjModel3D.LoadTextureLinear;
                        Utils.ChangeTextureTypeFromModels();
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.EndMenu();
                }

                //------------
                //SCENE OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_Scene_Options))
                {
                    if (ImGui.MenuItem(LangText.Menu_View_Scene_PreviousProject, "F1"))
                    {
                        SCENE_Previous_Project();
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Scene_NextProject, "F2"))
                    {
                        SCENE_Next_Project();
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Scene_PreviousLoadedRoom, "Ctrl+F1"))
                    {
                        SCENE_Previous_Loaded_Room();
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Scene_NextLoadedRoom, "Ctrl+F2"))
                    {
                        SCENE_Next_Loaded_Room();
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.EndMenu();
                }

                //------------
                //ENEMY OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_Enemy_Options))
                {
                    bool Enemy_HideDisabledEnemies = !Globals.RenderDisabledEnemy;
                    if (ImGui.MenuItem(LangText.Menu_View_Enemy_HideDisabledEnemies, "Ctrl+6", ref Enemy_HideDisabledEnemies))
                    {
                        Globals.RenderDisabledEnemy = !Enemy_HideDisabledEnemies;
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.Separator();

                    bool Enemy_ShowOnlyDefinedRoom = !Globals.RenderDontShowOnlyDefinedRoom;
                    if (ImGui.MenuItem(LangText.Menu_View_Enemy_ShowOnlyDefinedRoom, "Ctrl+Shift+6", ref Enemy_ShowOnlyDefinedRoom))
                    {
                        Globals.RenderDontShowOnlyDefinedRoom = !Enemy_ShowOnlyDefinedRoom;
                        Viewport3D.UpdateSceneGL();
                    }

                    if (__RoomID.DrawU16Hex(ref Globals.RenderEnemyFromDefinedRoom))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.Separator();

                    if (ImGui.MenuItem(LangText.Menu_View_Enemy_AutoDefineRoom, "", ref Globals.AutoDefinedRoom)) { }

                    ImGui.EndMenu();
                }

                //------------
                //ITEM OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_Item_Options))
                {
                    if (ImGui.MenuItem(LangText.Menu_View_Item_PositionAtAssociatedObjectLocation, "Alt+6", ref Globals.RenderItemPositionAtAssociatedObjectLocation))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideItemZone = !Globals.RenderItemTriggerZone;
                    if (ImGui.MenuItem(LangText.Menu_View_Item_HideItemTriggerZone, "", ref hideItemZone))
                    {
                        Globals.RenderItemTriggerZone = !hideItemZone;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideItemRad = !Globals.RenderItemTriggerRadius;
                    if (ImGui.MenuItem(LangText.Menu_View_Item_HideItemTriggerRadius, "", ref hideItemRad))
                    {
                        Globals.RenderItemTriggerRadius = !hideItemRad;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideItemAura = !Globals.RenderItemAura;
                    if (ImGui.MenuItem(LangText.Menu_View_Item_HideItemAura, "Ctrl+Alt+6", ref hideItemAura))
                    {
                        Globals.RenderItemAura = !hideItemAura;
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.EndMenu();
                }

                //------------
                //SPECIAL OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_Special_Options))
                {
                    bool hideSpecialZone = !Globals.RenderSpecialTriggerZone;
                    if (ImGui.MenuItem(LangText.Menu_View_Special_HideSpecialTriggerZone, "", ref hideSpecialZone))
                    {
                        Globals.RenderSpecialTriggerZone = !hideSpecialZone;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideExtra = !Globals.RenderExtraObjs;
                    if (ImGui.MenuItem(LangText.Menu_View_Special_HideExtraObjects, "", ref hideExtra))
                    {
                        Globals.RenderExtraObjs = !hideExtra;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideOnlyWarp = !Globals.RenderExtraWarpDoor;
                    if (ImGui.MenuItem(LangText.Menu_View_Special_HideOnlyWarpDoor, "", ref hideOnlyWarp))
                    {
                        Globals.RenderExtraWarpDoor = !hideOnlyWarp;
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Special_HideExtraExceptWarpDoor, "", ref Globals.HideExtraExceptWarpDoor))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.Separator();

                    if (ImGui.MenuItem(LangText.Menu_View_Special_UseMoreSpecialColors, "Ctrl+GraveAccent", ref Globals.UseMoreSpecialColors))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.EndMenu();
                }

                //------------
                //QUADCUSTOM OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_QuadCustom_Options))
                {
                    if (ImGui.MenuItem(LangText.Menu_View_QuadCustom_UseCustomColors, "", ref Globals.UseMoreQuadCustomColors))
                    {
                        Viewport3D.UpdateSceneGL();
                    }
                    ImGui.EndMenu();
                }

                //------------
                //ADDONS OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_Addons_Options))
                {

                    if (ImGui.BeginMenu(LangText.Menu_View_Addons_CustomSnakeInBox))
                    {
                        if (ImGui.MenuItem(LangText.Menu_View_Addons_Bin32Game, "", Globals.EnableCustomSnakeInBoxAddon == Re4QuadSRC.Enums.CustomSnakeInBoxAddon.Bin32Game))
                        {
                            Globals.EnableCustomSnakeInBoxAddon = Globals.EnableCustomSnakeInBoxAddon == Re4QuadSRC.Enums.CustomSnakeInBoxAddon.Bin32Game ? Re4QuadSRC.Enums.CustomSnakeInBoxAddon.OFF : Re4QuadSRC.Enums.CustomSnakeInBoxAddon.Bin32Game;
                            Viewport3D.UpdateSceneGL();
                        }

                        if (ImGui.MenuItem(LangText.Menu_View_Addons_LeoLimaEditor, "", Globals.EnableCustomSnakeInBoxAddon == Re4QuadSRC.Enums.CustomSnakeInBoxAddon.LeoLimaEditor))
                        {
                            Globals.EnableCustomSnakeInBoxAddon = Globals.EnableCustomSnakeInBoxAddon == Re4QuadSRC.Enums.CustomSnakeInBoxAddon.LeoLimaEditor ? Re4QuadSRC.Enums.CustomSnakeInBoxAddon.OFF : Re4QuadSRC.Enums.CustomSnakeInBoxAddon.LeoLimaEditor;
                            Viewport3D.UpdateSceneGL();
                        }

                        if (ImGui.MenuItem(LangText.Menu_View_Addons_AnonymousUser, "", Globals.EnableCustomSnakeInBoxAddon == Re4QuadSRC.Enums.CustomSnakeInBoxAddon.AnonymousUser))
                        {
                            Globals.EnableCustomSnakeInBoxAddon = Globals.EnableCustomSnakeInBoxAddon == Re4QuadSRC.Enums.CustomSnakeInBoxAddon.AnonymousUser ? Re4QuadSRC.Enums.CustomSnakeInBoxAddon.OFF : Re4QuadSRC.Enums.CustomSnakeInBoxAddon.AnonymousUser;
                            Viewport3D.UpdateSceneGL();
                        }

                        ImGui.EndMenu();
                    }


                    if (ImGui.MenuItem(LangText.Menu_View_EtcModel_UseScale, "", ref Globals.RenderEtcmodelUsingScale))
                    {
                        Viewport3D.UpdateSceneGL();
                    }
                    ImGui.EndMenu();
                }

                //------------
                //LIGHT OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_Light_Options))
                {
                    if (ImGui.MenuItem(LangText.Menu_View_Light_ShowOnlySelectedGroup, "Alt+0", ref Globals.LIT_ShowOnlySelectedGroup))
                    {
                        Viewport3D.UpdateSceneGL();
                    }
                    if (__LightGroupID.DrawU16Dec(ref Globals.LIT_SelectedGroup))
                    {
                        if (Globals.LIT_SelectedGroup > 999)
                        {
                            Globals.LIT_SelectedGroup = 999;
                        }
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Light_SelectedGroupUp, "Alt+Plus"))
                    {
                        LIT_SelectedGroupPlus();
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Light_SelectedGroupDown, "Alt+Minus"))
                    {
                        LIT_SelectedGroupMinus();
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.Separator();

                    if (ImGui.MenuItem(LangText.Menu_View_Light_EnableLightDisplayColor, "Alt+9", ref Globals.LIT_EnableLightColor))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.EndMenu();
                }

                //------------
                //EFFECT OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_EffectOptions))
                {
                    if (ImGui.MenuItem(LangText.Menu_View_Effect_ShowOnlySelectedGroup, "Ctrl+Alt+0", ref Globals.EFF_ShowOnlySelectedGroup))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    if (__EffectGroupID.DrawU16Dec(ref Globals.EFF_SelectedGroup))
                    {
                        if (Globals.EFF_SelectedGroup > 999)
                        {
                            Globals.EFF_SelectedGroup = 999;
                        }
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Effect_SelectedGroupUp, "Ctrl+Alt+Plus"))
                    {
                        EFF_SelectedGroupPlus();
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Effect_SelectedGroupDown, "Ctrl+Alt+Minus"))
                    {
                        EFF_SelectedGroupMinus();
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.Separator();

                    bool Effect_HideTable7Effect0 = !Globals.EFF_RenderTable7;
                    if (ImGui.MenuItem(LangText.Menu_View_Effect_HideTable7Effect0, "Ctrl+Alt+7", ref Effect_HideTable7Effect0))
                    {
                        Globals.EFF_RenderTable7 = !Effect_HideTable7Effect0;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool Effect_HideTable8Effect1 = !Globals.EFF_RenderTable8;
                    if (ImGui.MenuItem(LangText.Menu_View_Effect_HideTable8Effect1, "Ctrl+Alt+8", ref Effect_HideTable8Effect1))
                    {
                        Globals.EFF_RenderTable8 = !Effect_HideTable8Effect1;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool Effect_HideTable9 = !Globals.EFF_RenderTable9;
                    if (ImGui.MenuItem(LangText.Menu_View_Effect_HideTable9, "Ctrl+Alt+9", ref Effect_HideTable9))
                    {
                        Globals.EFF_RenderTable9 = !Effect_HideTable9;
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.Separator();

                    bool Effect_DisableGroupPosition = !Globals.EFF_Use_Group_Position;
                    if (ImGui.MenuItem(LangText.Menu_View_Effect_DisableGroupPosition, "Ctrl+Alt+6", ref Effect_DisableGroupPosition))
                    {
                        Globals.EFF_Use_Group_Position = !Effect_DisableGroupPosition;
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.EndMenu();
                }

                //------------
                //CAMFILE OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_CamFileOptions))
                {
                    bool hideCamTriggerZone = !Globals.RenderCamTriggerZone;
                    if (ImGui.MenuItem(LangText.Menu_View_CamFile_HideCamTriggerZone, "Ctrl+Shift+7", ref hideCamTriggerZone))
                    {
                        Globals.RenderCamTriggerZone = !hideCamTriggerZone;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool hideCamCameraObj = !Globals.RenderCamCameraObj;
                    if (ImGui.MenuItem(LangText.Menu_View_CamFile_HideCamCameraObj, "Ctrl+Shift+0", ref hideCamCameraObj))
                    {
                        Globals.RenderCamCameraObj = !hideCamCameraObj;
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.Separator();

                    if (ImGui.MenuItem(LangText.Menu_View_CamFile_ShowOnlySelectedGroup, "Ctrl+7", ref Globals.CAM_TABLE3_ShowOnlySelectedGroup))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    if (__CamTable3GroupID.DrawU16Dec(ref Globals.CAM_TABLE3_SelectedGroup_ByIndex))
                    {
                        if (Globals.CAM_TABLE3_SelectedGroup_ByIndex > 999)
                        {
                            Globals.CAM_TABLE3_SelectedGroup_ByIndex = 999;
                        }
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_CamFile_SelectedGroupUp, "Ctrl+9"))
                    {
                        CAM_TABLE3_SelectedGroupPlus();
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_CamFile_SelectedGroupDown, "Ctrl+8"))
                    {
                        CAM_TABLE3_SelectedGroupMinus();
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.Separator();


                    if (ImGui.MenuItem(LangText.Menu_View_CamFile_ShowOnlySelectedOrderID, "Ctrl+0", ref Globals.CAM_TABLE3_ShowOnlySelectedOrderID))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    if (__CamTable3OrderID.DrawU16Dec(ref Globals.CAM_TABLE3_SelectedOrderID))
                    {
                        if (Globals.CAM_TABLE3_SelectedOrderID > 999)
                        {
                            Globals.CAM_TABLE3_SelectedOrderID = 999;
                        }
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_CamFile_SelectedOrderIdUp, "Ctrl+Plus"))
                    {
                        CAM_TABLE3_SelectedOrderIdPlus();
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_CamFile_SelectedOrderIdDown, "Ctrl+Minus"))
                    {
                        CAM_TABLE3_SelectedOrderIdMinus();
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.Separator();

                    bool hideCamPosTargetRep = !Globals.RenderCamPosToTargetRep;
                    if (ImGui.MenuItem(LangText.Menu_View_CamFile_HidePosToTarget, "Ctrl+Shift+Minus", ref hideCamPosTargetRep))
                    {
                        Globals.RenderCamPosToTargetRep = !hideCamPosTargetRep;
                        Viewport3D.UpdateSceneGL();
                    }

                    bool HideCamZonePoints = !Globals.RenderCamZonePoints;
                    if (ImGui.MenuItem(LangText.Menu_View_CamFile_HideCamZonePoints, "Ctrl+Shift+Plus", ref HideCamZonePoints))
                    {
                        Globals.RenderCamZonePoints = !HideCamZonePoints;
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.EndMenu();
                }


                //------------
                //VIEWPORT OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_View_Viewport3d_Options))
                {
                    if (ImGui.MenuItem(LangText.Menu_View_Viewport3d_HideImGuizmo, "F4", ref Globals.HideImGuizmo))
                    {
                        ImGuizmo.Enable(!Globals.HideImGuizmo);
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.Separator();

                    if (ImGui.MenuItem(LangText.Menu_View_Viewport3d_EnableTriggerZonePoints, "Ctrl+F6", ref Globals.RenderTriggerZonePoints))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    if (ImGui.MenuItem(LangText.Menu_View_Viewport3d_EnableTriggerZoneWallSelection, "Ctrl+F7", ref Globals.EnableTriggerZoneWallSelection))
                    {
                        Viewport3D.UpdateSceneGL();
                    }

                    bool HideTriggerZoneBases = !Globals.RenderTriggerZoneBases;
                    if (ImGui.MenuItem(LangText.Menu_View_Viewport3d_HideTriggerZoneBases, "Ctrl+F8", ref HideTriggerZoneBases))
                    {
                        Globals.RenderTriggerZoneBases = !HideTriggerZoneBases;
                        Viewport3D.UpdateSceneGL();
                    }

                    ImGui.EndMenu();
                }
                


                ImGui.Separator();

                if (ImGui.MenuItem(LangText.Menu_View_DisplayObjNameInHex, string.Empty, ref Globals.TreeNodeRenderHexValues)) { }

                ImGui.Separator();

                if (ImGui.MenuItem(LangText.Menu_View_RefreshDisplay, "F5"))
                {
                    F5RefreshDisplay();
                }

                //somente disponivel na versão de desenvolvedor
                if (Program.DEV_MODE)
                {
#pragma warning disable CS0162
                    if (ImGui.MenuItem("Enable Render Select Viewer", "Ctrl+F", ref Globals.RenderSelectViewer))
                    {
                        Viewport3D.UpdateSceneGL();
                    }
#pragma warning restore CS0162
                }

                ImGui.EndMenu();
            }

        }

        private static void F5RefreshDisplay() 
        {
            Viewport3D.UpdateSceneGL();
            HierarchyPanel.WantForcesSelectNodeVisible = true;
            ViewportPanel.To_Want_Update_MoveObjSelection();
            ViewportPanel.To_Want_Update_OrbitCamera();
        }

        private static void SCENE_Previous_Project() 
        {
            if (SceneManager.SelectedProject != null)
            {
                var indexs = SceneManager.ProjectsDic.Keys.ToArray();
                int pos = Array.IndexOf(indexs, SceneManager.SelectedProject.ProjectID);
                pos -= 1;

                if (pos > -1 && SceneManager.ProjectsDic.TryGetValue(indexs[pos], out ProjectContainer value))
                {
                    SceneManager.SelectedProject = value;
                }
                else
                {
                    SceneManager.SelectedProject = SceneManager.ProjectsDic?.Values?.LastOrDefault();
                }
            }
            else
            {
                SceneManager.SelectedProject = SceneManager.ProjectsDic?.Values?.LastOrDefault();
            }
            Utils.SetValueToEnemyFromDefinedRoom();
        } 

        private static void SCENE_Next_Project() 
        {
            if (SceneManager.SelectedProject != null)
            {
                var indexs = SceneManager.ProjectsDic.Keys.ToArray();
                int pos = Array.IndexOf(indexs, SceneManager.SelectedProject.ProjectID);
                pos += 1;

                if (pos < indexs.Length && SceneManager.ProjectsDic.TryGetValue(indexs[pos], out ProjectContainer value))
                {
                    SceneManager.SelectedProject = value;
                }
                else 
                {
                    SceneManager.SelectedProject = SceneManager.ProjectsDic?.Values?.FirstOrDefault();
                }
            }
            else 
            {
                SceneManager.SelectedProject = SceneManager.ProjectsDic?.Values?.FirstOrDefault();
            }
            Utils.SetValueToEnemyFromDefinedRoom();
        }

        private static void SCENE_Previous_Loaded_Room()
        {
            if (SceneManager.GetSelectedRoomINDEX > 0)
            {
                SceneManager.GetSelectedRoomINDEX -= 1;
            }
            else 
            {
                SceneManager.GetSelectedRoomINDEX = SceneManager.RoomsArray.Length - 1;
            }
            Utils.SetValueToEnemyFromDefinedRoom();
        }

        private static void SCENE_Next_Loaded_Room()
        {
            if (SceneManager.GetSelectedRoomINDEX < SceneManager.RoomsArray.Length - 1)
            {
                SceneManager.GetSelectedRoomINDEX += 1;
            }
            else 
            {
                SceneManager.GetSelectedRoomINDEX = 0;
            }
            Utils.SetValueToEnemyFromDefinedRoom();
        }

        private static void LIT_SelectedGroupPlus() 
        {
            if (Globals.LIT_SelectedGroup < 999)
            {
                Globals.LIT_SelectedGroup++;
            }
        }

        private static void LIT_SelectedGroupMinus() 
        {
            if (Globals.LIT_SelectedGroup > 0)
            {
                Globals.LIT_SelectedGroup--;
            }
        }

        private static void EFF_SelectedGroupPlus() 
        {
            if (Globals.EFF_SelectedGroup < 999)
            {
                Globals.EFF_SelectedGroup++;
            }
        }

        private static void EFF_SelectedGroupMinus() 
        {
            if (Globals.EFF_SelectedGroup > 0)
            {
                Globals.EFF_SelectedGroup--;
            }
        }

        private static void CAM_TABLE3_SelectedGroupPlus()
        {
            if (Globals.CAM_TABLE3_SelectedGroup_ByIndex < 999)
            {
                Globals.CAM_TABLE3_SelectedGroup_ByIndex++;
            }
        }

        private static void CAM_TABLE3_SelectedGroupMinus()
        {
            if (Globals.CAM_TABLE3_SelectedGroup_ByIndex > 0)
            {
                Globals.CAM_TABLE3_SelectedGroup_ByIndex--;
            }
        }

        private static void CAM_TABLE3_SelectedOrderIdPlus()
        {
            if (Globals.CAM_TABLE3_SelectedOrderID < 999)
            {
                Globals.CAM_TABLE3_SelectedOrderID++;
            }
        }

        private static void CAM_TABLE3_SelectedOrderIdMinus()
        {
            if (Globals.CAM_TABLE3_SelectedOrderID > 0)
            {
                Globals.CAM_TABLE3_SelectedOrderID--;
            }
        }

        private static readonly AdvWidget __RoomID = new("##RoomID");
        private static readonly AdvWidget __LightGroupID = new("##LightGroupID");
        private static readonly AdvWidget __EffectGroupID = new("##EffectGroupID");
        private static readonly AdvWidget __CamTable3GroupID = new("##CamTable3GroupID");
        private static readonly AdvWidget __CamTable3OrderID = new("##CamTable3OrderID");

    }

}
