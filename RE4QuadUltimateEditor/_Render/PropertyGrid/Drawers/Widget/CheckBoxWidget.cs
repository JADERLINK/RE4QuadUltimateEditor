namespace PropertyGrid.Drawers.Widget;

public unsafe class CheckBoxWidget(string label)
{
    private readonly Utf8StringReadOnly _label = label;

    public bool UseCheckBox(ref bool value)
    {
        byte res = value ? (byte)1 : (byte)0;

        fixed (byte* lab = _label.AsSpan())
        {
            if (ImGuiNET.ImGuiNative.igCheckbox(lab, &res) != 0)
            {
                value = res != 0;
                return true;
            } 
        }
        return false;
    }
}

public unsafe class CheckBoxFlagWidget(string label, uint enableFlag)
{
    private readonly Utf8StringReadOnly _label = label;
    private readonly uint _EnableFlag = enableFlag;

    public bool UseCheckBox(ref uint value)
    {
        uint res = value;
        fixed (byte* lab = _label.AsSpan())
        {
            if (ImGuiNET.ImGuiNative.igCheckboxFlags_UintPtr(lab, &res, _EnableFlag) != 0)
            {
                value = res;
                return true;
            }
        }
        return false;
    }

    public bool UseCheckBox(ref ushort value)
    {
        uint res = value;
        fixed (byte* lab = _label.AsSpan())
        {
            if (ImGuiNET.ImGuiNative.igCheckboxFlags_UintPtr(lab, &res, _EnableFlag) != 0)
            {
                value = (ushort)res;
                return true;
            }
        }
        return false;
    }

    public bool UseCheckBox(ref byte value)
    {
        uint res = value;
        fixed (byte* lab = _label.AsSpan())
        {
            if (ImGuiNET.ImGuiNative.igCheckboxFlags_UintPtr(lab, &res, _EnableFlag) != 0)
            {
                value = (byte)res;
                return true;
            }
        }
        return false;
    }

}
