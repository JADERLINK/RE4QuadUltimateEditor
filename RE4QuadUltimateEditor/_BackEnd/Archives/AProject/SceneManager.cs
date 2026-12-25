using Archives.ZContainer;
using NsTheRender;
using PropertyGrid;
using Re4QuadSRC;
using System.Collections.Generic;

namespace Archives.AProject;

public static class SceneManager
{
    //-----------------
    //Rooms:

    public static RoomContainer[] RoomsArray { get; private set; }

    public static RoomContainer GetSelectedRoomContainer
    {
        get
        {
            if (SelectedProject != null)
            {
                return RoomsArray[SelectedProject.RoomSelectedINDEX];
            }
            return RoomsArray[NoneProjectRoomSelectedINDEX];
        }
        set
        {
            if (SelectedProject != null)
            {
                RoomsArray[SelectedProject.RoomSelectedINDEX] = value;
            }
            else 
            {
                RoomsArray[NoneProjectRoomSelectedINDEX] = value;
            }
        }
    }

    public static RoomSelectedObj GetSelectedRoom
    {
        get
        {
            if (SelectedProject != null)
            {
                return RoomsArray[SelectedProject.RoomSelectedINDEX]?.SelectedRoom;
            }
            return RoomsArray[NoneProjectRoomSelectedINDEX]?.SelectedRoom;
        }
    }

    public static int GetSelectedRoomINDEX
    {
        get
        {
            if (SelectedProject != null)
            {
                return SelectedProject.RoomSelectedINDEX;
            }
            return NoneProjectRoomSelectedINDEX;
        }
        set 
        {
            if (SelectedProject != null)
            {
                SelectedProject.RoomSelectedINDEX = value;
            }
            else 
            {
                NoneProjectRoomSelectedINDEX = value;
            }      
        }
    }

    public static int NoneProjectRoomSelectedINDEX { get; set; } = 0;

    //=================
    //Projects:

    public static void TreeViewUpdateSelectedsClear()
    {
        foreach (var item in ProjectsDic.Values)
        {
            item.MyTreeView.FullSelectedClear();
        }
        NoneProjectTreeView.FullSelectedClear();

        PropGrid.ClearAllPropertiesSets(); //update propGrid content
    }

    public static TreeView SelectedTreeView { get {
            if (SelectedProject != null)
            {
                return SelectedProject.MyTreeView;
            }
            return NoneProjectTreeView;
        } }

    public static ProjectContainer SelectedProject { get; set; } = null;

    public static Dictionary<uint, ProjectContainer> ProjectsDic { get; private set; } = [];

    public static My_ESL_Container MyESL { get => My_ESL_Container.GetInstance(); } // so tem um pra tudo
    public static QuadCustom_Container MyQuadCustom { get => QuadCustom_Container.GetInstance(); } // so tem um pra tudo

    public static string FilePathESL = null; // so tem um pra tudo
    public static string FilePathQuadCustom = null; // so tem um pra tudo

    private static readonly TreeView NoneProjectTreeView;

    public static FileManagementMenu MyFileManagementMenu { get; private set; } = new FileManagementMenu();

    static SceneManager()
    {
        NoneProjectTreeView = new TreeView();
        NoneProjectTreeView.Root.Add(MyESL.NodeESL);
        NoneProjectTreeView.Root.Add(MyQuadCustom.NodeQuadCustom);

        RoomsArray = new RoomContainer[6]; // 6 é o limite de Room carregadas ao mesmo tempo
    }

}