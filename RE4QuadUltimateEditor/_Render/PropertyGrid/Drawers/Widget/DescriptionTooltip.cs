#nullable enable
using Archives.Others;
using GuiControl.Utility;
using ImGuiNET;
using System;

namespace PropertyGrid.Drawers.Widget
{
    public class DescriptionTooltip(
        Func<ReadOnlySpan<char>> label, 
        Func<ReadOnlySpan<char>>? offsetDesc, 
        Func<ReadOnlySpan<char>>? pathTag, 
        Func<ReadOnlySpan<char>>? description)
    {
        private readonly Func<ReadOnlySpan<char>> label = label ?? (() => "ERROR");
        private readonly Func<ReadOnlySpan<char>>? offsetDesc = offsetDesc;
        private readonly Func<ReadOnlySpan<char>>? pathTag = pathTag;
        private readonly Func<ReadOnlySpan<char>>? description = description;

        public void SetTooltip()
        {
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.DelayNormal))
            {
                ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetColorU32(ImGuiCol.WindowBg));
                ImGui.PushStyleVar(ImGuiStyleVar.PopupBorderSize, 4f);
                ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new SysVector2(6f, 6f));
                ImGui.BeginTooltip();
                ImGui.PushFont(UtilityFont.mainFontBold);
                ImGui.TextUnformatted(label());
                ImGui.PopFont();
                if (offsetDesc != null)
                {
                    ImGui.TextUnformatted(offsetDesc());
                }
                if (pathTag != null)
                {
                    ImGui.TextUnformatted(pathTag());
                }
                if (description != null)
                {
                    ImGui.TextUnformatted(string.Empty);
                    ImGui.TextUnformatted(description());
                }
                ImGui.EndTooltip();
                ImGui.PopStyleVar(2);
                ImGui.PopStyleColor();
            }
        }
    }

    public class BasicDescriptionTooltip(Func<ReadOnlySpan<char>> label, Func<ReadOnlySpan<char>> description)
    {
        private readonly Func<ReadOnlySpan<char>> label = label ?? (() => "ERROR");
        private readonly Func<ReadOnlySpan<char>> description = description ?? (() => "ERROR");

        public void SetTooltip()
        {
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.DelayNormal))
            {
                ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetColorU32(ImGuiCol.WindowBg));
                ImGui.PushStyleVar(ImGuiStyleVar.PopupBorderSize, 4f);
                ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new SysVector2(6f, 6f));
                ImGui.BeginTooltip();
                ImGui.PushFont(UtilityFont.mainFontBold);
                ImGui.TextUnformatted(label());
                ImGui.PopFont();
                ImGui.TextUnformatted(description());
                ImGui.EndTooltip();
                ImGui.PopStyleVar(2);
                ImGui.PopStyleColor();
            }
        }

    }

    public class BasicTooltip(Func<ReadOnlySpan<char>> label)
    {
        private readonly Func<ReadOnlySpan<char>> label = label ?? (() => "ERROR");

        public void SetTooltip()
        {
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.DelayNormal))
            {
                ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetColorU32(ImGuiCol.WindowBg));
                ImGui.PushStyleVar(ImGuiStyleVar.PopupBorderSize, 4f);
                ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new SysVector2(6f, 6f));
                ImGui.BeginTooltip();
                ImGui.PushFont(UtilityFont.mainFontBold);
                ImGui.TextUnformatted(label());
                ImGui.PopFont();
                ImGui.EndTooltip();
                ImGui.PopStyleVar(2);
                ImGui.PopStyleColor();
            }
        }
    }

    public class BasicTooltipUtf8(Action<Utf8ToWrite> label, Utf8ToWrite? buffer = null)
    {
        private readonly Action<Utf8ToWrite> label = label ?? ((Utf8ToWrite text) => { text.Clear(); text.WriteText("ERROR"u8); });
        private readonly Utf8ToWrite _text = buffer ?? new Utf8ToWrite(256); 

        public unsafe void SetTooltip()
        {
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.DelayNormal))
            {
                ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetColorU32(ImGuiCol.WindowBg));
                ImGui.PushStyleVar(ImGuiStyleVar.PopupBorderSize, 4f);
                ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new SysVector2(6f, 6f));
                ImGui.BeginTooltip();
                ImGui.PushFont(UtilityFont.mainFontBold);
                _text.Clear();
                label(_text);
                ImGuiNative.igTextUnformatted(_text.GetPtr(), _text.GetEndPtr());
                ImGui.PopFont();
                ImGui.EndTooltip();
                ImGui.PopStyleVar(2);
                ImGui.PopStyleColor();
            }
        }
    }
}
