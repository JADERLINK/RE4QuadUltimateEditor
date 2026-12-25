using Archives.Others;
using ImGuiNET;
using Microsoft.Win32.SafeHandles;
using System;
using System.IO;
using System.Runtime.InteropServices;

namespace GuiControl.Utility
{
    public static class ManageImguiINI
    {
        public static OpenTK.Mathematics.Vector2i InitSize { get; set; } = new OpenTK.Mathematics.Vector2i(900, 540);

        public static void Init() 
        {
            string[] imguiIniLines = null;
            try { imguiIniLines = File.ReadAllLines("imgui.ini"); } catch (Exception) { }

            LoadSizeFromImguiINI(imguiIniLines);
            LoadEditorStateFromImguiINI(imguiIniLines);
        }

        public static void InitToImGui()
        {
            unsafe { ImGui.GetIO().NativePtr->IniFilename = null; }
            string initImguiINI = null;
            try { initImguiINI = File.ReadAllText("imgui.ini"); } catch (Exception) { }
            if (initImguiINI != null) { ImGui.LoadIniSettingsFromMemory(initImguiINI); }
        }

        private static void LoadSizeFromImguiINI(string[] imguiIniLines)
        {
            if (imguiIniLines == null) { return; }

            bool inDockSpaceSection = false;
            foreach (var line in imguiIniLines)
            {
                if (line.Contains("[Window][DockSpaceHost]"))
                {
                    inDockSpaceSection = true;
                    continue;
                }
                else if (inDockSpaceSection && line.StartsWith('['))
                {
                    break;
                }
                else if (inDockSpaceSection && line.StartsWith("Size="))
                {
                    var parts = line.Substring(line.IndexOf('=') + 1).Split(',');
                    if (parts.Length >= 2
                        && int.TryParse(parts[0], out int w) && int.TryParse(parts[1], out int h)
                        && w >= 500 && h >= 400)
                    {
                        InitSize = new OpenTK.Mathematics.Vector2i(w, h);
                    }
                    break;
                }
            }
        }

        private static void LoadEditorStateFromImguiINI(string[] imguiIniLines) 
        {
            if (imguiIniLines == null) { return; }

            bool inMyCustomSection = false;
            foreach (var line in imguiIniLines)
            {
                if (line.Contains("[MyEditorState]"))
                {
                    inMyCustomSection = true;
                    continue;
                }
                else if (inMyCustomSection && line.StartsWith('['))
                {
                    break;
                }
                else if (inMyCustomSection && line.StartsWith('@'))
                {
                    var parts = line.Split('=');
                    if (parts.Length >= 2)
                    {
                        string key = parts[0];
                        bool value = true;
                        if (bool.TryParse(parts[1], out bool tempval)) { value = tempval; }

                        if (key == "@showConsole")
                        {
                            EditorState.showConsole = value;
                        }
                        else if (key == "@showFilesHeader")
                        {
                            EditorState.showFilesHeader = value;
                        }
                        else if (key == "@showHierarchy")
                        {
                            EditorState.showHierarchy = value;
                        }
                        else if (key == "@showInfos")
                        {
                            EditorState.showInfos = value;
                        }
                        else if (key == "@showInspector")
                        {
                            EditorState.showInspector = value;
                        }
                        else if (key == "@showSelectedNodes")
                        {
                            EditorState.showSelectedNodes = value;
                        }
                        else if (key == "@showMoveControl")
                        {
                            EditorState.showMoveControl = value;
                        }
                        else if (key == "@showRoomsAndProjects")
                        {
                            EditorState.showRoomsAndProjects = value;
                        }
                        else if (key == "@showViewport")
                        {
                            EditorState.showViewport = value;
                        }

                    }

                }
            }
        }


        //------------------

        public static void IfWantSaveIniSettings()
        {
            if (ImGui.GetIO().WantSaveIniSettings)
            {
                WriteNewImguiINI();
                ImGui.GetIO().WantSaveIniSettings = false;
            }
        }

