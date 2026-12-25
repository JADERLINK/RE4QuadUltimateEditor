using System;
using ImGuiNET;
using Re4QuadSRC;

namespace PropertyGrid.Drawers.Widget
{
    internal unsafe static class InsertMode
    {
        #region Custom field cursor (tipo hex)

        //vars para track do campo q o cursort ta ativo (overwrite/paste/replace)
        private static uint lastID;
        private static int lastFrame;
        private static int lastLen;
        private static int lastCursor;
        private static int lastSelectStart;
        private static int lastSelectEnd;
        private static bool lastFakeSelection;
        private static byte lastSelByte;

        //limite do paste e outros chars no input
        internal unsafe static void OnInsertEdit(ImGuiInputTextCallbackData* data, int maxLen){
            var io = ImGui.GetIO();
            bool undoRedo = io.KeyCtrl && (ImGui.IsKeyPressed(ImGuiKey.Z, true) || ImGui.IsKeyPressed(ImGuiKey.Y, true));

            if(!undoRedo){
                int selLen = lastSelectEnd - lastSelectStart;
                int inserted = data->BufTextLen - (lastLen - selLen);
                if(inserted > selLen){
                    int extra = inserted - selLen;
                    int avail = data->BufTextLen - data->CursorPos;
                    int del = extra < avail ? extra : avail;
                    if(del > 0)
                        ImGuiNative.ImGuiInputTextCallbackData_DeleteChars(data, data->CursorPos, del);
                }
            }

            if(maxLen > 0 && data->BufTextLen > maxLen)
                ImGuiNative.ImGuiInputTextCallbackData_DeleteChars(data, maxLen, data->BufTextLen - maxLen);
        }

        //auto select only one char in hex cursor position (simulação de input de editor hex tipo hxd e tal)
        internal unsafe static void CustomHexInput(ImGuiInputTextCallbackData* data, bool isHex = true, int maxLen = 0)
        {
            uint id = ImGui.GetItemID();
            int frame = ImGui.GetFrameCount();
            bool sameField = id == lastID && frame == lastFrame + 1;

            bool deleteFakeSelection = !ImGui.GetIO().KeyCtrl;

            //backsapce type (deleta antes ou depois do caret)
            if (!deleteFakeSelection && sameField && lastFakeSelection && ImGui.IsKeyPressed(ImGuiKey.Backspace, true) && data->BufTextLen == lastLen - 1){
                if(lastCursor > 0){
                    data->Buf[lastCursor - 1] = lastSelByte;
                    data->BufDirty = 1;
                    data->CursorPos = lastCursor - 1;
                }else if(data->BufTextLen + 1 < data->BufSize){
                    for(int i = data->BufTextLen + 1; i > 0; i--) data->Buf[i] = data->Buf[i - 1];
                    data->Buf[0] = lastSelByte;
                    data->BufTextLen++;
                    data->BufDirty = 1;
                    data->CursorPos = 0;
                }
            }else if(sameField && data->BufTextLen != lastLen)
                OnInsertEdit(data, maxLen);

            var io = ImGui.GetIO();
            bool ctrl = io.KeyCtrl;
            bool shift = io.KeyShift;
            bool leftPressed = ImGui.IsKeyPressed(ImGuiKey.LeftArrow, true);
            bool rightPressed = ImGui.IsKeyPressed(ImGuiKey.RightArrow, true);

            if(sameField && ctrl && !shift){
                //cntrl+seta pula 2 chars no hex (imitei o hxd só q invertido, ve se serve, eu raramente uso kk)
                if(leftPressed){
                    data->CursorPos = isHex ? Math.Max(0, lastCursor - 2) : lastCursor;
                    data->SelectionStart = data->SelectionEnd = data->CursorPos;
                }else if(rightPressed){
                    data->CursorPos = isHex ? Math.Min(data->BufTextLen, lastCursor + 2) : lastCursor;
                    data->SelectionStart = data->SelectionEnd = data->CursorPos;
                }
            }else if(sameField && lastFakeSelection && shift && leftPressed && lastCursor > 0){
                //shift+seta saindo do cursor virt seleciona o char anterior
                data->SelectionStart = lastCursor;
                data->SelectionEnd = lastCursor - 1;
                data->CursorPos = data->SelectionEnd;
            }else if(!ctrl && !shift && leftPressed){
                //left arrow fix (evita dar lock do cursor na selecao)
                if((!sameField || lastFakeSelection) && data->CursorPos > 0)
                    data->CursorPos--;
            }

            int curSelLen = Math.Abs(data->SelectionEnd - data->SelectionStart);
            bool fakeUnchanged = lastFakeSelection && data->SelectionStart == lastSelectStart && data->SelectionEnd == lastSelectEnd;
            bool userSelecting = curSelLen > 1
                || (curSelLen == 1 && !fakeUnchanged && (shift || ImGui.IsMouseDragging(ImGuiMouseButton.Left, 1.0f) || (ctrl && ImGui.IsKeyDown(ImGuiKey.A))));

            if(userSelecting){
                lastFakeSelection = false;
            }else if(data->BufTextLen > 0 && data->CursorPos < data->BufTextLen){
                //select single char
                data->SelectionStart = data->CursorPos;
                data->SelectionEnd = data->CursorPos + 1;
                lastFakeSelection = true;
                lastSelByte = data->Buf[data->CursorPos];
            }else{
                //fim do buffer ou nullk (insere chars até o limite so)
                if(data->CursorPos > data->BufTextLen)
                    data->CursorPos = data->BufTextLen;
                data->SelectionStart = data->CursorPos;
                data->SelectionEnd = data->CursorPos;
                lastFakeSelection = false;
            }

            lastID = id;
            lastFrame = frame;
            lastLen = data->BufTextLen;
            lastCursor = data->CursorPos;
            lastSelectStart = Math.Min(data->SelectionStart, data->SelectionEnd);
            lastSelectEnd = Math.Max(data->SelectionStart, data->SelectionEnd);
        }

