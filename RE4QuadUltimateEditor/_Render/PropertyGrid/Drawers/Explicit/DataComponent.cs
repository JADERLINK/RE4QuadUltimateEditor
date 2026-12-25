using AProperty.ManageProp;
using Archives.Others;
using GuiControl;
using GuiControl.Controls;
using GuiControl.Utility;
using ImGuiNET;
using PropertyGrid.Drawers.MultiSelect;
using System;
using System.Collections.Generic;

namespace PropertyGrid.Drawers.Explicit
{
    public delegate bool ImGuiDrawFunc<TValue>(ref TValue value);
    public delegate bool ImGuiDrawFuncWithList<TValue, TList>(ReadOnlySpan<char> label, ref TValue value, TList list);
    public delegate bool ImGuiDrawFuncLongArrayHex(byte[] value, int realLength);

    public class DataComponent
    {
        public Action<Utf8ToWrite> DefineTitle { get; init; } = null;
        public List<IProperty> Property { get; private set; } = [];
        public MultiSelectionContainer MultiSelection { get; private set; } = new();
    }

    public interface IProperty
    {
        void Draw();
    }

    public interface IPropWithChildren : IProperty 
    {
        List<IProperty> Children { get; init; }
    }

    public interface ICustomList<TKey> 
    {
        IDictionary<TKey, string> Dic { get; }
        string DefaultValue { get; }
    }

    #region Utils

    public static class DrawUtils
    {
        public const string ButtonThreeDotsText = "...";
        public static float ButtonThreeDotsTextWidth { get; private set; } = 0;

        public static void InitCalcButtonThreeDotsTextWidth()
        {
            ButtonThreeDotsTextWidth = ImGui.CalcTextSize(ButtonThreeDotsText).X + 4;
        }

        //---------------

        public const int IndentConst = 7;

        public static uint PropCounter = 0;

        public static void DrawLine()
        {
            var drawList = ImGui.GetWindowDrawList();

            var cursorPos = ImGui.GetCursorScreenPos();
            var contentRegion = ImGui.GetContentRegionAvail();

            drawList.AddLine(new SysVector2(cursorPos.X - 100, cursorPos.Y), new SysVector2(contentRegion.X + 1000, cursorPos.Y), MyStyle.UCustomBorderColor);
            ImGui.Dummy(new SysVector2(contentRegion.X, 1));
        }

        public static void DrawLineUp()
        {
            var drawList = ImGui.GetWindowDrawList();

            var cursorPos = ImGui.GetCursorScreenPos();
            var contentRegion = ImGui.GetContentRegionAvail();

            drawList.AddLine(new SysVector2(cursorPos.X - 100, cursorPos.Y), new SysVector2(contentRegion.X + 1000, cursorPos.Y), MyStyle.UCustomBorderColor);
        }

        public static void DrawLineDown()
        {
            var drawList = ImGui.GetWindowDrawList();

            var cursorPos = ImGui.GetCursorScreenPos();
            var contentRegion = ImGui.GetContentRegionAvail();

            drawList.AddLine(new SysVector2(cursorPos.X - 100, cursorPos.Y - 1), new SysVector2(contentRegion.X + 1000, cursorPos.Y - 1), MyStyle.UCustomBorderColor);
        }

        public static void DrawQuadBoxToButton()
        {
            var min = ImGui.GetItemRectMin();
            var max = ImGui.GetItemRectMax();
            var drawList = ImGui.GetWindowDrawList();
            drawList.AddRect(min, max, MyStyle.UCustomBorderColor);
        }

        public static void DrawQuadBoxHalf(uint color)
        {
            var min = ImGui.GetItemRectMin();
            var max = ImGui.GetItemRectMax();
            var drawList = ImGui.GetWindowDrawList();
            drawList.AddRect(new SysVector2(max.X - InspectorPanel.SharedColumnWidth + 1, min.Y), max, color);
        }

        public static void DrawItemBackGround(uint backColor) 
        {
            var drawList = ImGui.GetWindowDrawList();
            var cursorScreenPos = ImGui.GetCursorScreenPos();
            float endX = ImGui.GetContentRegionAvail().X - (ImGui.GetFontSize() + ImGui.GetStyle().ItemInnerSpacing.X);
            float endY = cursorScreenPos.Y + ImGui.GetTextLineHeight() + (ImGui.GetStyle().ItemSpacing.Y * 2) + 4;
            drawList.AddRectFilled(new SysVector2(cursorScreenPos.X + 2, cursorScreenPos.Y), new SysVector2(endX, endY), backColor);
        }
    }

    public class CustomDrawLine
    {
        public CustomDrawLine() { }

        private SysVector2 CP1 = new(0, 0);
        private SysVector2 CP2 = new(0, 0);

        public void LineUp()
        {
            CP1 = ImGui.GetCursorScreenPos();
        }

        public void LineDown()
        {
            CP2 = ImGui.GetCursorScreenPos();
        }

