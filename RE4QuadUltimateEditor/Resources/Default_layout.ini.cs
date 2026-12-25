using System.IO;

namespace RE4Quad.Resources;

public static class Default_layout
{
    public static void Check()
    {
        string fileName = "imgui.ini";
        //manage startup layout
        if (!File.Exists(fileName))
        {
            //if null, generate new defalt
            try { File.WriteAllText(fileName, file); } catch { }
        }

    }

private const string file =
"""
[Window][DockSpaceHost]
Pos=0,0
Size=900,540
Collapsed=0

[Window][Debug##Default]
Pos=60,60
Size=400,400
Collapsed=0

[Window][###FilesHeader]
Pos=0,283
Size=266,257
Collapsed=0
DockId=0x00000004,2

[Window][###RoomsAndProjects]
Pos=0,22
Size=266,260
Collapsed=0
DockId=0x00000003,1

[Window][###Infos]
Pos=0,283
Size=266,257
Collapsed=0
DockId=0x00000004,1

[Window][###Console]
Pos=267,394
Size=633,146
Collapsed=0
DockId=0x00000006,1

[Window][###MoveControl]
Pos=267,394
Size=633,146
Collapsed=0
DockId=0x00000006,0

[Window][###Viewport]
Pos=267,22
Size=633,371
Collapsed=0
DockId=0x00000005,0

[Window][###Hierarchy]
Pos=0,22
Size=266,260
Collapsed=0
DockId=0x00000003,0

[Window][###Inspector]
Pos=0,283
Size=266,257
Collapsed=0
DockId=0x00000004,0

[Window][###SelectedNodes]
Pos=0,22
Size=266,260
Collapsed=0
DockId=0x00000003,2

[Docking][Data]
DockSpace     ID=0x267FD6F7 Window=0x931A0C1C Pos=0,22 Size=900,518 Split=X Selected=0x29016022
  DockNode    ID=0x00000001 Parent=0x267FD6F7 SizeRef=266,518 Split=Y Selected=0xC17E0728
    DockNode  ID=0x00000003 Parent=0x00000001 SizeRef=244,260 Selected=0xDC6F7401
    DockNode  ID=0x00000004 Parent=0x00000001 SizeRef=244,257 Selected=0x128659EE
  DockNode    ID=0x00000002 Parent=0x267FD6F7 SizeRef=633,518 Split=Y Selected=0x29016022
    DockNode  ID=0x00000005 Parent=0x00000002 SizeRef=655,371 CentralNode=1 HiddenTabBar=1 Selected=0x29016022
    DockNode  ID=0x00000006 Parent=0x00000002 SizeRef=655,146 Selected=0x70A15DCB


[MyEditorState]
@showConsole=True
@showFilesHeader=True
@showHierarchy=True
@showInfos=True
@showInspector=True
@showSelectedNodes=True
@showMoveControl=True
@showRoomsAndProjects=True
@showViewport=True
""";

}