        //fulter unsigned int (0-9)
        internal unsafe static int FilterWidgetInputUnsigned(ImGuiInputTextCallbackData* data)
        {
            ushort c = data->EventChar;
            if (c >= '0' && c <= '9')
            { //num
                return 0;
            }
            return 1;
        }

        //filter signed int (0-9, -)
        internal unsafe static int FilterWidgetInputSigned(ImGuiInputTextCallbackData* data)
        {
            ushort c = data->EventChar;
            if (c >= '0' && c <= '9')
            { //num
                return 0;
            }
            if (c == '-')
            { //minus only at start
                if (data->CursorPos == 0)
                {
                    if (data->BufTextLen > 0 && data->Buf[0] == (byte)'-')
                    {
                        if (data->SelectionStart == 0 && data->SelectionEnd > 0)
                        {
                            return 0;
                        }
                        return 1;
                    }
                    return 0;
                }
                return 1;
            }
            return 1;
        }

        //filter float/decimal (0-9, . , -)
        internal unsafe static int FilterWidgetInputFloat(ImGuiInputTextCallbackData* data)
        {
            ushort c = data->EventChar;
            if (c == ',')
            { //convert coma to dot
                c = (ushort)'.';
                data->EventChar = c;
            }
            if (c >= '0' && c <= '9')
            { //num
                return 0;
            }
            if (c == '-')
            { //minus only at start
                if (data->CursorPos == 0)
                {
                    if (data->BufTextLen > 0 && data->Buf[0] == (byte)'-')
                    {
                        if (data->SelectionStart == 0 && data->SelectionEnd > 0)
                        {
                            return 0;
                        }
                        return 1;
                    }
                    return 0;
                }
                return 1;
            }
            if (c == '.')
            { //dot once
                for (int i = 0; i < data->BufTextLen; i++)
                {
                    if (data->Buf[i] == (byte)'.')
                    {
                        if (i >= data->SelectionStart && i < data->SelectionEnd)
                        {
                            continue;
                        }
                        return 1;
                    }
                }
                return 0;
            }
            return 1;
        }

        //imgui callbacks
        internal unsafe static int callbackText(ImGuiInputTextCallbackData* data)
        {
            if (Globals.InsertInWidgetTextDec){
                if (data->EventFlag == ImGuiInputTextFlags.CallbackAlways)
                    CustomHexInput(data, false, 0);
            }
            return 0;
        }

        internal unsafe static int callbackHex(ImGuiInputTextCallbackData* data)
        {
            if (Globals.InsertInWidgetHexNum){
                if (data->EventFlag == ImGuiInputTextFlags.CallbackAlways)
                    CustomHexInput(data, true, (int)(nint)data->UserData);
            }
            return 0;
        }

        internal unsafe static int callbackUnsignedInt(ImGuiInputTextCallbackData* data)
        {
            if (data->EventFlag == ImGuiInputTextFlags.CallbackCharFilter)
                return FilterWidgetInputUnsigned(data);
            if (Globals.InsertInWidgetTextDec){
                if (data->EventFlag == ImGuiInputTextFlags.CallbackAlways)
                    CustomHexInput(data, false, 0);
            }
            return 0;
        }
        internal unsafe static int callbackSignedInt(ImGuiInputTextCallbackData* data)
        {
            if (data->EventFlag == ImGuiInputTextFlags.CallbackCharFilter)
                return FilterWidgetInputSigned(data);
            if (Globals.InsertInWidgetTextDec){
                if (data->EventFlag == ImGuiInputTextFlags.CallbackAlways)
                    CustomHexInput(data, false, 0);
            }
            return 0;
        }
        internal unsafe static int callbackFloat(ImGuiInputTextCallbackData* data)
        {
            if (data->EventFlag == ImGuiInputTextFlags.CallbackCharFilter)
                return FilterWidgetInputFloat(data);
            if (Globals.InsertInWidgetTextDec) {
                if (data->EventFlag == ImGuiInputTextFlags.CallbackAlways)
                    CustomHexInput(data, false, 0);
            }
            return 0;
        }

        internal static readonly ImGuiInputTextCallback callbackTextDelegate = callbackText;
        internal static readonly ImGuiInputTextCallback callbackHexDelegate = callbackHex;
        internal static readonly ImGuiInputTextCallback callbackUnsignedIntDelegate = callbackUnsignedInt;
        internal static readonly ImGuiInputTextCallback callbackSignedIntDelegate = callbackSignedInt;
        internal static readonly ImGuiInputTextCallback callbackFloatDelegate = callbackFloat;

        #endregion
    }
}
