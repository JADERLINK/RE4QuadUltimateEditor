using Archives.AProject;
using Archives.Others;
using Archives.ZNodes;
using GuiControl.Controls.PopupPanel;
using GuiControl.Controls.SubMenuStrip;
using GuiControl.Utility;
using ImGuiNET;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using RE4QuadUltimateEditor;
using System;
using System.Linq;

namespace GuiControl.Controls;

public static class MenuStripComponent
{
    public static void Hotkey()
    {
    
        if (ViewMenuStrip.Hotkey()) {}

        else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.Insert))
        {
            AddNewObjPopup.ShowAddNewObjPopup = true;
        }

        else if (HotkeyHelper.OnlyIsCtrlPressed() && HotkeyHelper.IsKey(ImGuiKey.Delete))
        {
            DeleteSelectedObjPopup.ShowDeleteSelectedObjPopup = true;
        }

        else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKeyWithRepeat(ImGuiKey.UpArrow))
        {
            Edit_MoveObjectUp();
        }

        else if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKeyWithRepeat(ImGuiKey.DownArrow))
        {
            Edit_MoveObjectDown();
        }

        else if (HotkeyHelper.IsKey(ImGuiKey.F3) && HotkeyHelper.NoSpecialKeyPressed())
        {
            SelectRoomPopup.ShowSelectRoomPopup = true;
        }

        InsertModeHotKey();

    }

    public static void Draw()
    {
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 0f);
        ImGui.PushStyleColor(ImGuiCol.FrameBg, ImGui.GetStyle().Colors[(int)ImGuiCol.PopupBg]);

        if (ImGui.BeginMenuBar())
        {
            //------------
            //FILE BUTTON
            //------------
            FileMenuStrip.Draw();

            //------------
            //EDIT BUTTON
            //------------
            if (ImGui.BeginMenu(LangText.Menu_Edit))
            {
                if (ImGui.MenuItem(LangText.Menu_Edit_AddNewObjects, "Ctrl+Ins"))
                {
                    AddNewObjPopup.ShowAddNewObjPopup = true;
                }
                if (ImGui.MenuItem(LangText.Menu_Edit_DeleteSelectedObjects, "Ctrl+Del"))
                {
                    DeleteSelectedObjPopup.ShowDeleteSelectedObjPopup = true;
                }
                ImGui.Separator();
                if (ImGui.MenuItem(LangText.Menu_Edit_MoveObjectUp, "Alt+Up"))
                {
                    Edit_MoveObjectUp();
                }
                if (ImGui.MenuItem(LangText.Menu_Edit_MoveObjectDown, "Alt+Down"))
                {
                    Edit_MoveObjectDown();
                }
                ImGui.Separator();

                if (ImGui.BeginMenu(LangText.Menu_Edit_InsertMode)) 
                {
                    ImGui.MenuItem(LangText.Menu_Edit_InsertMode_InsertInWidgeteHexNum, "Alt+Insert", ref Globals.InsertInWidgetHexNum);
                    ImGui.MenuItem(LangText.Menu_Edit_InsertMode_InsertInWidgetTextDec, "Shift+Alt+Insert", ref Globals.InsertInWidgetTextDec);
                    ImGui.EndMenu();
                }

                ImGui.EndMenu();
            }

            //------------
            //VIEW BUTTON
            //------------
            ViewMenuStrip.Draw();

            //------------
            //WINDOW BUTTON
            //------------
            if (ImGui.BeginMenu(LangText.Menu_Window))
            {
                ImGui.MenuItem(LangText.Window_Hierarchy, string.Empty, ref EditorState.showHierarchy);
                ImGui.MenuItem(LangText.Window_Inspector, string.Empty, ref EditorState.showInspector);
                ImGui.MenuItem(LangText.Window_Viewport, string.Empty, ref EditorState.showViewport);
                ImGui.MenuItem(LangText.Window_Console, string.Empty, ref EditorState.showConsole);
                ImGui.MenuItem(LangText.Window_MoveControl, string.Empty, ref EditorState.showMoveControl);
                ImGui.MenuItem(LangText.Window_RoomsAndProjects, string.Empty, ref EditorState.showRoomsAndProjects);
                ImGui.MenuItem(LangText.Window_Infos, string.Empty, ref EditorState.showInfos);
                ImGui.MenuItem(LangText.Window_FilesHeader, string.Empty, ref EditorState.showFilesHeader);
                ImGui.MenuItem(LangText.Window_SelectedNodes, string.Empty, ref EditorState.showSelectedNodes);
                ImGui.EndMenu();
            }

            //------------
            //MISC BUTTON
            //------------
            if (ImGui.BeginMenu(LangText.Menu_Misc))
            {
                if (ImGui.MenuItem(LangText.Menu_Misc_Options))
                {
                    OptionsPopup.ShowOptionsPopup = true;
                }
                if (ImGui.MenuItem(LangText.Menu_Misc_Credits))
                {
                    CreditsPopup.ShowCreditsPopup = true;
                }

                ImGui.EndMenu();
            }

            //------------
            //SELECT ROOM BUTTON
            //------------
            string RoomButtonText = SceneManager.GetSelectedRoomContainer?.RoomNameDisplay != null ? SceneManager.GetSelectedRoomContainer.RoomNameDisplay : LangText.Menu_SelectRoom;
            if (ImGui.MenuItem(RoomButtonText))
            {
                SelectRoomPopup.ShowSelectRoomPopup = true;
            }

            DrawFPSCounter();
            MyAd();

            ImGui.EndMenuBar();
        }   

        ImGui.PopStyleVar();
        ImGui.PopStyleColor();
    }

    private static void MyAd() 
    {
        ImGui.PushFont(UtilityFont.mainFontBold);
        var pos = ImGui.GetCursorPos();
        var sizeX = ImGui.GetWindowSize().X;
        var textlength = ImGui.CalcTextSize(Credits.AdRootBar).X + 4;
        float calc = sizeX - textlength;
        if (calc < pos.X) { calc = pos.X; }
        ImGui.SetCursorPos(new SysVector2(calc, pos.Y));
        ImGui.AlignTextToFramePadding();
        ImGui.TextDisabled(Credits.AdRootBar);
        ImGui.PopFont();
    }

    // funções dos botões compartilhados entre o MenuStrip e o Hotkey

    private static void Edit_MoveObjectUp()
    {
        var ordernedSelectedNodes = SceneManager.SelectedTreeView.SelectedNodes.Values.OrderBy(n => n.Node.Index);
        foreach (var it in ordernedSelectedNodes)
        {
            ObjectNode item = it.Node as ObjectNode;

            if (item.Group == GroupType.ETS
             || item.Group == GroupType.ITA
             || item.Group == GroupType.AEV
             || item.Group == GroupType.DSE
             || item.Group == GroupType.FSE
             || item.Group == GroupType.SAR
             || item.Group == GroupType.EAR
             || item.Group == GroupType.ESE
             || item.Group == GroupType.EMI
             || item.Group == GroupType.QUAD_CUSTOM
             || item.Group == GroupType.LIT_ENTRYS
             || item.Group == GroupType.LIT_GROUPS
             || item.Group == GroupType.EFF_EffectEntry
             || item.Group == GroupType.EFF_Table0
             || item.Group == GroupType.EFF_Table1
             || item.Group == GroupType.EFF_Table2
             || item.Group == GroupType.EFF_Table3
             || item.Group == GroupType.EFF_Table4
             || item.Group == GroupType.EFF_Table6
             || item.Group == GroupType.EFF_Table9
             || item.Group == GroupType.EFF_Table7_Effect_0
             || item.Group == GroupType.EFF_Table8_Effect_1
             || item.Group == GroupType.BLK_Table1
             || item.Group == GroupType.BLK_Table2
             || item.Group == GroupType.BLK_Table3
             || item.Group == GroupType.CAM_Table1
             || item.Group == GroupType.CAM_Table2
             || item.Group == GroupType.CAM_Table3
             || item.Group == GroupType.CAM_Table4
             || item.Group == GroupType.CAM_TRIGGERZONE_POINT
             || item.Group == GroupType.CAM_CAMERA_OBJECT
             || item.Group == GroupType.CAM_SUB_OBJECT
             || item.Group == GroupType.EXTRAS
               )
            {
                int index = item.Index;
                if (index > 0)
                {
                    var Parent = item.Parent;
                    item.Remove();
                    Parent.Items.Insert(index - 1, item);

                    if (Parent is Archives.Interfaces.IChangeAmountIndexFix nodeIndexFix)
                    {
                        nodeIndexFix.ChangeAmountCallbackMethods().OnMoveNode();
                    }
                }
            }

        }

        Viewport3D.UpdateSceneGL();
        HierarchyPanel.WantForcesSelectNodeVisible = true;
    }   

    private static void Edit_MoveObjectDown()
    {
        var invSelectedNodes = SceneManager.SelectedTreeView.SelectedNodes.Values.OrderByDescending(n => n.Node.Index);
        foreach (var it in invSelectedNodes)
        {
            ObjectNode item = it.Node as ObjectNode;

            if (item.Group == GroupType.ETS
             || item.Group == GroupType.ITA
             || item.Group == GroupType.AEV
             || item.Group == GroupType.DSE
             || item.Group == GroupType.FSE
             || item.Group == GroupType.SAR
             || item.Group == GroupType.EAR
             || item.Group == GroupType.ESE
             || item.Group == GroupType.EMI
             || item.Group == GroupType.QUAD_CUSTOM
             || item.Group == GroupType.LIT_ENTRYS
             || item.Group == GroupType.LIT_GROUPS
             || item.Group == GroupType.EFF_EffectEntry
             || item.Group == GroupType.EFF_Table0
             || item.Group == GroupType.EFF_Table1
             || item.Group == GroupType.EFF_Table2
             || item.Group == GroupType.EFF_Table3
             || item.Group == GroupType.EFF_Table4
             || item.Group == GroupType.EFF_Table6
             || item.Group == GroupType.EFF_Table9
             || item.Group == GroupType.EFF_Table7_Effect_0
             || item.Group == GroupType.EFF_Table8_Effect_1
             || item.Group == GroupType.BLK_Table1
             || item.Group == GroupType.BLK_Table2
             || item.Group == GroupType.BLK_Table3
             || item.Group == GroupType.CAM_Table1
             || item.Group == GroupType.CAM_Table2
             || item.Group == GroupType.CAM_Table3
             || item.Group == GroupType.CAM_Table4
             || item.Group == GroupType.CAM_TRIGGERZONE_POINT
             || item.Group == GroupType.CAM_CAMERA_OBJECT
             || item.Group == GroupType.CAM_SUB_OBJECT
             || item.Group == GroupType.EXTRAS
               )
            {
                int index = item.Index;
                var Parent = item.Parent;
                if (index < Parent.Items.Count - 1)
                {
                    item.Remove();
                    Parent.Items.Insert(index + 1, item);

                    if (Parent is Archives.Interfaces.IChangeAmountIndexFix nodeIndexFix)
                    {
                        nodeIndexFix.ChangeAmountCallbackMethods().OnMoveNode();
                    }
                }
            }

        }

        Viewport3D.UpdateSceneGL();
        HierarchyPanel.WantForcesSelectNodeVisible = true;
    }


    #region FPS counter

    private static void CalcFPS()
    {
        if (seconds != DateTime.Now.Second)
        {
            Displayedinfo.Clear();
            Displayedinfo
                .WriteText("("u8)
                .WriteFloatF0(ImGui.GetIO().Framerate)
                .WriteText(" fps) ["u8)
                .WriteFloatF1(ImGui.GetIO().DeltaTime * 1000)
                .WriteText(" ms] "u8)
                .WriteDateTimeNow();

            seconds = DateTime.Now.Second;
        }
    }

    private static unsafe void DrawFPSCounter()
    {
        CalcFPS();
        ImGuiNative.igText(Displayedinfo.GetPtr());
    }

    private static int seconds = 0;
    public static readonly Utf8ToWrite Displayedinfo = new Utf8ToWrite(2048);

    public static unsafe void DrawBackFPSCounter()
    {
        CalcFPS();
        ImDrawListPtr drawList = ImGui.GetBackgroundDrawList();
        SysVector2 pos = new SysVector2(6, 4);
        ImGuiNative.ImDrawList_AddText_Vec2(drawList.NativePtr, pos, 0xffffffff, Displayedinfo.GetPtr(), Displayedinfo.GetEndPtr());
    }


    #endregion

    #region InsertMode Display

    public static void InsertModeHotKey() 
    {
        if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Insert))
        {
            Globals.InsertInWidgetHexNum = !Globals.InsertInWidgetHexNum;
        }

        if (HotkeyHelper.OnlyIsShiftAltPressed() && HotkeyHelper.IsKey(ImGuiKey.Insert))
        {
            Globals.InsertInWidgetTextDec = !Globals.InsertInWidgetTextDec;
        }
    }

    public static unsafe void InsertModeDisplay() 
    {
        ImDrawListPtr drawList = ImGui.GetBackgroundDrawList();

        SysVector2 pos1 = new SysVector2(6, 6 + ImGui.GetFontSize());
        Utf8Helper.Shared.Clear();
        Utf8Helper.Shared.WriteText(LangText.Menu_Edit_InsertMode_InsertInWidgeteHexNum);
        Utf8Helper.Shared.WriteText(": "u8);
        Utf8Helper.Shared.WriteText(Globals.InsertInWidgetHexNum ? LangText.Menu_Edit_InsertMode_Enabled : LangText.Menu_Edit_InsertMode_Disabled);
        Utf8Helper.Shared.WriteText("  |  Alt+Insert"u8);

        ImGuiNative.ImDrawList_AddText_Vec2(drawList.NativePtr, pos1, 0xffffffff, Utf8Helper.Shared.GetPtr(), Utf8Helper.Shared.GetEndPtr());

        SysVector2 pos2 = new SysVector2(6, 8 + ImGui.GetFontSize() * 2);
        Utf8Helper.Shared.Clear();
        Utf8Helper.Shared.WriteText(LangText.Menu_Edit_InsertMode_InsertInWidgetTextDec);
        Utf8Helper.Shared.WriteText(": "u8);
        Utf8Helper.Shared.WriteText(Globals.InsertInWidgetTextDec ? LangText.Menu_Edit_InsertMode_Enabled : LangText.Menu_Edit_InsertMode_Disabled);
        Utf8Helper.Shared.WriteText("  |  Shift+Alt+Insert"u8);

        ImGuiNative.ImDrawList_AddText_Vec2(drawList.NativePtr, pos2, 0xffffffff, Utf8Helper.Shared.GetPtr(), Utf8Helper.Shared.GetEndPtr());
    }

    #endregion

}