using ImGuiNET;

namespace GuiControl.Utility;
public static class HotkeyHelper
{
    public static bool OnlyIsCtrlPressed() 
    {
        var io = ImGui.GetIO();
        return io.KeyCtrl && !io.KeyShift && !io.KeyAlt;
    }

    public static bool OnlyIsShiftPressed()
    {
        var io = ImGui.GetIO();
        return io.KeyShift && !io.KeyCtrl && !io.KeyAlt;
    }

    public static bool OnlyIsAltPressed()
    {
        var io = ImGui.GetIO();
        return io.KeyAlt && !io.KeyCtrl && !io.KeyShift;
    }

    public static bool OnlyIsCtrlShiftPressed() 
    {
        var io = ImGui.GetIO();
        return io.KeyCtrl && io.KeyShift && !io.KeyAlt;
    }

    public static bool OnlyIsCtrlAltPressed()
    {
        var io = ImGui.GetIO();
        return io.KeyCtrl && !io.KeyShift && io.KeyAlt;
    }

    public static bool OnlyIsShiftAltPressed()
    {
        var io = ImGui.GetIO();
        return io.KeyShift && !io.KeyCtrl && io.KeyAlt;
    }

    public static bool OnlyIsCtrlShiftAltPressed()
    {
        var io = ImGui.GetIO();
        return io.KeyCtrl && io.KeyShift && io.KeyAlt;
    }

    public static bool NoSpecialKeyPressed() 
    {
        var io = ImGui.GetIO();
        return !io.KeyCtrl && !io.KeyShift && !io.KeyAlt;
    }

    public static bool IsCtrlPressed()
    {
        var io = ImGui.GetIO();
        return io.KeyCtrl;
    }

    public static bool IsShiftPressed()
    {
        var io = ImGui.GetIO();
        return io.KeyShift;
    }

    public static bool IsAltPressed()
    {
        var io = ImGui.GetIO();
        return io.KeyAlt;
    }

    public static bool IsKey(ImGuiKey key)
    {
        return ImGui.IsKeyPressed(key, false);
    }

    public static bool IsKeyWithRepeat(ImGuiKey key)
    {
        return ImGui.IsKeyPressed(key, true);
    }
}
