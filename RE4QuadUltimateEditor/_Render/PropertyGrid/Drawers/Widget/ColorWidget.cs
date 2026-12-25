using ImGuiNET;

namespace PropertyGrid.Drawers.Widget
{
    public unsafe class ColorWidget(string label)
    {
        private readonly Utf8StringReadOnly _label = label;

        public bool DrawColorEdit3(ref SysVector3 value)
        {
            fixed (byte* lab = _label.AsSpan())
            fixed (SysVector3* p_value = &value)
            {
                return ImGuiNative.igColorEdit3(lab, p_value, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel) != 0;
            }
        }

        public bool DrawColorEdit4(ref SysVector4 value)
        {
            fixed (byte* lab = _label.AsSpan())
            fixed (SysVector4* p_value = &value)
            {
                return ImGuiNative.igColorEdit4(lab, p_value, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel | ImGuiColorEditFlags.AlphaPreview) != 0;
            }
        }

        public bool DrawColorButtonWithAlpha(ref SysVector4 value)
        {
            fixed (byte* lab = _label.AsSpan())
            {
                ImGuiNative.igColorButton(lab, value, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel | ImGuiColorEditFlags.AlphaPreview, default);
            }
            return false;
        }

        public bool DrawColorButtonWithoutAlpha(ref SysVector4 value)
        {
            fixed (byte* lab = _label.AsSpan())
            {
                ImGuiNative.igColorButton(lab, value, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel, default);
            }
            return false;
        }
    }
}
