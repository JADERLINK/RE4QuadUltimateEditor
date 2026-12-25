using Archives.AProject;
using Archives.Others;
using GuiControl.Utility;
using ImGuiNET;
using MainGui;
using NsTheRender;
using Re4QuadJSON;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;


namespace GuiControl.Controls.PopupPanel
{
    public class SelectRoomPopup
    {
        private static string lastMainSelectedJson = string.Empty;
        private static string lastRoomSelectedJson = string.Empty;
        private static ushort lastRoomSelectedHexID = 0x0000;

        private static bool _ShowSelectRoomPopup = false;

        public static bool ShowSelectRoomPopup
        {
            get => _ShowSelectRoomPopup;
            set
            {
                _ShowSelectRoomPopup = value;
                if (value == false)
                {
                    lock (CurrentInstanceLock)
                    {
                        CurrentInstance = null;
                    }
                       
                }
            }
        }

        private static SelectRoomPopup CurrentInstance = null;
        private static readonly Lock CurrentInstanceLock = new Lock();

        public static bool IsLoadingMode()
        {
            if (IsInInitPopup)
            {
                return true;
            }

            lock (CurrentInstanceLock)
            {
                return CurrentInstance?.LoadingMode ?? false;
            }
        }

        public static bool IsInInitPopup { get; private set; }

        public static void Draw()
        {
            if (ShowSelectRoomPopup)
            {
                bool isCurrentInstanceNotNull = false;

                lock (CurrentInstanceLock) 
                {
                    isCurrentInstanceNotNull = CurrentInstance != null;
                }

                if (isCurrentInstanceNotNull == false && IsInInitPopup == false)
                {
                    IsInInitPopup = true;

                    new Thread(() =>
                    {
                        var instance = new SelectRoomPopup();
                        lock (CurrentInstanceLock)
                        {
                            CurrentInstance = instance;
                            IsInInitPopup = false;
                        }
                    }).Start();
                }

                if (isCurrentInstanceNotNull)
                {
                    CurrentInstance.RenderSelectRoomPopup();
                }
            }
        }

        //------------------------

        private Dictionary<string, object> comboBoxMainDic;
        private string comboBoxMainDicSelectedJson = string.Empty;


        private Dictionary<string, object> comboBoxRoomDic;
        private string comboBoxRoomDicSelectedJson = string.Empty;
        private ushort comboBoxRoomDicSelectedHexID = 0x0000;


        private object comboBoxMainDicSelectedObject { get {comboBoxMainDic.TryGetValue(comboBoxMainDicSelectedJson, out var value); return value; } }
        private object comboBoxRoomDicSelectedObject { get { comboBoxRoomDic.TryGetValue(comboBoxRoomDicSelectedJson, out var value); return value; } }

        private SelectRoomPopup() 
        {
            comboBoxMainDic = [];
            comboBoxRoomDic = [];
            Init();
        }

        private void Init() 
        {
            comboBoxMainDic.Add(string.Empty, LangText.NoneRoom);

            var dic1 = LoadJsonFiles();
            foreach (var item in dic1)
            {
                comboBoxMainDic.Add(item.Key, item.Value);
            }

            // seleciona oque foi escolhido da ultima vez que foi aberto o SelectRoom
            comboBoxMainDicSelectedJson = lastMainSelectedJson;
            comboBoxRoomDicSelectedJson = lastRoomSelectedJson;
            comboBoxRoomDicSelectedHexID = lastRoomSelectedHexID;

            if (SceneManager.GetSelectedRoom != null)
            {
                //aqui deve selecionar o que ja esta carregado
                comboBoxMainDicSelectedJson = SceneManager.GetSelectedRoom.GetRoomListObj().JsonFileName;
                comboBoxRoomDicSelectedJson = SceneManager.GetSelectedRoom.GetRoomModel().JsonFileName;
                comboBoxRoomDicSelectedHexID = SceneManager.GetSelectedRoom.GetRoomModel().HexID;
            }

            //carrega a listagem do comboBoxRoomDic
            comboBoxMainList_SelectedIndexChanged();

            lastMainSelectedJson = comboBoxMainDicSelectedJson;
            lastRoomSelectedJson = comboBoxRoomDicSelectedJson;
            lastRoomSelectedHexID = comboBoxRoomDicSelectedHexID;
        }