        public void DrawLines()
        {
            ImDrawListPtr drawList = ImGui.GetWindowDrawList();
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X, CP1.Y), new SysVector2(ImGui.GetWindowPos().X + ImGui.GetWindowSize().X, CP1.Y), MyStyle.UCustomBorderColor);
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X, CP2.Y - 1), new SysVector2(ImGui.GetWindowPos().X + ImGui.GetWindowSize().X, CP2.Y - 1), MyStyle.UCustomBorderColor);
        }

        public void DrawHalfLines(float LimitX)
        {
            ImDrawListPtr drawList = ImGui.GetWindowDrawList();
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X, CP1.Y), new SysVector2(ImGui.GetWindowPos().X + LimitX, CP1.Y), MyStyle.UCustomBorderColor);
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X, CP2.Y - 1), new SysVector2(ImGui.GetWindowPos().X + LimitX, CP2.Y - 1), MyStyle.UCustomBorderColor);
        }

        public void DrawSides()
        {
            ImDrawListPtr drawList = ImGui.GetWindowDrawList();

            //direita
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X, CP1.Y -1), new SysVector2(ImGui.GetWindowPos().X, CP2.Y -1), MyStyle.UCustomBorderColor);
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X + 1, CP1.Y -1), new SysVector2(ImGui.GetWindowPos().X + 1, CP2.Y -1), MyStyle.UCustomBorderColor);

            //esquerda
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X + ImGui.GetWindowSize().X + ExplicitDrawer.ExtraScroolPosX, CP1.Y -1), new SysVector2(ImGui.GetWindowPos().X + ImGui.GetWindowSize().X + ExplicitDrawer.ExtraScroolPosX, CP2.Y -1), MyStyle.UCustomBorderColor);
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X + ImGui.GetWindowSize().X - 1 + ExplicitDrawer.ExtraScroolPosX, CP1.Y -1), new SysVector2(ImGui.GetWindowPos().X + ImGui.GetWindowSize().X - 1 + ExplicitDrawer.ExtraScroolPosX, CP2.Y -1), MyStyle.UCustomBorderColor);
        }

        public void DrawToTreeNodeExWithValueProperty(float LimitX)
        {
            ImDrawListPtr drawList = ImGui.GetWindowDrawList();
            
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X, CP1.Y -1), new SysVector2(ImGui.GetWindowPos().X, CP2.Y -1), MyStyle.UCustomBorderColor);
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X + 1, CP1.Y -1), new SysVector2(ImGui.GetWindowPos().X + 1, CP2.Y -1), MyStyle.UCustomBorderColor);
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X + ImGui.GetWindowSize().X + ExplicitDrawer.ExtraScroolPosX, CP1.Y -1), new SysVector2(ImGui.GetWindowPos().X + ImGui.GetWindowSize().X + ExplicitDrawer.ExtraScroolPosX, CP2.Y -1), MyStyle.UCustomBorderColor);
            
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X, CP1.Y), new SysVector2(ImGui.GetWindowPos().X + LimitX, CP1.Y), MyStyle.UCustomBorderColor);
            drawList.AddLine(new SysVector2(ImGui.GetWindowPos().X, CP2.Y -1), new SysVector2(ImGui.GetWindowPos().X + LimitX, CP2.Y -1), MyStyle.UCustomBorderColor);
        }
    }

    #endregion

    #region explicit exclusive "attributes"

    public class ExplicitTextUtf8 : IProperty
    {
        private readonly Action<Utf8ToWrite> label;
        private readonly Action descriptionTooltip;
        private readonly Func<bool> isBold;
        private readonly Func<bool> isVisible;
        private readonly int indentText;
        private readonly Utf8ToWrite _text;

        public ExplicitTextUtf8(Action<Utf8ToWrite> label, Action descriptionTooltip = null, Func<bool> isBold = null, Func<bool> isVisible = null, int indentText = 0, Utf8ToWrite buffer = null)
        {
            _text = buffer ?? new Utf8ToWrite(256);
            Action<Utf8ToWrite> alabel = (Utf8ToWrite text) => { text.Clear(); text.WriteText("ERROR NO TEXT SETED"u8); };
            this.label = label ?? alabel;
            this.descriptionTooltip = descriptionTooltip;
            this.isBold = isBold ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;
        }
        public unsafe void Draw()
        {
            if (isVisible())
            {
                DrawUtils.DrawLineUp();
                ImGui.SetCursorPosX(ImGui.GetCursorPos().X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();
                if (isBold()) { ImGui.PushFont(UtilityFont.mainFontBold); }
                _text.Clear();
                label(_text);
                ImGuiNative.igTextUnformatted(_text.GetPtr(), _text.GetEndPtr());
                if (isBold()) { ImGui.PopFont(); }
                descriptionTooltip?.Invoke();
                DrawUtils.DrawLineDown();
            }
        }
    }

    public class ExplicitText : IProperty
    {
        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;
        private readonly Func<bool> isBold;
        private readonly Func<bool> isVisible;
        private readonly int indentText;

        public ExplicitText(Func<ReadOnlySpan<char>> label, Action descriptionTooltip = null, Func<bool> isBold = null, Func<bool> isVisible = null, int indentText = 0)
        {
            this.label = label ?? (() => { return "ERROR NO TEXT SETED"; });
            this.descriptionTooltip = descriptionTooltip;
            this.isBold = isBold ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;
        }
        public void Draw()
        {
            if (isVisible())
            {
                DrawUtils.DrawLineUp();
                ImGui.SetCursorPosX(ImGui.GetCursorPos().X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();
                if (isBold()) { ImGui.PushFont(UtilityFont.mainFontBold); }
                ImGui.Text(label());
                if (isBold()) { ImGui.PopFont(); }
                descriptionTooltip?.Invoke();
                DrawUtils.DrawLineDown();
            }
        }
    }

    public class ExplicitTextDisabled : IProperty
    {
        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;
        private readonly Func<bool> isBold;
        private readonly Func<bool> isVisible;
        private readonly int indentText;

        public ExplicitTextDisabled(Func<ReadOnlySpan<char>> label, Action descriptionTooltip = null, Func<bool> isBold = null, Func<bool> isVisible = null, int indentText = 0)
        {
            this.label = label ?? (() => { return "ERROR NO TEXT SETED"; });
            this.descriptionTooltip = descriptionTooltip;
            this.isBold = isBold ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;
        }
        public void Draw()
        {
            if (isVisible())
            {
                DrawUtils.DrawLineUp();
                ImGui.SetCursorPosX(ImGui.GetCursorPos().X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();
                if (isBold()) { ImGui.PushFont(UtilityFont.mainFontBold); }
                ImGui.TextDisabled(label());
                if (isBold()) { ImGui.PopFont(); }
                descriptionTooltip?.Invoke();
                DrawUtils.DrawLineDown();
            }
        }
    }

    public class ExplicitTextColored : IProperty
    {
        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;
        private readonly Func<bool> isBold;
        private readonly Func<bool> isVisible;
        private readonly Func<SysVector4> color;
        private readonly int indentText;

        public ExplicitTextColored(Func<ReadOnlySpan<char>> label, Func<SysVector4> color, Action descriptionTooltip = null, Func<bool> isBold = null, Func<bool> isVisible = null, int indentText = 0)
        {
            this.label = label ?? (() => { return "ERROR NO TEXT SETED"; });
            this.descriptionTooltip = descriptionTooltip;
            this.isBold = isBold ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.color = color ?? (() => { return new SysVector4(0, 0, 0, 1); });
            this.indentText = indentText;
        }
        public void Draw()
        {
            if (isVisible())
            {
                DrawUtils.DrawLineUp();
                ImGui.SetCursorPosX(ImGui.GetCursorPos().X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();
                if (isBold()) { ImGui.PushFont(UtilityFont.mainFontBold); }
                ImGui.TextColored(color(), label());
                if (isBold()) { ImGui.PopFont(); }
                descriptionTooltip?.Invoke();
                DrawUtils.DrawLineDown();
            }
        }
    }

    public class ExplicitCollapsingHeader : IProperty, IPropWithChildren
    {
        private readonly int _ID;

        public List<IProperty> Children { get; init; } = [];

        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Func<bool> isVisible;
        private readonly Func<bool> isDisabled;
        private readonly bool isBold;
        private readonly bool defaultOpen;

        private readonly CustomDrawLine customDraw;

        public ExplicitCollapsingHeader(Func<ReadOnlySpan<char>> label, Func<bool> isVisible = null, Func<bool> isDisabled = null, bool isBold = true, bool defaultOpen = true)
        {
            this.label = label ?? (() => { return "ERROR NO LABEL SETED"; });
            this.isDisabled = isDisabled ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.isBold = isBold;
            this.defaultOpen = defaultOpen;
          
            customDraw = new CustomDrawLine();

            unchecked { _ID = (int)DrawUtils.PropCounter; DrawUtils.PropCounter++; }
        }

        public void Draw()
        {
            if (isVisible())
            {
                if (isDisabled()) { ImGui.BeginDisabled(); } 

                var flags = ImGuiTreeNodeFlags.Framed | ImGuiTreeNodeFlags.FramePadding | ImGuiTreeNodeFlags.AllowOverlap;
                if (defaultOpen) { flags |= ImGuiTreeNodeFlags.DefaultOpen; }

                customDraw.LineUp();

                if (isBold) { ImGui.PushFont(UtilityFont.mainFontBold); }
                ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 0f);
                ImGui.PushID(_ID);
                bool opened = ImGui.CollapsingHeader(label(), flags);
                ImGui.PopID();
                ImGui.PopStyleVar();
                if (isBold) { ImGui.PopFont(); }

                customDraw.LineDown();
                customDraw.DrawLines();
                customDraw.DrawSides();

                if (opened)
                {
                    foreach (var child in Children)
                    {
                        child.Draw();
                    }
                }

                if (isDisabled()) { ImGui.EndDisabled(); }
            }
        }
    }

    public class ExplicitTreeNodeEx : IProperty, IPropWithChildren
    {
        private readonly int _ID;
        public List<IProperty> Children { get; init; } = [];

        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;

        private readonly Func<bool> isVisible;
        private readonly Func<bool> isDisabled;
       
        //flags
        private readonly bool defaultOpen;
        private readonly int indentText;
        private readonly bool isBold;

        private readonly CustomDrawLine customDraw;

        public ExplicitTreeNodeEx(Func<ReadOnlySpan<char>> label, Action descriptionTooltip = null, Func<bool> isVisible = null, Func<bool> isDisabled = null, bool isBold = false, bool defaultOpen = true, int indentText = 0)
        {
            this.label = label ?? (() => { return "ERROR NO LABEL SETED"; });
            this.descriptionTooltip = descriptionTooltip;
            this.isDisabled = isDisabled ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.isBold = isBold;
            this.defaultOpen = defaultOpen;
            this.indentText = indentText;

            customDraw = new CustomDrawLine();

            unchecked { _ID = (int)DrawUtils.PropCounter; DrawUtils.PropCounter++; }
        }

        public void Draw()
        {
            if (isVisible())
            {
                if (isDisabled()) { ImGui.BeginDisabled(); }

                var flags = ImGuiTreeNodeFlags.FramePadding | ImGuiTreeNodeFlags.AllowOverlap | ImGuiTreeNodeFlags.SpanFullWidth;
                if (defaultOpen) { flags |= ImGuiTreeNodeFlags.DefaultOpen; }

                ImGui.PushStyleVar(ImGuiStyleVar.IndentSpacing, 0);

                customDraw.LineUp();

                ImGui.SetCursorPosX(ImGui.GetCursorPos().X + indentText);
                ImGui.PushID(_ID);
                if (isBold) { ImGui.PushFont(UtilityFont.mainFontBold); }
                bool opened = ImGui.TreeNodeEx(label(), flags);
                if (isBold) { ImGui.PopFont(); }
                descriptionTooltip?.Invoke();
                ImGui.PopID();

                customDraw.LineDown();
                customDraw.DrawLines();
                customDraw.DrawSides();

                if (opened)
                {
                    foreach (var child in Children)
                    {
                        child.Draw();
                    }
                    ImGui.TreePop();
                }

                ImGui.PopStyleVar();

                if (isDisabled()) { ImGui.EndDisabled(); }
            }
        }
    }

    public class ExplicitButtonOnly : IProperty
    {
        private readonly int _ID;

        private readonly Func<ReadOnlySpan<char>> buttonText;
        private readonly Func<bool> isVisible;
        private readonly Func<bool> isDisabled;
        private readonly Action onClick;

        public ExplicitButtonOnly(Func<ReadOnlySpan<char>> buttonText, Action onClick, Func<bool> isVisible = null, Func<bool> isDisabled = null)
        {
            this.buttonText = buttonText ?? (() => { return "ERROR NO BUTTON TEXT SETED"; });
            this.onClick = onClick ?? (() => { ConsoleLog.Add("BUTTON UNSETED ONCLICK"); });
            this.isDisabled = isDisabled ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;

            unchecked { _ID = (int)DrawUtils.PropCounter; DrawUtils.PropCounter++; }
        }

        public void Draw()
        {
            if (isVisible())
            {
                if (isDisabled()) { ImGui.BeginDisabled(); }

                ImGui.SetCursorPosX(ImGui.GetCursorPos().X + 1);
         
                ImGui.PushID(_ID);
                ImGui.PushItemWidth(-1);
                bool clicked = ImGui.Button(buttonText(), new SysVector2(-1, 0));
                ImGui.PopItemWidth();
                ImGui.PopID();

                if (clicked) { onClick?.Invoke(); }
             
                if (isDisabled()) { ImGui.EndDisabled(); }

                DrawUtils.DrawQuadBoxToButton();
            }
        }
    }

    public class ExplicitButtonWithLabel : IProperty
    {
        private readonly int _ID;

        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Func<ReadOnlySpan<char>> buttonText;
        private readonly Func<bool> isVisible;
        private readonly Func<bool> isDisabled;
        private readonly Action onClick;
        private readonly int indentText;

        public ExplicitButtonWithLabel(Func<ReadOnlySpan<char>> label, Func<ReadOnlySpan<char>> buttonText, Action onClick, Func<bool> isVisible = null, Func<bool> isDisabled = null, int indentText = 0)
        {
            this.label = label ?? (() => { return "ERROR NO LABEL SETED"; });
            this.buttonText = buttonText ?? (() => { return "ERROR NO BUTTON TEXT SETED"; });
            this.onClick = onClick ?? (() => { ConsoleLog.Add("BUTTON UNSETED ONCLICK"); });
            this.isDisabled = isDisabled ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;

            unchecked { _ID = (int)DrawUtils.PropCounter; DrawUtils.PropCounter++; }
        }

        public void Draw()
        {
            if (isVisible())
            {
                if (isDisabled()) { ImGui.BeginDisabled(); }

                var pos = ImGui.GetCursorPos();

                DrawUtils.DrawLineUp();

                ImGui.SetCursorPosX(pos.X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();
                ImGui.Text(label());

                float X = ImGui.GetContentRegionAvail().X - InspectorPanel.SharedColumnWidth;
                if (X < 0) { X = 0; }
                ImGui.SetCursorPos(new SysVector2(X, pos.Y));
               
                ImGui.PushID(_ID);
                ImGui.PushItemWidth(-1);
                bool clicked = ImGui.Button(buttonText(), new SysVector2(-1, 0));
                ImGui.PopItemWidth();
                ImGui.PopID();

                if (clicked) { onClick?.Invoke(); }
       
                DrawUtils.DrawLineDown();

                if (isDisabled()) { ImGui.EndDisabled(); }

                DrawUtils.DrawQuadBoxHalf(MyStyle.UCustomBorderColor);
            }
        }
    }

    public class ExplicitTreeNodeExWithValueProperty<TValue> : IProperty, IPropWithChildren
    {
        private readonly int _ID;

        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;

        private readonly Func<TValue> getter;
        private readonly Action<TValue> setter;

        private readonly ImGuiDrawFunc<TValue> drawFunc;

        private readonly Func<bool> isVisible;
        private readonly Func<bool> isReadOnly;

        public List<IProperty> Children { get; init; } = [];

        //flags
        private readonly bool defaultOpen;
        private readonly int indentText;

        private readonly CustomDrawLine customDraw;
        private bool isFocused = false;

        public ExplicitTreeNodeExWithValueProperty(Func<ReadOnlySpan<char>> label, Func<TValue> getter, Action<TValue> setter, ImGuiDrawFunc<TValue> drawFunc, 
            Action descriptionTooltip = null, Func<bool> isReadOnly = null, Func<bool> isVisible = null, bool defaultOpen = true, int indentText = 0)
        {
            this.label = label;
            this.descriptionTooltip = descriptionTooltip;
            this.defaultOpen = defaultOpen;
            this.indentText = indentText;
            this.getter = getter;
            this.setter = setter;
            this.drawFunc = drawFunc;
            this.isReadOnly = isReadOnly ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;

            customDraw = new CustomDrawLine();

            unchecked { _ID = (int)DrawUtils.PropCounter; DrawUtils.PropCounter++; }
        }

        public void Draw()
        {
            if (isVisible())
            {
                TValue value = getter();

                if (isReadOnly()) { ImGui.BeginDisabled(); }

                var pos = ImGui.GetCursorPos();

                var flags = ImGuiTreeNodeFlags.FramePadding | ImGuiTreeNodeFlags.AllowOverlap | ImGuiTreeNodeFlags.SpanFullWidth;
                if (defaultOpen) { flags |= ImGuiTreeNodeFlags.DefaultOpen; }

                ImGui.PushStyleVar(ImGuiStyleVar.IndentSpacing, 0);

                customDraw.LineUp();
               
                ImGui.SetCursorPosX(pos.X + indentText);
                ImGui.PushID(_ID);

                if (isFocused) { ImGui.PushFont(UtilityFont.mainFontBold); }
                bool opened = ImGui.TreeNodeEx(label(), flags);
                if (isFocused) { ImGui.PopFont(); }

                descriptionTooltip?.Invoke();
                ImGui.PopID();

                float X = ImGui.GetContentRegionAvail().X - InspectorPanel.SharedColumnWidth;
                if (X < 0) { X = 0; }
                ImGui.SetCursorPos(new SysVector2(X, pos.Y));
               
                if (isFocused) { ImGui.PushStyleColor(ImGuiCol.Border, MyStyle.SelectedBorderColor); }

                ImGui.PushItemWidth(-1);
                ImGui.PushID(_ID);
                if (drawFunc(ref value)) { setter(value); }  //use unique ID
                ImGui.PopID();
                ImGui.PopItemWidth();

                if (isFocused) { ImGui.PopStyleColor(); }
                isFocused = ImGui.IsItemFocused();

                customDraw.LineDown();
                customDraw.DrawToTreeNodeExWithValueProperty(X);

                if (opened)
                {
                    foreach (var child in Children)
                    {
                        child.Draw();
                    }
                    ImGui.TreePop();
                }

                ImGui.PopStyleVar();

                if (isReadOnly()) { ImGui.EndDisabled(); }
            }
        }
    }

    public class ValueProperty<TValue> : IProperty
    {
        private readonly int _ID;

        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;

        private readonly Func<TValue> getter;
        private readonly Action<TValue> setter;

        private readonly ImGuiDrawFunc<TValue> drawFunc;

        private readonly Func<bool> isVisible;
        private readonly Func<bool> isReadOnly;
        private readonly int indentText;

        private readonly CustomDrawLine customDraw;
        private bool isFocused = false;
        private bool invisibleButtonFocused = false;

        public ValueProperty(Func<ReadOnlySpan<char>> label, Func<TValue> getter, Action<TValue> setter, ImGuiDrawFunc<TValue> drawFunc, 
            Action descriptionTooltip = null, Func<bool> isReadOnly = null, Func<bool> isVisible = null, int indentText = 0)
        {
            this.label = label;
            this.descriptionTooltip = descriptionTooltip;
            this.getter = getter;
            this.setter = setter;
            this.drawFunc = drawFunc;
            this.isReadOnly = isReadOnly ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;

            customDraw = new CustomDrawLine();

            unchecked { _ID = (int)DrawUtils.PropCounter; DrawUtils.PropCounter++; }
        }

        public void Draw()
        {
            if (isVisible())
            {
                TValue value = getter();

                if (isReadOnly()) { ImGui.BeginDisabled(); }

                var pos = ImGui.GetCursorPos();

                customDraw.LineUp();
             
                ImGui.SetCursorPosX(pos.X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();

                if (isFocused) { ImGui.PushFont(UtilityFont.mainFontBold); }
                ImGui.Text(label());
                if (isFocused) { ImGui.PopFont(); }

                descriptionTooltip?.Invoke();

                float X = ImGui.GetContentRegionAvail().X - InspectorPanel.SharedColumnWidth;
                if (X < 0) { X = 0; }
                ImGui.SetCursorPos(new SysVector2(X, pos.Y));
              
                if (isFocused) {ImGui.PushStyleColor(ImGuiCol.Border, MyStyle.SelectedBorderColor); }

                if (invisibleButtonFocused)
                {
                    ImGui.SetKeyboardFocusHere();
                    invisibleButtonFocused = false;
                }

                ImGui.PushItemWidth(-1);
                ImGui.PushID(_ID);
                if (drawFunc(ref value)) { setter(value); } //use unique ID
                ImGui.PopID();
                var size = ImGui.GetItemRectSize();
                ImGui.PopItemWidth();

                if (isFocused) {ImGui.PopStyleColor(); }
                isFocused = ImGui.IsItemFocused() || ImGui.IsItemActive();

                ImGui.SetCursorPos(new SysVector2(pos.X, pos.Y));
                if (ImGui.InvisibleButton((new TinyUtf16() + "##detector_" + _ID).Text, new SysVector2(-1, size.Y))) { invisibleButtonFocused = true; }

                if (isReadOnly()) { ImGui.EndDisabled(); }
  
                customDraw.LineDown();
                customDraw.DrawHalfLines(X);
            }
        }

    }

    public class ValueWithListProperty<TValue, TList> : IProperty where TList : ICustomList<TValue>
    {
        private readonly uint _ID;

        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;

        private readonly Func<TValue> getter;
        private readonly Action<TValue> setter;

        private readonly ImGuiDrawFuncWithList<TValue, TList> drawFunc;

        private readonly Func<bool> isVisible;
        private readonly Func<bool> isReadOnly;
        private readonly int indentText;

        private readonly Func<TList> list;

        private readonly CustomDrawLine customDraw;
        private bool isFocused = false;
        private bool invisibleButtonFocused = false;

        public ValueWithListProperty(Func<ReadOnlySpan<char>> label, Func<TValue> getter, Action<TValue> setter, ImGuiDrawFuncWithList<TValue, TList> drawFunc, Func<TList> list,
            Action descriptionTooltip = null, Func<bool> isReadOnly = null, Func<bool> isVisible = null, int indentText = 0)
        {
            this.label = label;
            this.descriptionTooltip = descriptionTooltip;
            this.getter = getter;
            this.setter = setter;
            this.drawFunc = drawFunc;
            this.list = list;
            this.isReadOnly = isReadOnly ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;

            customDraw = new CustomDrawLine();

            _ID = DrawUtils.PropCounter;
            unchecked { DrawUtils.PropCounter++; }
        }

        public void Draw()
        {
            if (isVisible())
            {
                TValue value = getter();

                if (isReadOnly()) { ImGui.BeginDisabled(); }

                var pos = ImGui.GetCursorPos();

                customDraw.LineUp();

                ImGui.SetCursorPosX(pos.X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();

                if (isFocused) { ImGui.PushFont(UtilityFont.mainFontBold); }
                ImGui.Text(label());
                if (isFocused) { ImGui.PopFont(); }

                descriptionTooltip?.Invoke();

                float X = ImGui.GetContentRegionAvail().X - InspectorPanel.SharedColumnWidth;
                if (X < 0) { X = 0; }
                ImGui.SetCursorPos(new SysVector2(X, pos.Y));

                if (isFocused) { ImGui.PushStyleColor(ImGuiCol.Border, MyStyle.SelectedBorderColor); }

                if (invisibleButtonFocused)
                {
                    ImGui.SetKeyboardFocusHere();
                    invisibleButtonFocused = false;
                }

                ImGui.PushItemWidth(-1);
                if (drawFunc((new TinyUtf16() + "##VProp_"+ _ID).Text, ref value, list())) { setter(value); } //use unique ID
                var size = ImGui.GetItemRectSize();
                ImGui.PopItemWidth();

                if (isFocused) { ImGui.PopStyleColor(); }
                isFocused = ImGui.IsItemFocused();

                ImGui.SetCursorPos(new SysVector2(pos.X, pos.Y));
                if (ImGui.InvisibleButton((new TinyUtf16() + "##detector_" +_ID).Text, new SysVector2(-1, size.Y))) { invisibleButtonFocused = true; }

                if (isReadOnly()) { ImGui.EndDisabled(); }

                customDraw.LineDown();
                customDraw.DrawHalfLines(X);
                DrawUtils.DrawQuadBoxHalf(isFocused ? MyStyle.USelectedBorderColor : MyStyle.UCustomBorderColor);
            }
        }
    }

    public class LeftButtonWithValueProperty<TValue> : IProperty
    {
        private readonly int _ID;

        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;

        private readonly Func<TValue> getter;
        private readonly Action<TValue> setter;

        private readonly ImGuiDrawFunc<TValue> drawFunc;

        private readonly Action onClick;

        private readonly Func<bool> isVisible;
        private readonly Func<bool> isReadOnly;
        private readonly int indentText;

        private readonly CustomDrawLine customDraw;
        private bool isFocused = false;
        private bool invisibleButtonFocused = false;

        public LeftButtonWithValueProperty(Func<ReadOnlySpan<char>> label, Action onClick, Func<TValue> getter, Action<TValue> setter, ImGuiDrawFunc<TValue> drawFunc,
            Action descriptionTooltip = null, Func<bool> isReadOnly = null, Func<bool> isVisible = null, int indentText = 0)
        {
            this.label = label;
            this.descriptionTooltip = descriptionTooltip;
            this.getter = getter;
            this.setter = setter;
            this.drawFunc = drawFunc;
            this.onClick = onClick ?? (() => { ConsoleLog.Add("BUTTON UNSETED ONCLICK"); });
            this.isReadOnly = isReadOnly ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;

            customDraw = new CustomDrawLine();

            unchecked { _ID = (int)DrawUtils.PropCounter; DrawUtils.PropCounter++; }
        }

        public void Draw()
        {
            if (isVisible())
            {
                TValue value = getter();

                if (isReadOnly()) { ImGui.BeginDisabled(); }

                var pos = ImGui.GetCursorPos();

                customDraw.LineUp();

                ImGui.SetCursorPosX(pos.X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();

                if (isFocused) { ImGui.PushFont(UtilityFont.mainFontBold); }
                ImGui.Text(label());
                if (isFocused) { ImGui.PopFont(); }

                descriptionTooltip?.Invoke();

                //---------- BUTTON AREA
                float bX = ImGui.GetContentRegionAvail().X - InspectorPanel.SharedColumnWidth - DrawUtils.ButtonThreeDotsTextWidth + 1;
                if (bX < 0) { bX = 0; }
                ImGui.SetCursorPos(new SysVector2(bX, pos.Y));
                ImGui.PushID(_ID);
                bool clicked = ImGui.Button(DrawUtils.ButtonThreeDotsText, new SysVector2(DrawUtils.ButtonThreeDotsTextWidth, 0));
                ImGui.PopID();
                if (clicked) { onClick?.Invoke(); }
                //---------- END BUTTON AREA

                float X = ImGui.GetContentRegionAvail().X - InspectorPanel.SharedColumnWidth;
                if (X < 0) { X = 0; }
                ImGui.SetCursorPos(new SysVector2(X, pos.Y));

                if (isFocused) { ImGui.PushStyleColor(ImGuiCol.Border, MyStyle.SelectedBorderColor); }

                if (invisibleButtonFocused)
                {
                    ImGui.SetKeyboardFocusHere();
                    invisibleButtonFocused = false;
                }

                ImGui.PushItemWidth(-1);
                ImGui.PushID(_ID);
                if (drawFunc(ref value)) { setter(value); } //use unique ID
                ImGui.PopID();
                var size = ImGui.GetItemRectSize();
                ImGui.PopItemWidth();

                if (isFocused) { ImGui.PopStyleColor(); }
                isFocused = ImGui.IsItemFocused();

                ImGui.SetCursorPos(new SysVector2(pos.X, pos.Y));
                if (ImGui.InvisibleButton((new TinyUtf16() + "##detector_" + _ID).Text, new SysVector2(-1, size.Y))) { invisibleButtonFocused = true; }

                if (isReadOnly()) { ImGui.EndDisabled(); }

                customDraw.LineDown();
                customDraw.DrawHalfLines(X);
            }
        }
    }

    public class LeftColorWithValueProperty<TValue, TValueColor> : IProperty
    {
        private readonly int _ID;

        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;

        private readonly Func<TValue> getter;
        private readonly Action<TValue> setter;
        private readonly ImGuiDrawFunc<TValue> drawFunc;

        private readonly Func<TValueColor> getterColor;
        private readonly Action<TValueColor> setterColor;
        private readonly ImGuiDrawFunc<TValueColor> drawLeftFunc;

        private readonly Func<bool> isVisible;
        private readonly Func<bool> isReadOnly;
        private readonly int indentText;

        private readonly CustomDrawLine customDraw;
        private bool isFocused = false;
        private bool invisibleButtonFocused = false;

        public LeftColorWithValueProperty(Func<ReadOnlySpan<char>> label, 
            Func<TValue> getter, Action<TValue> setter, ImGuiDrawFunc<TValue> drawFunc,
            Func<TValueColor> getterColor, Action<TValueColor> setterColor, ImGuiDrawFunc<TValueColor> drawLeftFunc,
            Action descriptionTooltip = null, Func<bool> isReadOnly = null, Func<bool> isVisible = null, int indentText = 0)
        {
            this.label = label;
            this.descriptionTooltip = descriptionTooltip;
            this.getter = getter;
            this.setter = setter;
            this.drawFunc = drawFunc;
            this.getterColor = getterColor;
            this.setterColor = setterColor;
            this.drawLeftFunc = drawLeftFunc;
            this.isReadOnly = isReadOnly ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;

            customDraw = new CustomDrawLine();

            unchecked { _ID = (int)DrawUtils.PropCounter; DrawUtils.PropCounter++; }
        }

        public unsafe void Draw()
        {
            if (isVisible())
            {
                TValue value = getter();
                TValueColor valuecolor = getterColor();

                if (isReadOnly()) { ImGui.BeginDisabled(); }

                var pos = ImGui.GetCursorPos();

                customDraw.LineUp();

                ImGui.SetCursorPosX(pos.X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();

                if (isFocused) { ImGui.PushFont(UtilityFont.mainFontBold); }
                ImGui.Text(label());
                if (isFocused) { ImGui.PopFont(); }

                descriptionTooltip?.Invoke();

                //---------- COLOR AREA
                float bX = ImGui.GetContentRegionAvail().X - InspectorPanel.SharedColumnWidth - ImGui.GetStyle().FramePadding.X - ImGui.GetFontSize() + 1;
                if (bX < 0) { bX = 0; }
                ImGui.SetCursorPos(new SysVector2(bX, pos.Y));
                ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetColorU32(ImGuiCol.WindowBg));
                ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new SysVector2(6f, 6f));
                ImGui.PushID(_ID);
                if (drawLeftFunc(ref valuecolor)) { setterColor(valuecolor); } //use unique ID
                ImGui.PopID();
                ImGui.PopStyleVar();
                ImGui.PopStyleColor();
                //---------- END COLOR AREA

                float X = ImGui.GetContentRegionAvail().X - InspectorPanel.SharedColumnWidth;
                if (X < 0) { X = 0; }
                ImGui.SetCursorPos(new SysVector2(X, pos.Y));

                if (isFocused) { ImGui.PushStyleColor(ImGuiCol.Border, MyStyle.SelectedBorderColor); }

                if (invisibleButtonFocused)
                {
                    ImGui.SetKeyboardFocusHere();
                    invisibleButtonFocused = false;
                }

                ImGui.PushItemWidth(-1);
                ImGui.PushID(_ID);
                if (drawFunc(ref value)) { setter(value); } //use unique ID
                ImGui.PopID();
                var size = ImGui.GetItemRectSize();
                ImGui.PopItemWidth();

                if (isFocused) { ImGui.PopStyleColor(); }
                isFocused = ImGui.IsItemFocused() || ImGui.IsItemActive();

                ImGui.SetCursorPos(new SysVector2(pos.X, pos.Y));
                if (ImGui.InvisibleButton((new TinyUtf16() + "##detector_" + _ID).Text, new SysVector2(-1, size.Y))) { invisibleButtonFocused = true; }

                if (isReadOnly()) { ImGui.EndDisabled(); }

                customDraw.LineDown();
                customDraw.DrawHalfLines(X);
            }
        }
    }

    public class LeftButtonWithValueWithListProperty<TValue, TList> : IProperty where TList : ICustomList<TValue>
    {
        private readonly int _ID;

        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;

        private readonly Func<TValue> getter;
        private readonly Action<TValue> setter;

        private readonly ImGuiDrawFuncWithList<TValue, TList> drawFunc;

        private readonly Action onClick;

        private readonly Func<bool> isVisible;
        private readonly Func<bool> isReadOnly;
        private readonly int indentText;

        private readonly Func<TList> list;

        private readonly CustomDrawLine customDraw;
        private bool isFocused = false;
        private bool invisibleButtonFocused = false;

        public LeftButtonWithValueWithListProperty(Func<ReadOnlySpan<char>> label, Action onClick, Func<TValue> getter, Action<TValue> setter, ImGuiDrawFuncWithList<TValue, TList> drawFunc, Func<TList> list,
            Action descriptionTooltip = null, Func<bool> isReadOnly = null, Func<bool> isVisible = null, int indentText = 0)
        {
            this.label = label;
            this.descriptionTooltip = descriptionTooltip;
            this.getter = getter;
            this.setter = setter;
            this.drawFunc = drawFunc;
            this.list = list;
            this.onClick = onClick ?? (() => { ConsoleLog.Add("BUTTON UNSETED ONCLICK"); });
            this.isReadOnly = isReadOnly ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;

            customDraw = new CustomDrawLine();

            unchecked { _ID = (int)DrawUtils.PropCounter; DrawUtils.PropCounter++; }
        }

        public void Draw()
        {
            if (isVisible())
            {
                TValue value = getter();

                if (isReadOnly()) { ImGui.BeginDisabled(); }

                var pos = ImGui.GetCursorPos();

                customDraw.LineUp();

                ImGui.SetCursorPosX(pos.X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();

                if (isFocused) { ImGui.PushFont(UtilityFont.mainFontBold); }
                ImGui.Text(label());
                if (isFocused) { ImGui.PopFont(); }

                descriptionTooltip?.Invoke();

                //---------- BUTTON AREA
                float bX = ImGui.GetContentRegionAvail().X - InspectorPanel.SharedColumnWidth - DrawUtils.ButtonThreeDotsTextWidth + 1;
                if (bX < 0) { bX = 0; }
                ImGui.SetCursorPos(new SysVector2(bX, pos.Y));
                ImGui.PushID(_ID);
                bool clicked = ImGui.Button(DrawUtils.ButtonThreeDotsText, new SysVector2(DrawUtils.ButtonThreeDotsTextWidth, 0));
                ImGui.PopID();
                if (clicked) { onClick?.Invoke(); }
                //---------- END BUTTON AREA

                float X = ImGui.GetContentRegionAvail().X - InspectorPanel.SharedColumnWidth;
                if (X < 0) { X = 0; }
                ImGui.SetCursorPos(new SysVector2(X, pos.Y));

                if (isFocused) { ImGui.PushStyleColor(ImGuiCol.Border, MyStyle.SelectedBorderColor); }

                if (invisibleButtonFocused)
                {
                    ImGui.SetKeyboardFocusHere();
                    invisibleButtonFocused = false;
                }

                ImGui.PushItemWidth(-1);
                if (drawFunc((new TinyUtf16() + "##VProp_"+ _ID).Text, ref value, list())) { setter(value); } //use unique ID
                var size = ImGui.GetItemRectSize();
                ImGui.PopItemWidth();

                if (isFocused) { ImGui.PopStyleColor(); }
                isFocused = ImGui.IsItemFocused();

                ImGui.SetCursorPos(new SysVector2(pos.X, pos.Y));
                if (ImGui.InvisibleButton((new TinyUtf16() + "##detector_" + _ID).Text, new SysVector2(-1, size.Y))) { invisibleButtonFocused = true; }

                if (isReadOnly()) { ImGui.EndDisabled(); }

                customDraw.LineDown();
                customDraw.DrawHalfLines(X);
                 DrawUtils.DrawQuadBoxHalf(isFocused ? MyStyle.USelectedBorderColor : MyStyle.UCustomBorderColor);
            }
        }

    }

    public class LongArrayHexProperty : IProperty
    {
        private readonly int _ID;

        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;

        private readonly Func<Span<byte>, int> getter;
        private readonly Action<ReadOnlySpan<byte>> setter;

        private readonly ImGuiDrawFuncLongArrayHex drawFunc;

        private readonly Func<bool> isVisible;
        private readonly Func<bool> isReadOnly;
        private readonly int indentText;

        private readonly CustomDrawLine customDraw;
        private bool isFocused = false;
        private bool invisibleButtonFocused = false;

        private readonly byte[] buffer;

        public LongArrayHexProperty(Func<ReadOnlySpan<char>> label, Func<Span<byte>, int> getter, Action<ReadOnlySpan<byte>> setter, ImGuiDrawFuncLongArrayHex drawFunc,
            int bufferSize = 1024, Action descriptionTooltip = null, Func<bool> isReadOnly = null, Func<bool> isVisible = null, int indentText = 0)
        {
            buffer = new byte[bufferSize];

            this.label = label;
            this.descriptionTooltip = descriptionTooltip;
            this.getter = getter;
            this.setter = setter;
            this.drawFunc = drawFunc;
            this.isReadOnly = isReadOnly ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;

            customDraw = new CustomDrawLine();

            unchecked { _ID = (int)DrawUtils.PropCounter; DrawUtils.PropCounter++; }
        }

        public void Draw()
        {
            if (isVisible())
            {
                int length = getter(buffer);

                if (isReadOnly()) { ImGui.BeginDisabled(); }

                var pos = ImGui.GetCursorPos();

                customDraw.LineUp();

                ImGui.SetCursorPosX(pos.X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();

                if (isFocused) { ImGui.PushFont(UtilityFont.mainFontBold); }
                ImGui.Text(label());
                if (isFocused) { ImGui.PopFont(); }

                descriptionTooltip?.Invoke();

                float X = ImGui.GetContentRegionAvail().X - InspectorPanel.SharedColumnWidth;
                if (X < 0) { X = 0; }
                ImGui.SetCursorPos(new SysVector2(X, pos.Y));

                if (isFocused) { ImGui.PushStyleColor(ImGuiCol.Border, MyStyle.SelectedBorderColor); }

                if (invisibleButtonFocused)
                {
                    ImGui.SetKeyboardFocusHere();
                    invisibleButtonFocused = false;
                }

                ImGui.PushItemWidth(-1);
                ImGui.PushID(_ID);
                if (drawFunc(buffer, length)) { setter(buffer); } //use unique ID
                ImGui.PopID();
                var size = ImGui.GetItemRectSize();
                ImGui.PopItemWidth();

                if (isFocused) { ImGui.PopStyleColor(); }
                isFocused = ImGui.IsItemFocused() || ImGui.IsItemActive();

                ImGui.SetCursorPos(new SysVector2(pos.X, pos.Y));
                if (ImGui.InvisibleButton((new TinyUtf16() + "##detector_" + _ID).Text, new SysVector2(-1, size.Y))) { invisibleButtonFocused = true; }

                if (isReadOnly()) { ImGui.EndDisabled(); }

                customDraw.LineDown();
                customDraw.DrawHalfLines(X);
            }
        }

    }

    public class CheckBoxItemProperty<TValue> : IProperty
    {
        private readonly int _ID;

        private readonly Func<ReadOnlySpan<char>> label;
        private readonly Action descriptionTooltip;

        private readonly Func<TValue> getter;
        private readonly Action<TValue> setter;

        private readonly ImGuiDrawFunc<TValue> drawFunc;

        private readonly Func<bool> isVisible;
        private readonly Func<bool> isReadOnly;
        private readonly int indentText;

        private uint backColor;
        private readonly CustomDrawLine customDraw;
        private bool isFocused = false;
        private bool invisibleButtonFocused = false;

        public CheckBoxItemProperty(Func<ReadOnlySpan<char>> label, Func<TValue> getter, Action<TValue> setter, ImGuiDrawFunc<TValue> drawFunc,
            Action descriptionTooltip = null, Func<bool> isReadOnly = null, Func<bool> isVisible = null, int indentText = 0, uint backColor = default)
        {
            this.label = label;
            this.descriptionTooltip = descriptionTooltip;
            this.getter = getter;
            this.setter = setter;
            this.drawFunc = drawFunc;
            this.isReadOnly = isReadOnly ?? FuncUtils.ReturnFalse;
            this.isVisible = isVisible ?? FuncUtils.ReturnTrue;
            this.indentText = indentText;
            this.backColor = backColor;

            customDraw = new CustomDrawLine();

            unchecked { _ID = (int)DrawUtils.PropCounter; DrawUtils.PropCounter++; }
        }

        public void Draw()
        {
            if (isVisible())
            {
                TValue value = getter();

                if (isReadOnly()) { ImGui.BeginDisabled(); }

                var pos = ImGui.GetCursorPos();

                DrawUtils.DrawItemBackGround(backColor);
                ImGui.PushStyleColor(ImGuiCol.FrameBg, backColor);

                customDraw.LineUp();

                ImGui.SetCursorPosX(pos.X + DrawUtils.IndentConst + indentText);
                ImGui.AlignTextToFramePadding();

                if (isFocused) { ImGui.PushFont(UtilityFont.mainFontBold); }
                ImGui.Text(label());
                if (isFocused) { ImGui.PopFont(); }

                descriptionTooltip?.Invoke();

                float X = ImGui.GetContentRegionAvail().X - (ImGui.GetFontSize() + ImGui.GetStyle().ItemInnerSpacing.X);
                if (X < 0) { X = 0; }
                ImGui.SetCursorPos(new SysVector2(X, pos.Y));

                if (isFocused) { ImGui.PushStyleColor(ImGuiCol.Border, MyStyle.SelectedBorderColor); }

                if (invisibleButtonFocused)
                {
                    ImGui.SetKeyboardFocusHere();
                    invisibleButtonFocused = false;
                }

                ImGui.PushItemWidth(-1);
                ImGui.PushID(_ID);
                if (drawFunc(ref value)) { setter(value); } //use unique ID
                ImGui.PopID();
                var size = ImGui.GetItemRectSize();
                ImGui.PopItemWidth();

                if (isFocused) { ImGui.PopStyleColor(); }
                isFocused = ImGui.IsItemFocused() || ImGui.IsItemActive();

                ImGui.SetCursorPos(new SysVector2(pos.X, pos.Y));
                if (ImGui.InvisibleButton((new TinyUtf16() + "##detector_" + _ID).Text, new SysVector2(-1, size.Y))) { invisibleButtonFocused = true; }

                if (isReadOnly()) { ImGui.EndDisabled(); }

                customDraw.LineDown();
                customDraw.DrawHalfLines(X);

                ImGui.PopStyleColor();
            }
        }

    }

    #endregion
}