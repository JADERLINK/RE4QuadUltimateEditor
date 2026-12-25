using GuiControl;
using ImGuiNET;
using PropertyGrid.Drawers.Explicit;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;

namespace PropertyGrid.Drawers.Widget
{
    public static class ListWidget
    {
        public static bool Draw<Tvalue, TList>(ReadOnlySpan<char> label, ref Tvalue value, TList list) where TList : ICustomList<Tvalue> where Tvalue : struct 
        {
            if (list == null || list.Dic == null || list.Dic.Count == 0)
            {
                DrawEmptyListBox(list?.DefaultValue ?? LangText.ListBox_Another_Value);
                return false;
            }

            Tvalue copy = value;
            list.Dic.TryGetValue(copy, out string title);
            title ??= list.DefaultValue;

            bool isChanged = false;

            if (ImGui.BeginCombo(label, title, ImGuiComboFlags.HeightLarge))
            {
                foreach (var item in list.Dic)
                {
                    bool IsSelected = (copy.Equals(item.Key));

                    // Renderiza cada item da lista
                    if (ImGui.Selectable(item.Value, IsSelected))
                    {
                        value = item.Key;
                        isChanged = true;
                    }

                    // Define o foco inicial no item selecionado quando abrir o combo
                    if (IsSelected)
                    {
                        ImGui.SetItemDefaultFocus();
                    }
                }

                ImGui.EndCombo(); // Sempre feche o BeginCombo
            }
      
            return isChanged;
        }

        private static void DrawEmptyListBox(string label) 
        {
            ImGui.PushStyleVar(ImGuiStyleVar.ButtonTextAlign, new SysVector2(0.0f, 0.5f));
            ImGui.PushStyleColor(ImGuiCol.Button, ImGui.GetColorU32(ImGuiCol.FrameBg));
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, ImGui.GetColorU32(ImGuiCol.FrameBg));
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, ImGui.GetColorU32(ImGuiCol.FrameBg));
            ImGui.PushStyleColor(ImGuiCol.Text, ImGui.GetColorU32(ImGuiCol.TextDisabled));
            ImGui.Button(label, new SysVector2(-1, 0));
            ImGui.PopStyleColor(4);
            ImGui.PopStyleVar();
        }

        public static bool EnemiesListDraw(ReadOnlySpan<char> label, ref ushort value, ICustomList<ushort> list)
        {
            if (list == null || list.Dic == null || list.Dic.Count == 0)
            {
                DrawEmptyListBox(list?.DefaultValue ?? LangText.ListBox_Unknown_Enemy);
                return false;
            }

            bool contains = true;
            ushort copy = value;
            ushort alt = (ushort)((copy & 0xFF00) | 0xFF);
            ushort altcompare = (ushort)(copy & 0xFF00);

            if (list.Dic.TryGetValue(copy, out string title) == false)
            {
                contains = false;

                if (DataBase.Naming_EnemiesIDs.Dic.TryGetValue(alt, out var cont) && alt != 0xFFFF)
                {
                    string tempTitle = cont.LongName ?? list.DefaultValue;
                    title = (cont.HexID >> 8).ToString("X2") + "XX: " + tempTitle;
                }
            }

            title ??= list.DefaultValue;

            bool isChanged = false;

            if (ImGui.BeginCombo(label, title, ImGuiComboFlags.HeightLarge))
            {
                foreach (var item in list.Dic)
                {
                    bool IsSelected = contains == true && copy.Equals(item.Key);
                    bool IsAltSelected = contains == false && altcompare.Equals(item.Key);

                    if (IsAltSelected)
                    {
                        ImGui.PushStyleColor(ImGuiCol.Header, MyStyle.IsEnemyAltSelected);
                    }

                    // Renderiza cada item da lista
                    if (ImGui.Selectable(item.Value, IsSelected || IsAltSelected))
                    {
                        value = item.Key;
                        isChanged = true;
                    }

                    if (IsAltSelected)
                    {
                        ImGui.PopStyleColor();
                    }

                    // Define o foco inicial no item selecionado quando abrir o combo
                    if (IsSelected || IsAltSelected)
                    {
                        ImGui.SetItemDefaultFocus();
                    }
                }

                ImGui.EndCombo(); // Sempre feche o BeginCombo
            }

            return isChanged;
        }
    }
}