        private static Dictionary<string, RoomInfo> LoadJsonFiles()
        {
            Dictionary<string, RoomInfo> roomInfoList = [];

            try
            {
                string myDirectory = Path.Combine(AppContext.BaseDirectory, Consts.RoomsDirectory);

                if (Directory.Exists(myDirectory))
                {
                    string[] RoomsLists = Directory.GetFiles(myDirectory, "*.json");

                    List<RoomListObj> roomListObjs = new List<RoomListObj>();
                    foreach (var json in RoomsLists)
                    {
                        try
                        {
                            var obj = RoomListObjFile.ParseFromFile(json);
                            if (obj != null)
                            {
                                roomListObjs.Add(obj);
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }

                    foreach (var item in roomListObjs)
                    {
                        string subDirectory = Path.Combine(AppContext.BaseDirectory, Consts.RoomsDirectory, item.Folder);

                        if (Directory.Exists(subDirectory))
                        {
                            string[] roomModelInfo = Directory.GetFiles(subDirectory, "*.json");

                            Dictionary<string, RoomModel> RoomModelDict = new Dictionary<string, RoomModel>();

                            foreach (var json in roomModelInfo)
                            {

                                try
                                {
                                    var roomModel = RoomModelFile.ParseFromFile(json);
                                    if (roomModel != null)
                                    {
                                        RoomModelDict.Add(roomModel.JsonFileName, roomModel);
                                    }
                                }
                                catch (Exception)
                                {
                                }

                            }

                            RoomModelDict = RoomModelDict.OrderBy(a => a.Key).ToDictionary(k => k.Key, v => v.Value);

                            roomInfoList.Add(item.JsonFileName, new RoomInfo(item, RoomModelDict));
                        }
                    }
                }
            }
            catch (Exception)
            {
            }

            return roomInfoList.OrderBy(a => a.Key).ToDictionary(k => k.Key, v => v.Value);
        }

        private void comboBoxMainList_SelectedIndexChanged()
        {
            comboBoxRoomDic.Clear();
            comboBoxRoomDic.Add(string.Empty, LangText.NoneRoom);

            if (comboBoxMainDic.TryGetValue(comboBoxMainDicSelectedJson, out var valueMain) && valueMain is RoomInfo r)
            {
                foreach (var item in r.RoomModelDict)
                {
                    comboBoxRoomDic.Add(item.Key, item.Value);
                }
            }
            else 
            {
                comboBoxMainDicSelectedJson = string.Empty;
            }

            // seleciona nova room
            var roomList = comboBoxRoomDic.Values.OfType<RoomModel>();
            var obj = roomList.Where(x => x.JsonFileName == comboBoxRoomDicSelectedJson || x.HexID == comboBoxRoomDicSelectedHexID).FirstOrDefault();
            if (obj != null)
            {
                comboBoxRoomDicSelectedJson = obj.JsonFileName;
                comboBoxRoomDicSelectedHexID = obj.HexID;
            }
            else
            {
                comboBoxRoomDicSelectedJson = string.Empty;
                comboBoxRoomDicSelectedHexID = 0x0000;
            }

        }

        private void RenderSelectRoomPopup()
        {
            TinyUtf16 refText = new TinyUtf16();

            void CANCEL()
            {
                ShowSelectRoomPopup = false;
                ImGui.CloseCurrentPopup();
            }

            var popupId = (refText + LangText.Popup_SelectRoom + "###SelectRoomPopup").Text;
            if (!ImGui.IsPopupOpen(popupId)) { ImGui.OpenPopup(popupId); }

            //center window
            SysVector2 center = ImGui.GetMainViewport().GetCenter();
            ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new SysVector2(0.5f, 0.5f));

            //size
            ImGui.SetNextWindowSize(new SysVector2(-1, -1), ImGuiCond.Always);

            bool IsOpen = true;

            ImGui.PushFont(UtilityFont.mainFontBold);
            bool IsPopupModalOpen = ImGui.BeginPopupModal(popupId, ref IsOpen, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.Modal);
            ImGui.PopFont();

            if (IsOpen == false && LoadingMode == false) { CANCEL(); }

            if (IsPopupModalOpen)
            {
                float width = UtilityFont.AverageFontWidth * 114;
                if (width > ImGui.GetWindowViewport().Size.X) { width = ImGui.GetWindowViewport().Size.X - 22; }

                ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetStyle().Colors[(int)ImGuiCol.FrameBg]);
              
                ImGui.BeginDisabled(LoadingMode);

                ImGui.TextWrapped(LangText.SelectRoom_Popup_SelectAList);

                if (!comboBoxMainDic.ContainsKey(comboBoxMainDicSelectedJson))
                {
                    comboBoxMainDicSelectedJson = string.Empty;
                }

                ImGui.SetNextItemWidth(width);
                if (ImGui.BeginCombo("##comboBoxMainList", comboBoxMainDic[comboBoxMainDicSelectedJson].ToString(), ImGuiComboFlags.HeightLarge))
                {
                    foreach (var item in comboBoxMainDic)
                    {
                        bool IsSelected = (comboBoxMainDicSelectedJson == item.Key);

                        // Renderiza cada item da lista
                        if (ImGui.Selectable(item.Value.ToString(), IsSelected))
                        {
                            comboBoxMainDicSelectedJson = item.Key;
                            comboBoxMainList_SelectedIndexChanged();
                        }

                        // Define o foco inicial no item selecionado quando abrir o combo
                        if (IsSelected)
                        {
                            ImGui.SetItemDefaultFocus();
                        }

                    }
            
                    ImGui.EndCombo(); // Sempre feche o BeginCombo
                }

                ImGui.TextWrapped(LangText.SelectRoom_Popup_SelectARoom);

                if (!comboBoxRoomDic.ContainsKey(comboBoxRoomDicSelectedJson))
                {
                    comboBoxRoomDicSelectedJson = string.Empty;
                    comboBoxRoomDicSelectedHexID = 0x0000;
                }

                ImGui.SetNextItemWidth(width);
                if (ImGui.BeginCombo("##comboBoxRoomList", comboBoxRoomDic[comboBoxRoomDicSelectedJson].ToString(), ImGuiComboFlags.HeightLarge))
                {
                    foreach (var item in comboBoxRoomDic)
                    {
                        bool IsSelected = (comboBoxRoomDicSelectedJson == item.Key);

                        // Renderiza cada item da lista
                        if (ImGui.Selectable(item.Value.ToString(), IsSelected))
                        {
                            comboBoxRoomDicSelectedJson = item.Key;
                            var r = item.Value as RoomModel;
                            comboBoxRoomDicSelectedHexID = r?.HexID ?? 0x0000;
                        }

                        // Define o foco inicial no item selecionado quando abrir o combo
                        if (IsSelected)
                        {
                            ImGui.SetItemDefaultFocus();
                        }
                    }
                    ImGui.EndCombo(); // Sempre feche o BeginCombo
                }

                ImGui.Spacing();

                ImGui.PushFont(UtilityFont.mainFontBold);

                ImGui.AlignTextToFramePadding();
                ImGui.Text(LangText.SelectRoom_Popup_Info);

                ImGui.SameLine();

                ImGui.SetCursorPosX(width - (UtilityFont.AverageFontWidth * 44f));

                if (ImGui.Button((refText + LangText.SelectRoom_Popup_Load + "###SelectRoomButtonLoad").Text, new SysVector2(UtilityFont.AverageFontWidth * 22f, 0)))
                {
                    OnClickOK();
                }

                ImGui.SameLine();

                if (ImGui.Button((refText + LangText.SelectRoom_Popup_Cancel + "###SelectRoomButtonCancel").Text, new SysVector2(UtilityFont.AverageFontWidth * 22f, 0))
                    || (ImGui.IsKeyPressed(ImGuiKey.Escape) && ImGui.IsKeyDown(ImGuiKey.LeftShift) == false))
                {
                    CANCEL();
                }

                ImGui.PopStyleColor();
                ImGui.PopFont();
                ImGui.EndDisabled();
                ImGui.EndPopup();
            }
      
        }

