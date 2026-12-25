using Archives.AProject;
using Archives.Others;
using GuiControl.Utility;
using ImGuiNET;
using Re4QuadLangSRC;
using RE4QuadUltimateEditor;
using System;
using System.IO;

namespace GuiControl.Controls
{
    public static class InfosPanel
    {
       
        public static void Draw()
        {
            unsafe { ImGuiNative.igText(MenuStripComponent.Displayedinfo.GetPtr()); }
            ImGui.Text(string.Empty);

            // aqui vai ter a opção de renomear no nome do projeto
            // diz que tipo de projeto é;
            // exibe os diretorios dos arquivos

            if (SceneManager.SelectedProject != null)
            {
                ImGui.PushFont(UtilityFont.mainFontBold);
                ImGui.Text(LangText.Text_InfosPanel_Project_Name);
                ImGui.PopFont();
                string name = SceneManager.SelectedProject.ProjectName;
                ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X < 160 ? 160 : -1.0f);
                if (ImGui.InputText("##ProjectName", ref name, 100, ImGuiInputTextFlags.CallbackAlways, PropertyGrid.Drawers.Widget.InsertMode.callbackTextDelegate))
                {
                    SceneManager.SelectedProject.ProjectName = name;
                }

                if (SceneManager.SelectedProject.ProjectType.Origin == ProjectOrigin.NewEmptyProject)
                {
                    CustomText(LangText.Text_InfosPanel_Project_Type, LangText.Menu_File_Project_New);
                }
                else if (SceneManager.SelectedProject.ProjectType.Origin == ProjectOrigin.OpenWithSource)
                {
                    CustomText(LangText.Text_InfosPanel_Project_Type, LangText.Menu_File_Project_Open);
                }

                ImGui.Text(string.Empty);
                ImGui.PushFont(UtilityFont.mainFontBold);
                ImGui.Text(LangText.Text_InfosPanel_Directories);
                ImGui.PopFont();
                Directories();
            }
            else // nenhum projeto selecionado
            {
                ImGui.Text(LangText.Text_No_project_selected);
                ImGui.Text(string.Empty);

                ImGui.PushFont(UtilityFont.mainFontBold);
                ImGui.Text(LangText.Text_InfosPanel_Directories);
                ImGui.PopFont();
                ShowDirectory(LangText.DirectoryESL, SceneManager.FilePathESL);
                ShowDirectory(LangText.DirectoryQuadCustom, SceneManager.FilePathQuadCustom);
                ImGui.Text(string.Empty);

                Credits.EmptySelectionCredits();
            }
        }

        private unsafe static void CustomText(string text1, string text2) 
        {
            Utf8Helper.Shared.Clear();
            Utf8Helper.Shared.WriteText(text1).WriteText(" "u8).WriteText(text2);
            ImGuiNative.igText(Utf8Helper.Shared.GetPtr());
        }

        private unsafe static void ShowDirectory(string textDirectory, string textFilePath)
        {
            Utf8Helper.Shared.Clear();
            Utf8Helper.Shared.WriteText(textDirectory).WriteText(" "u8).WriteText(textFilePath ?? string.Empty);

            ImGuiNative.igTextDisabled(Utf8Helper.Shared.GetPtr());
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.DelayNone))
            {
                ImGui.BeginTooltip();
                ImGuiNative.igTextDisabled(Utf8Helper.Shared.GetPtr());
                ImGui.EndTooltip();
            }
        }

        public static void Directories() 
        {
            ShowDirectory(LangText.DirectoryESL, SceneManager.FilePathESL);
            if (SceneManager.SelectedProject != null)
            {
                var filePathIDX = SceneManager.SelectedProject?.FilePathEFFBLOB;
                if (filePathIDX != null &&
                Path.GetExtension(filePathIDX.AsSpan()).Equals(".IDXJ".AsSpan(), StringComparison.OrdinalIgnoreCase))
                {
                    ShowDirectory(LangText.DirectoryIDXJ, SceneManager.SelectedProject?.FilePathIDX);
                }
                else if (filePathIDX != null &&
                Path.GetExtension(filePathIDX.AsSpan()).Equals(".IDXBIG".AsSpan(), StringComparison.OrdinalIgnoreCase))
                {
                    ShowDirectory(LangText.DirectoryIDXBIG, SceneManager.SelectedProject?.FilePathIDX);
                }
                else if (filePathIDX != null && 
                    Path.GetExtension(filePathIDX.AsSpan()).Equals(".IDXRE4VRDAS".AsSpan(), StringComparison.OrdinalIgnoreCase))
                {
                    ShowDirectory(LangText.DirectoryIDXRE4VRDAS, SceneManager.SelectedProject?.FilePathIDX);
                }
                else 
                {
                    ShowDirectory(LangText.DirectoryIDX, SceneManager.SelectedProject?.FilePathIDX);
                }

                var filePathEFFBLOB = SceneManager.SelectedProject?.FilePathEFFBLOB;
                if (filePathEFFBLOB != null &&
                Path.GetExtension(filePathEFFBLOB.AsSpan()).Equals(".EFFBLOBBIG".AsSpan(), StringComparison.OrdinalIgnoreCase))
                {
                    ShowDirectory(LangText.DirectoryEFFBLOBBIG, SceneManager.SelectedProject?.FilePathEFFBLOB);
                }
                else
                {
                    ShowDirectory(LangText.DirectoryEFFBLOB, SceneManager.SelectedProject?.FilePathEFFBLOB);
                }

                ShowDirectory(LangText.DirectoryDSE, SceneManager.SelectedProject?.FilePathDSE);
                ShowDirectory(LangText.DirectoryFSE, SceneManager.SelectedProject?.FilePathFSE);
                ShowDirectory(LangText.DirectorySAR, SceneManager.SelectedProject?.FilePathSAR);
                ShowDirectory(LangText.DirectoryEAR, SceneManager.SelectedProject?.FilePathEAR);
                ShowDirectory(LangText.DirectoryITA, SceneManager.SelectedProject?.FilePathITA);
                ShowDirectory(LangText.DirectoryAEV, SceneManager.SelectedProject?.FilePathAEV);
                ShowDirectory(LangText.DirectoryCAM, SceneManager.SelectedProject?.FilePathCAM);
                ShowDirectory(LangText.DirectoryBLK, SceneManager.SelectedProject?.FilePathBLK);
                ShowDirectory(LangText.DirectoryLIT, SceneManager.SelectedProject?.FilePathLIT);
                ShowDirectory(LangText.DirectoryETS, SceneManager.SelectedProject?.FilePathETS);
                ShowDirectory(LangText.DirectoryEMI, SceneManager.SelectedProject?.FilePathEMI);
                ShowDirectory(LangText.DirectoryESE, SceneManager.SelectedProject?.FilePathESE);
            }
            ShowDirectory(LangText.DirectoryQuadCustom, SceneManager.FilePathQuadCustom);
        }

    }
}
