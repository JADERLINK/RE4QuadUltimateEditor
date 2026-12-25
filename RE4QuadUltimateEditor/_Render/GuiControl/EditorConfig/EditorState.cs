using ImGuiNET;
using Re4QuadSRC;

namespace GuiControl;

public static class EditorState
{
    public static bool showHierarchy = true;
    public static bool showInspector = true;
    public static bool showViewport = true;
    public static bool showMoveControl = true;
    public static bool showConsole = true;
    public static bool showRoomsAndProjects = true;
    public static bool showInfos = true;
    public static bool showFilesHeader = true;
    public static bool showSelectedNodes = true;
}

public static class EditorInput
{
    public static ImGuiButtonFlags MouseNavigationFlag = ImGuiButtonFlags.MouseButtonLeft; //botão para movimentação camera
    public static ImGuiMouseButton MouseNavigation = ImGuiMouseButton.Left; //botão para movimentação camera
    public static ImGuiMouseButton MouseSelection = ImGuiMouseButton.Right; // botão para selecionar objeto

    public static void SetInvertMouseInputInViewport() 
    {
        if (Globals.InvertMouseInputInViewport)
        {
            MouseNavigationFlag = ImGuiButtonFlags.MouseButtonRight;
            MouseNavigation = ImGuiMouseButton.Right;
            MouseSelection = ImGuiMouseButton.Left;
        }
        else 
        {
            MouseNavigationFlag = ImGuiButtonFlags.MouseButtonLeft;
            MouseNavigation = ImGuiMouseButton.Left;
            MouseSelection = ImGuiMouseButton.Right;
        }
    }

}