        private bool LoadingMode = false;

        private void OnClickOK() 
        {
            lastMainSelectedJson = comboBoxMainDicSelectedJson;
            lastRoomSelectedJson = comboBoxRoomDicSelectedJson;
            lastRoomSelectedHexID = comboBoxRoomDicSelectedHexID;

            LoadingMode = true;

            Action action = () =>
            {
                // remove a antiga
                if (SceneManager.GetSelectedRoom != null && SceneManager.GetSelectedRoomContainer != null)
                {
                    SceneManager.GetSelectedRoomContainer.SelectedRoom.ClearGL();
                    SceneManager.GetSelectedRoomContainer.SelectedRoom = null;
                    SceneManager.GetSelectedRoomContainer.RoomNameDisplay = null;
                    SceneManager.GetSelectedRoomContainer = null;
                    GC.Collect();
                }

                // cria uma nova
                if (comboBoxMainDicSelectedObject is RoomInfo r && comboBoxRoomDicSelectedObject is RoomModel rm)
                {
                    SceneManager.GetSelectedRoomContainer = new RoomContainer
                    {
                        SelectedRoom = new RoomSelectedObj(rm, r.RoomListObj)
                    };

                    string text = rm.Description;
                    if (text.Length > 100) { text = $"{text.Substring(0, 100)}..."; }

                    SceneManager.GetSelectedRoomContainer.RoomNameDisplay = $"{LangText.Menu_SelectedRoom}: {text}";

                    GC.Collect();
                }

                Utils.SetValueToEnemyFromDefinedRoom();
                Viewport3D.UpdateSceneGL();

                ShowSelectRoomPopup = false;
                ImGui.CloseCurrentPopup();
            };

            int jumpCount = 0;

            void act() 
            {
                if (jumpCount < 3)
                {
                    jumpCount++;
                    MainWindow.ProcessActions.Enqueue(act);
                    return;
                }

                MainWindow.ProcessActions.Enqueue(action);
            }

            MainWindow.ProcessActions.Enqueue(act);
        }

    }
}