        public static unsafe void WriteNewImguiINI()
        {
            uint out_ini_size = 0;
            byte* nativePtr = ImGuiNative.igSaveIniSettingsToMemory(&out_ini_size);

            if (nativePtr == null || out_ini_size == 0) { return; }

            ReadOnlySpan<byte> utf8Data = MemoryMarshal.CreateReadOnlySpan(in nativePtr[0], (int)out_ini_size);

            bool inDockSpaceSection = false;
            bool sizeReplaced = false;

            _Memory.Position = 0;
            _Utf8ToWrite.Clear();

            int currentLineStart = 0;
            ReadOnlySpan<byte> currentLine = utf8Data;

            while (true)
            {
                bool ignoreWrite = false;

                int currentLineLength = 0;

                int nextLine = currentLine.IndexOf((byte)0x0A);
                if (nextLine != -1)
                {
                    currentLineLength = nextLine;
                }
                else 
                {
                    currentLineLength = (int)out_ini_size - currentLineStart;
                }

                if (currentLine.StartsWith("[Window][DockSpaceHost]"u8))
                {
                    inDockSpaceSection = true;
                    _Memory.Write(currentLine.Slice(0, currentLineLength));
                    _Memory.Write("\n"u8);
                    ignoreWrite = true;
                }
                else if (inDockSpaceSection)
                {
                    if (currentLine.StartsWith("["u8))
                    {
                        inDockSpaceSection = false;
                    }
                    else if (!sizeReplaced && currentLine.StartsWith("Size="u8))
                    {
                        _Utf8ToWrite.Clear();
                        _Utf8ToWrite.WriteText("Size="u8);
                        _Utf8ToWrite.WriteDec(InitSize.X);
                        _Utf8ToWrite.WriteText(","u8);
                        _Utf8ToWrite.WriteDec(InitSize.Y);
                        _Utf8ToWrite.WriteText("\n"u8);
                        _Memory.Write(_Utf8ToWrite.GetUsedSpace());
                        sizeReplaced = true;
                        ignoreWrite = true;
                    }
                }

                if (ignoreWrite == false)
                {
                    _Memory.Write(currentLine.Slice(0, currentLineLength));
                    _Memory.Write("\n"u8);
                }

                //final
                currentLineStart = currentLine.IndexOf((byte)0x0A);
                if (currentLineStart == -1 || currentLine.Length <= 1) { break; }
                currentLineStart++;
                currentLine = currentLine.Slice(currentLineStart);
            }

            _Memory.Write("\n[MyEditorState]\n"u8);

            WriteBoolLine("@showConsole="u8, EditorState.showConsole);
            WriteBoolLine("@showFilesHeader="u8, EditorState.showFilesHeader);
            WriteBoolLine("@showHierarchy="u8, EditorState.showHierarchy);
            WriteBoolLine("@showInfos="u8, EditorState.showInfos);
            WriteBoolLine("@showInspector="u8, EditorState.showInspector);
            WriteBoolLine("@showSelectedNodes="u8, EditorState.showSelectedNodes);
            WriteBoolLine("@showMoveControl="u8, EditorState.showMoveControl);
            WriteBoolLine("@showRoomsAndProjects="u8, EditorState.showRoomsAndProjects);
            WriteBoolLine("@showViewport="u8, EditorState.showViewport);

            // -----------
            var len = (int)_Memory.Position;
            if (len <= 0) { return; }

            try
            {
                // 1. Abre o Handle nativo do arquivo sem criar objeto FileStream na Heap
                using SafeFileHandle fileHandle = File.OpenHandle(
                    "imgui.ini",
                    FileMode.Create,     // Equivale a sobrescrever/criar do zero
                    FileAccess.Write,
                    FileShare.None,
                    FileOptions.SequentialScan);

                // 2. Tenta extrair o buffer interno da MemoryStream sem copiar ou alocar novo array
                if (_Memory.TryGetBuffer(out ArraySegment<byte> segment))
                {
                    // Grava no disco diretamente a partir da região de memória ocupada
                    RandomAccess.Write(fileHandle, segment.AsSpan(0, len), fileOffset: 0);
                }
                else
                {
                    // Fallback caso GetBuffer não esteja visível: usa a API de Span nativa
                    RandomAccess.Write(fileHandle, _Memory.GetBuffer().AsSpan(0, len), fileOffset: 0);
                }

                // O File.OpenHandle com FileMode.Create já trunca o arquivo para 'len' automaticamente.
            }
            catch { }
        }

        private static readonly MemoryStream _Memory = new MemoryStream();
        private static readonly Utf8ToWrite _Utf8ToWrite = new Utf8ToWrite(512);

        private static void WriteBoolLine(ReadOnlySpan<byte> key, bool value)
        {
            _Memory.Write(key);
            _Memory.Write(value ? "True"u8 : "False"u8);
            _Memory.Write("\n"u8);
        }


    }
}
