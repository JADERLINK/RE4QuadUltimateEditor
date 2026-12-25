using Archives.Others;
using GuiControl;
using GuiControl.Controls;
using GuiControl.Utility;
using ImGuiNET;
using Re4QuadSRC;

namespace PropertyGrid.Drawers.Explicit
{
    //this is a explicit data based drawer that checks for definition rules and draw based on that (very performant)
    public static class ExplicitDrawer
    {
        public static float ExtraScroolPosX = 0;

        private static readonly Utf8ToWrite TitleUtf8 = new(8192);

        public unsafe static void Draw(DataComponent recipe)
        {
            SysVector2 Fmin = ImGui.GetItemRectMin(); // Canto superior esquerdo absoluto

            float ImGuiGetContentRegionAvailX = ImGui.GetContentRegionAvail().X;
            SysVector2 cursorPos = ImGui.GetCursorPos();

            float ButtonPos = ImGuiGetContentRegionAvailX - InspectorPanel.SharedColumnWidth + ExtraScroolPosX;
            if (ButtonPos < 10)
            {
                ButtonPos = 10;
                float newSharedColumnWidth = ImGuiGetContentRegionAvailX + ExtraScroolPosX - 20;
                if (newSharedColumnWidth >= 110)
                {
                    InspectorPanel.SharedColumnWidth = newSharedColumnWidth;
                }
            }
            ImGui.SetCursorPos(new SysVector2(ButtonPos, cursorPos.Y + 3));
            ImGui.Button("##ScroolButton", new SysVector2(-1, 0));
            if (ImGui.IsItemHovered())
            {
                ImGui.SetMouseCursor(ImGuiMouseCursor.ResizeEW);
            }

            // 4. Lógica de movimentação
            if (ImGui.IsItemActive() && ImGui.IsMouseDragging(ImGuiMouseButton.Left))
            {
                ImGui.SetMouseCursor(ImGuiMouseCursor.ResizeEW);

                // Obtém o quanto o mouse se moveu desde o último frame
                SysVector2 delta = ImGui.GetIO().MouseDelta;

                // Soma esse deslocamento à posição atual do botão
                InspectorPanel.SharedColumnWidth -= delta.X;

                //limites
                if (InspectorPanel.SharedColumnWidth < 50)
                {
                    InspectorPanel.SharedColumnWidth = 50;
                }
                else if (InspectorPanel.SharedColumnWidth > ImGuiGetContentRegionAvailX + ExtraScroolPosX - 20)
                {
                    InspectorPanel.SharedColumnWidth = ImGuiGetContentRegionAvailX + ExtraScroolPosX - 20;
                }
            }

            ImGui.SetCursorPos(cursorPos);
            ImGui.Dummy(new SysVector2(-1, 2));
            ImGui.PushFont(UtilityFont.mainFontBold);

            TitleUtf8.Clear();
            if (recipe?.DefineTitle != null) { recipe?.DefineTitle?.Invoke(TitleUtf8); }
            else { TitleUtf8.WriteText("TEXT ERROR"u8); }
            ImGuiNative.igBulletText(TitleUtf8);

            if (ImGui.IsItemHovered(ImGuiHoveredFlags.DelayNormal))
            {
                ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new SysVector2(8f, 8f));
                ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetColorU32(ImGuiCol.WindowBg));
                ImGui.BeginTooltip();
                ImGuiNative.igTextUnformatted(TitleUtf8, TitleUtf8.GetEndPtr());
                ImGui.EndTooltip();
                ImGui.PopStyleVar();
                ImGui.PopStyleColor();
            }
            ImGui.PopFont();
            ImGui.SetCursorPosY(ImGui.GetCursorPos().Y + 2);
            DrawUtils.DrawLine();

            ImGui.SetCursorPosY(ImGui.GetCursorPos().Y - 4);
            ImGui.BeginChild("##Props", new SysVector2(-1, -1), ImGuiChildFlags.None);

            float ImGuiGetContentRegionAvailY = ImGui.GetContentRegionAvail().Y;
            SysVector2 min = ImGui.GetItemRectMin(); // Canto superior esquerdo absoluto
            SysVector2 max = ImGui.GetItemRectMax(); // Canto inferior direito absoluto

            ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 1f);
            ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, new SysVector2(4f, 2f));
            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new SysVector2(0f, 0f));
            ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new SysVector2(0f, 0f));
            ImGui.PushStyleVar(ImGuiStyleVar.ItemInnerSpacing, new SysVector2(6f, 0f));
            if (Globals.UseWhiteTheme) { ImGui.PushStyleColor(ImGuiCol.FrameBg, ImGui.GetColorU32(ImGuiCol.WindowBg)); }

            ImGui.PushStyleColor(ImGuiCol.Border, MyStyle.CustomBorderColor);
            ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetColorU32(ImGuiCol.FrameBg));
            ImGui.PushStyleColor(ImGuiCol.NavCursor, SysVector4.Zero);

            foreach (IProperty prop in recipe?.Property)
            {
                prop.Draw();
            }

            ImGui.PopStyleVar(5);
            ImGui.PopStyleColor(3);

            if (Globals.UseWhiteTheme) { ImGui.PopStyleColor(1); }

            float scrollMaxY = ImGui.GetScrollMaxY();
            if (scrollMaxY > 0)
            {
                ExtraScroolPosX = -ImGui.GetStyle().ScrollbarSize - 1;
                // Se for maior que 0, a barra de rolagem existe e o conteúdo é maior que a janela
            }
            else 
            {
                ExtraScroolPosX = 0;
            }

            ImGui.EndChild();

            // desenho das linhas nos cantos
            SysVector2 endCursorPos = ImGui.GetCursorPos();

            var drawList = ImGui.GetWindowDrawList();

            // Linha Lateral Esquerda
            drawList.AddLine(new SysVector2(min.X, min.Y - 1), new SysVector2(min.X, min.Y + ImGuiGetContentRegionAvailY), MyStyle.UCustomBorderColor);
            drawList.AddLine(new SysVector2(min.X +1, min.Y -1), new SysVector2(min.X +1, min.Y  + ImGuiGetContentRegionAvailY), MyStyle.UCustomBorderColor);
            // Linha Lateral Direita
            drawList.AddLine(new SysVector2(max.X + ExtraScroolPosX, min.Y - 1), new SysVector2(max.X + ExtraScroolPosX, min.Y + ImGuiGetContentRegionAvailY), MyStyle.UCustomBorderColor);
            drawList.AddLine(new SysVector2(max.X -1 + ExtraScroolPosX, min.Y - 1), new SysVector2(max.X -1 + ExtraScroolPosX, min.Y + ImGuiGetContentRegionAvailY), MyStyle.UCustomBorderColor);
            // linha inferior
            drawList.AddLine(new SysVector2(min.X, Fmin.Y + endCursorPos.Y - 4), new SysVector2(max.X + ExtraScroolPosX, Fmin.Y + endCursorPos.Y - 4), MyStyle.UCustomBorderColor);
        }

    }
}