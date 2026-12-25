using Archives.AProject;
using Archives.Others;
using FilePicker;
using GuiControl;
using GuiControl.Controls;
using GuiControl.Controls.PopupPanel;
using GuiControl.MoveCtrlAndGizmo;
using GuiControl.Utility;
using ImGuiNET;
using ImGuizmoNET;
using MainGui.Backends;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using PropertyGrid;
using PropertyGrid.Drawers.Explicit;
using Re4QuadLangSRC;
using Re4QuadShaders;
using Re4QuadSRC;
using RE4QuadUltimateEditor;
using SkiaSharp;
using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using ViewerBase;

namespace MainGui
{
    public class MainWindow : GameWindow
    {
        public static ConcurrentQueue<Action> ProcessActions = new ConcurrentQueue<Action>();

        private MoveControlPanel MoveControlPanel = null;
        private ViewportPanel ViewportPanel = null;

        #region SkiaSharp
        private SKPaint skPaint;
        private SKFont skFont;
        private int SkTextureId = 0;
        private int SkWidth = 1;
        private int SkHeight = 1;
        private bool SkUpdateImage = true;
        private SkiaRenderingImage skiaRenderingImageCurrent = SkiaRenderingImage.WaitLoading;
        private enum SkiaRenderingImage : byte
        {
            WaitLoading = 0,
            CloseForm = 1,
            Background = 2,
            Pause = 3,
            AltLoading = 4,
        }
        #endregion
       
        public MainWindow(NativeWindowSettings nativeWindowSettings, GameWindowSettings gameWindowSettings) 
            : base(gameWindowSettings, nativeWindowSettings)
        {
            RenderSkiaPauseTextAction = RenderSkiaPauseText;
            RenderSkiaCloseFormAction = RenderSkiaCloseForm;
            RenderSkiaCreditsAction = RenderSkiaCredits;
            RenderSkiaAltLoadingAction = RenderSkiaAltLoading;
        }

        protected override void OnLoad()
        {
            base.OnLoad();
            Context.SwapInterval = 0;

            GL.DebugMessageCallback(DebugProcCallback, IntPtr.Zero);
            GL.Enable(EnableCap.DebugOutput);
            GL.Enable(EnableCap.DebugOutputSynchronous);

            ImGui.CreateContext();
            ImGuiIOPtr io = ImGui.GetIO();
            io.ConfigFlags |= ImGuiConfigFlags.NavEnableKeyboard;
            io.ConfigFlags |= ImGuiConfigFlags.DockingEnable;
            io.ConfigFlags |= ImGuiConfigFlags.ViewportsEnable;

            ManageImguiINI.InitToImGui();

            // custom fonts setup
            UtilityFont.SetupFontsWithConfig(io);

            // style
            MyStyle.InitImGuiStyle();

            // invert the mouse if needed.
            EditorInput.SetInvertMouseInputInViewport();

            ImguiImplOpenTK4.SetIgnoreKeydownForImGui(IgnoreKeydownForImGui);
            ImguiImplOpenTK4.Init(this);
            ImguiImplOpenGL3.Init();

            //SkiaSharp
            GL.GenTextures(1, out SkTextureId);
            GL.BindTexture(TextureTarget.Texture2D, SkTextureId);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            GL.BindTexture(TextureTarget.Texture2D, 0);
            skPaint = new SKPaint { Color = SKColors.Gainsboro, IsAntialias = true };
            skFont = new SKFont(UtilityFont.skMainFont, 50);
            DataShader.InitForSkiaSharp();
            SkUpdateImage = true;
            ClassCreated = true;
            IsVisible = true;
        }



        private bool ClassCreated = false;
        private bool inicialized = false;
        private bool onPause = false;

        private double inicializeDelayedTimer = 0;
        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            if (!inicialized)
            {
                inicializeDelayedTimer += args.Time; // e.Time é o tempo em segundos desde o último frame

                if (inicializeDelayedTimer >= 0.5) // 0.5 segundo de atraso
                {
                    DelayedLoad(); // chama o método pesado
                    inicialized = true;
                }
            }
            else 
            {
                if (ProcessActions.TryDequeue(out Action action))
                {
                    action?.Invoke();
                }

                ManageImguiINI.IfWantSaveIniSettings();

                GlBufferManager.ProcessUnloadActions();
            }

        }

        private void DelayedLoad()
        {
            DataShader.StartLoad();
            Utils.StartLoadLangFile();

            MoveControlPanel = new MoveControlPanel();
            ViewportPanel = new ViewportPanel();

            Utils.StartReloadDirectoryDic();
            Utils.StartLoadObjsInfoLists();
            Utils.StartLoadPromptMessageList();
            Utils.StartEnemyExtraSegmentList();
            ListBoxPropData.StartSetListBoxPropData();
            BitflagPropData.StartSetBitflagPropData();
            Utils.StartSetListBoxsPropertybjsInfoLists();
            Utils.StartLoadObjsModels();

            ProjectManager.AddNewProjectDefault();

            PropGrid.InitPropGrid();
            ProcessActions.Enqueue(DrawUtils.InitCalcButtonThreeDotsTextWidth);

            MoveGizmoManager.InitMoveList();

            ConsoleLog.AddAdvertisement();

            if (Program.DEV_MODE) // gerado apenas em desenvolvimento
            {
#pragma warning disable CS0162
                var padding = ImGui.GetStyle().FramePadding;
                float fontSize = ImGui.GetFontSize();
                float standarHeight = fontSize + (padding.Y * 2);
                ConsoleLog.Add($"padding {padding}");
                ConsoleLog.Add($"fontSize {fontSize}");
                ConsoleLog.Add($"standarHeight {standarHeight}");

                ConsoleLog.Add($"ImGui.GetTextLineHeight() {ImGui.GetTextLineHeight()}");
                ConsoleLog.Add($"ImGui.GetTextLineHeightWithSpacing() {ImGui.GetTextLineHeightWithSpacing()}");
                ConsoleLog.Add($"ImGui.GetStyle().ItemSpacing {ImGui.GetStyle().ItemSpacing}");

                unsafe { ConsoleLog.Add($"sizeof(CameraDataUBO): {sizeof(CameraDataUBO)}"); }
                
                Assembly assembly = Assembly.GetExecutingAssembly();
                string[] manifestResourceNames = assembly.GetManifestResourceNames();

                ConsoleLog.Add("--- Built-in Assembly Resources ---");
                foreach (string name in manifestResourceNames)
                {
                    ConsoleLog.Add(name);
                }


                // apenas para testes do idioma
                Re4QuadJSON.LangFile.WriteToLangFile("lang.json");

                // apenas para testes da font
                Re4QuadJSON.FontJsonForList font = new Re4QuadJSON.FontJsonForList("NotoSansMono-Regular.ttf", "NotoSansMono-Bold.ttf", "MyFont.json", "abc", [0x20, 0xFF, 0]);
                Re4QuadJSON.FontJsonFile.WriteToLangFile("MyFont.json", font);
#pragma warning restore CS0162
            }

            LangText.Property.Clear(); // depois de inicializados as Propriedades no "InitPropGrid", não é mais usado, limpado para economizar memoria.

            GC.Collect();
            GC.WaitForPendingFinalizers();

            SkUpdateImage = true;
            IsVisible = false;

            ProcessActions.Enqueue(() => {
                var monitor = Monitors.GetPrimaryMonitor();
                int monitorWidth = monitor.HorizontalResolution;
                int monitorHeight = monitor.VerticalResolution;

                Location = new OpenTK.Mathematics.Vector2i(monitorWidth / 2 - ManageImguiINI.InitSize.X / 2, monitorHeight / 2 - ManageImguiINI.InitSize.Y / 2);
                WindowState = WindowState.Normal;
                ClientSize = ManageImguiINI.InitSize;
                WindowBorder = WindowBorder.Resizable;

                int DelayedTimer = 0;

                void DelayedAction() 
                {
                    DelayedTimer++;
                    if (DelayedTimer > 100)
                    {
                        IsVisible = true;
                    }
                    else 
                    {
                        DelayedAction();
                    }
                        
                }

                ProcessActions.Enqueue(() => {
                    DelayedAction();
                });
            });
       
        }

        #region FUNDO DA TELA (SkiaOverlay)

        unsafe void RenderSkiaOverlay(int width, int height, Action<SKCanvas, int, int> ToDraw, SkiaRenderingImage skiaRenderingImage)
        {
            if (SkUpdateImage || SkWidth != width || SkHeight != height || skiaRenderingImage != skiaRenderingImageCurrent)
            {
                skiaRenderingImageCurrent = skiaRenderingImage;
                SkUpdateImage = false;
                SkWidth = width; 
                SkHeight = height;

                using var bitmap = new SKBitmap(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);

                using var canvas = new SKCanvas(bitmap);

                if (width > 1560)
                {
                    skFont.Size = 50;
                }
                else if (width > 1250)
                {
                    skFont.Size = 40;
                }
                else if (width > 960)
                {
                    skFont.Size = 30;
                }
                else if (width > 630)
                {
                    skFont.Size = 20;
                }
                else
                {
                    skFont.Size = 15;
                }

                canvas.Clear(new SKColor(25, 25, 38, 255));
                ToDraw?.Invoke(canvas, width, height);
                canvas.Flush();

                nint ptr = bitmap.GetPixels();

                GL.ActiveTexture(TextureUnit.Texture0);
                GL.BindTexture(TextureTarget.Texture2D, SkTextureId);
                GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba8, width, height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, ptr);
                GL.BindTexture(TextureTarget.Texture2D, 0);
            }
        }

        unsafe void RenderSkiaOverlay_WAIT_LOADING(int width, int height)
        {
            if (SkUpdateImage || SkWidth != width || SkHeight != height)
            {
                SkUpdateImage = false;
                SkWidth = width;
                SkHeight = height;

                using var bitmap = new SKBitmap(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);

                using var canvas = new SKCanvas(bitmap);

                if (width == MinimumSize.Value.X && height == MinimumSize.Value.Y)
                {
                    canvas.Clear(new SKColor(0xF5, 0xF5, 0xF5, 0xFF));
                    using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("RE4QuadUltimateEditor.Assets.SplashScreen.png");
                    canvas.DrawBitmap(SKBitmap.Decode(stream), new SKPoint(), SKSamplingOptions.Default);
                }
                else 
                {
                    canvas.Clear(new SKColor(25, 25, 38, 255));
                }
                canvas.Flush();

                nint ptr = bitmap.GetPixels();

                GL.ActiveTexture(TextureUnit.Texture0);
                GL.BindTexture(TextureTarget.Texture2D, SkTextureId);
                GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba8, width, height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, ptr);
                GL.BindTexture(TextureTarget.Texture2D, 0);
            }
        }

        private readonly Action<SKCanvas, int, int> RenderSkiaPauseTextAction;

        void RenderSkiaPauseText(SKCanvas canvas, int width, int height)
        {
            canvas.DrawText("PAUSE MODE (Press F12 to continue using the program)", width / 2, (height / 2) - skFont.Size, SKTextAlign.Center, skFont, skPaint);
            RenderSkiaCredits(canvas, width, height);
        }

        private readonly Action<SKCanvas, int, int> RenderSkiaCloseFormAction;

        void RenderSkiaCloseForm(SKCanvas canvas, int width, int height)
        {
            canvas.DrawText("Close opened form to use this Windows.", width / 2, (height / 2) - skFont.Size, SKTextAlign.Center, skFont, skPaint);
            RenderSkiaCredits(canvas, width, height);
        }

        private readonly Action<SKCanvas, int, int> RenderSkiaCreditsAction;

        void RenderSkiaCredits(SKCanvas canvas, int width, int height)
        {
            canvas.DrawText(Credits.Advertisement_Subscribe_channel_Youtube, width / 2, (height / 2) + skFont.Size, SKTextAlign.Center, skFont, skPaint);
            canvas.DrawText(Credits.Advertisement_Donate, width / 2, (height / 2) + (+skFont.Size * 2), SKTextAlign.Center, skFont, skPaint);
        }

        private readonly Action<SKCanvas, int, int> RenderSkiaAltLoadingAction;

        void RenderSkiaAltLoading(SKCanvas canvas, int width, int height)
        {
            canvas.DrawText("Wait Loading", width / 2, (height / 2) - skFont.Size, SKTextAlign.Center, skFont, skPaint);
            RenderSkiaCredits(canvas, width, height);
        }

        #endregion

        private bool IgnoreKeydownForImGui() 
        {
            return onPause || UseFilePicker.BlockMainWindow || WindowState == WindowState.Minimized || inicialized == false || ClassCreated == false || SelectRoomPopup.IsInInitPopup;
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            if (ClassCreated == false || WindowState == WindowState.Minimized) { return; }

            if (IgnoreKeydownForImGui())
            {
                // modo de espera
                GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
                GL.ClearColor(new OtkColor4(0.1f, 0.1f, 0.15f, 1.0f));
                GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit | ClearBufferMask.StencilBufferBit);
                if (inicialized == false)
                {
                    RenderSkiaOverlay_WAIT_LOADING(FramebufferSize.X, FramebufferSize.Y);
                }
                else if (onPause)
                {
                    RenderSkiaOverlay(FramebufferSize.X, FramebufferSize.Y, RenderSkiaPauseTextAction, SkiaRenderingImage.Pause);
                }
                else if (SelectRoomPopup.IsInInitPopup) 
                {
                    RenderSkiaOverlay(FramebufferSize.X, FramebufferSize.Y, RenderSkiaAltLoadingAction, SkiaRenderingImage.AltLoading);
                }
                else
                {
                    RenderSkiaOverlay(FramebufferSize.X, FramebufferSize.Y, RenderSkiaCloseFormAction, SkiaRenderingImage.CloseForm);
                }

                GL.Disable(EnableCap.ScissorTest);
                GL.Disable(EnableCap.DepthTest);
                GL.Disable(EnableCap.CullFace);
                DataShader.ShaderSkiaSharp?.Use();
                GL.ActiveTexture(TextureUnit.Texture0);
                GL.BindTexture(TextureTarget.Texture2D, SkTextureId);
                DataShader.SkiaSharp_Model?.Render();
                GL.BindTexture(TextureTarget.Texture2D, 0);

                SwapBuffers();
                return;
            }

            base.OnRenderFrame(e);

            //------------------------------
            // IMGUI LOOP

            ImguiImplOpenGL3.NewFrame();
            ImguiImplOpenTK4.NewFrame();
            ImGui.NewFrame();

            if (OptionsPopup.ShowOptionsPopup == false
                && AddNewObjPopup.ShowAddNewObjPopup == false
                && DeleteSelectedObjPopup.ShowDeleteSelectedObjPopup == false
                && MultiSelectEditorPopup.ShowMultiSelectEditorPopup == false
                && SetInAnyOffsetEditorPopup.ShowSetInAnyOffsetEditorPopup == false
                && RepackingPopup.ShowRepackingPopup == false
                && SelectRoomPopup.ShowSelectRoomPopup == false
                && ClosingPopup.ShowClosingPopup == false
                && CreditsPopup.ShowCreditsPopup == false
                //&& MessageDonePopup.ShowMessageDonePopup == false // esse não deve ocultar ao ser exibido
                //&& SearchPopup.ShowSearchPopup == false // esse não deve ocultar ao ser exibido
                )
            {
                MainContent(e);
            }
            else
            {
                MenuStripComponent.DrawBackFPSCounter();

                if (MultiSelectEditorPopup.ShowMultiSelectEditorPopup
                 || SetInAnyOffsetEditorPopup.ShowSetInAnyOffsetEditorPopup)
                {
                    MenuStripComponent.InsertModeHotKey();
                    MenuStripComponent.InsertModeDisplay();
                }
            }

            ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 1);
            ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetStyle().Colors[(int)ImGuiCol.WindowBg]);
            ClosingPopup.AltF4(this);
            ClosingPopup.Draw(this);
            CreditsPopup.Draw();
            SelectRoomPopup.Draw();
            OptionsPopup.Draw();
            AddNewObjPopup.Draw();
            RepackingPopup.Draw();
            DeleteSelectedObjPopup.Draw();
            MultiSelectEditorPopup.Draw();
            SetInAnyOffsetEditorPopup.Draw();
            SearchPopup.Draw(); // deve ser renderizado entre o MultiSelectEditorPopup
            MessageDonePopup.Draw(); // deve ser renderizado entre o MultiSelectEditorPopup e o SetInAnyOffsetEditorPopup
            MultiSelectEditorPopup.EndThisPopup();
            SetInAnyOffsetEditorPopup.EndThisPopup();
            ImGui.PopStyleVar();
            ImGui.PopStyleColor();

            if (Program.DEV_MODE)
            {
#pragma warning disable CS0162
                ImGui.ShowDemoWindow(); // janela: Dear ImGui Demo
                // esses outros são acessiveis a partir da janela acima
                //ImGui.ShowDebugLogWindow(); // janela: Dear ImGui Debug Log
                //ImGui.ShowAboutWindow(); // janela: About Dear Imgui
                //ImGui.ShowIDStackToolWindow(); // janela: Dear Imgui ID Stack Tool
                //ImGui.ShowMetricsWindow(); // janela: Dear Imgui Metrics/Debugger
#pragma warning restore CS0162
            }

            //------------------------------
            //finish rendering
            ImGui.Render();
            GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
            GL.ClearColor(new OtkColor4(0.1f, 0.1f, 0.15f, 1.0f));
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit | ClearBufferMask.StencilBufferBit); 
            //skia background
            RenderSkiaOverlay(FramebufferSize.X, FramebufferSize.Y, RenderSkiaCreditsAction, SkiaRenderingImage.Background);
            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, SkTextureId);
            DataShader.ShaderSkiaSharp?.Use();
            DataShader.SkiaSharp_Model?.Render();
            GL.BindTexture(TextureTarget.Texture2D, 0);
            //---
            ImguiImplOpenGL3.RenderDrawData(ImGui.GetDrawData());
            if (Program.HasFlagImGuiConfigFlagsViewportsEnable)
            {
#pragma warning disable CS0162
                ImGui.UpdatePlatformWindows();
                ImGui.RenderPlatformWindowsDefault();
                Context.MakeCurrent();
#pragma warning restore CS0162
            }

            SwapBuffers();
        }

        private void MainContent(FrameEventArgs e) 
        {
            //----
            //SETUP DOCKSPACE HOST WINDOW
            //----
            ImGuiViewportPtr viewport = ImGui.GetMainViewport();
            ImGui.SetNextWindowPos(viewport.Pos);
            ImGui.SetNextWindowSize(viewport.Size);
            ImGui.SetNextWindowViewport(viewport.ID);

            ImGuiWindowFlags windowFlags = ImGuiWindowFlags.MenuBar | ImGuiWindowFlags.NoDocking;
            windowFlags |= ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove;
            windowFlags |= ImGuiWindowFlags.NoBringToFrontOnFocus | ImGuiWindowFlags.NoNavFocus;
            windowFlags |= ImGuiWindowFlags.NoBackground;

            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, SysVector2.Zero);
            ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 0f);
            ImGui.Begin("DockSpaceHost", windowFlags);
            ImGui.PopStyleVar(2);

            //----
            //MENUSTRIP
            //----
            MenuStripComponent.Draw();
            MenuStripComponent.Hotkey();

            //----
            //DOCKSPACE
            //----
            uint dockspaceId = ImGui.GetID("MyDockSpace");
            ImGui.DockSpace(dockspaceId, SysVector2.Zero, ImGuiDockNodeFlags.PassthruCentralNode);
            ImGui.End();


            //----
            //CONTENT PANELS
            //----

            SysVector2 minSize = new SysVector2(100.0f, 100.0f);
            SysVector2 maxSize = new SysVector2(float.MaxValue, float.MaxValue);

            var refText = new TinyUtf16();

            if (EditorState.showFilesHeader)
            {
                var text = (refText + LangText.Window_FilesHeader + "###FilesHeader").Text;
                ImGui.SetNextWindowSizeConstraints(minSize, maxSize);
                ImGui.Begin(text, ref EditorState.showFilesHeader, ImGuiWindowFlags.HorizontalScrollbar);
                FilesHeaderPanel.Draw();
                ImGui.End();
            }

            if (EditorState.showRoomsAndProjects) 
            {
                var text = (refText + LangText.Window_RoomsAndProjects + "###RoomsAndProjects").Text;
                ImGui.SetNextWindowSizeConstraints(minSize, maxSize);
                ImGui.Begin(text, ref EditorState.showRoomsAndProjects, ImGuiWindowFlags.HorizontalScrollbar);
                RoomsAndProjectsPanel.Draw();
                ImGui.End();
            }

            if (EditorState.showInfos)
            {
                var text = (refText + LangText.Window_Infos + "###Infos").Text;
                ImGui.SetNextWindowSizeConstraints(minSize, maxSize);
                ImGui.Begin(text, ref EditorState.showInfos, ImGuiWindowFlags.HorizontalScrollbar);
                InfosPanel.Draw();
                ImGui.End();
            }


            if (EditorState.showConsole)
            {
                var text = (refText + LangText.Window_Console + "###Console").Text;
                ImGui.SetNextWindowSizeConstraints(minSize, maxSize);
                ImGui.Begin(text, ref EditorState.showConsole, ImGuiWindowFlags.HorizontalScrollbar);
                ConsoleLog.Draw();
                ImGui.End();
            }

            if (EditorState.showMoveControl)
            {
                var text = (refText + LangText.Window_MoveControl + "###MoveControl").Text;
                ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new SysVector2(3f, 3f));
                ImGui.SetNextWindowSizeConstraints(minSize, maxSize);
                ImGui.Begin(text, ref EditorState.showMoveControl, ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse);
                MoveControlPanel?.Draw(ViewportPanel);
                ImGui.End();
                ImGui.PopStyleVar();
            }

            if (EditorState.showHierarchy)
            {
                var text = (refText + LangText.Window_Hierarchy + "###Hierarchy").Text;
                ImGui.SetNextWindowSizeConstraints(minSize, maxSize);
                ImGui.Begin(text, ref EditorState.showHierarchy, ImGuiWindowFlags.HorizontalScrollbar | ImGuiWindowFlags.AlwaysVerticalScrollbar | ImGuiWindowFlags.AlwaysHorizontalScrollbar);
                HierarchyPanel.Draw(ViewportPanel);
                ImGui.End();
            }

            if (EditorState.showInspector)
            {
                var text = (refText + LangText.Window_Inspector + "###Inspector").Text;
                ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, SysVector2.Zero);
                ImGui.SetNextWindowSizeConstraints(minSize, maxSize);
                ImGui.Begin(text, ref EditorState.showInspector);
                InspectorPanel.Draw();
                ImGui.End();
                ImGui.PopStyleVar();
            }

            if (EditorState.showSelectedNodes)
            {
                var text = (refText + LangText.Window_SelectedNodes + "###SelectedNodes").Text;
                ImGui.SetNextWindowSizeConstraints(minSize, maxSize);
                ImGui.Begin(text, ref EditorState.showSelectedNodes, ImGuiWindowFlags.HorizontalScrollbar);
                SelectedNodesPanel.Draw();
                ImGui.End();
            }

            if (EditorState.showViewport)
            {
                ImGuiWindowFlags flags = ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.NoNavInputs;

                if ((ImGuizmo.IsOver() && !Globals.HideImGuizmo) || ImGuizmo.IsUsing()) // correção de bug
                {
                    // Desabilita a capacidade de mover a janela/aba se o mouse estiver no Gizmo
                    flags |= ImGuiWindowFlags.NoMove;
                }

                var text = (refText + LangText.Window_Viewport + "###Viewport").Text;
                ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, SysVector2.Zero);
                ImGui.SetNextWindowSizeConstraints(minSize, maxSize);
                ImGui.Begin(text, ref EditorState.showViewport, flags);

                ViewportPanel?.Draw(e);

                ImGui.End();
                ImGui.PopStyleVar();
            }
        }

        protected override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (inicialized && NotIsInLoadingMode())
            {
                if (e.Key == OpenTK.Windowing.GraphicsLibraryFramework.Keys.F12 && e.IsRepeat == false)
                {
                    if (IgnoreKeydownForImGui() == false || onPause == true)
                    {
                        SwitchPauseFlags();
                    }
                }
                if (e.Key == OpenTK.Windowing.GraphicsLibraryFramework.Keys.Escape && onPause && e.IsRepeat == false)
                {
                    SwitchPauseFlags();
                }
            }

            //ConsoleLog.Add($"Key: {e.Key} code {(int)e.Key} Imgui: {ImguiImplOpenTK4.TranslateKey(e.Key)}  code {(int)ImguiImplOpenTK4.TranslateKey(e.Key)}");
        }

        private void SwitchPauseFlags()
        {
            onPause = !onPause;
            IsEventDriven = !IsEventDriven;
            ImguiImplOpenTK4.HideShowWindowOnInguiNoRender(this);
        }

        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);
            if (WindowState != WindowState.Minimized && IsFocused && e.Width > 0 && e.Height > 0)
            {
                OnRenderFrame(new FrameEventArgs());
            }
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);
            if (WindowState == WindowState.Normal && IsFocused && inicialized)
            {
                ManageImguiINI.InitSize = ClientSize;
            }
        }

        private bool NotIsInLoadingMode() 
        {
            return SelectRoomPopup.IsLoadingMode() == false && OptionsPopup.IsLoadingMode() == false && RepackingPopup.IsLoadingMode() == false;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);

            if (ClosingPopup.AllowToClose == false && Program.DEV_MODE == false)
            {
                // bloqueia de fechar, para mostrar a mensagem de confirmação de fechar programa
                e.Cancel = true;

                // tem que desativer o pause se tiver ativo
                if (onPause)
                {
                    SwitchPauseFlags();
                }

                if (NotIsInLoadingMode())
                {
                    ClosingPopup.ShowClosingPopup = true;

                    //tem que desativar os outros para não bugar
                    MessageDonePopup.ShowMessageDonePopup = false;
                    SearchPopup.ShowSearchPopup = false;
                    OptionsPopup.ShowOptionsPopup = false;
                    AddNewObjPopup.ShowAddNewObjPopup = false;
                    DeleteSelectedObjPopup.ShowDeleteSelectedObjPopup = false;
                    MultiSelectEditorPopup.ShowMultiSelectEditorPopup = false;
                    SetInAnyOffsetEditorPopup.ShowSetInAnyOffsetEditorPopup = false;
                    RepackingPopup.ShowRepackingPopup = false;
                    SelectRoomPopup.ShowSelectRoomPopup = false;
                    CreditsPopup.ShowCreditsPopup = false;
                }
            }
        }

        public void OnClosed()
        {
            ViewportPanel?.Unload();
            MoveControlPanel?.FreeEmbeddedTexture();
            ImguiImplOpenGL3.Shutdown();
            ImguiImplOpenTK4.Shutdown();
            DataShader.EndUnload();
            ManageImguiINI.WriteNewImguiINI();
            GlBufferManager.ProcessUnloadActions();
        }

        public readonly static DebugProc DebugProcCallback = Window_DebugProc;
        private static void Window_DebugProc(DebugSource source, DebugType type, int id, DebugSeverity severity, int length, IntPtr messagePtr, IntPtr userParam)
        {
            //131185 apenas informações de que esta tudo ok, diz oque a GPU esta fazendo.
            //131218 a GPU esta recompilando o shader por algum motivo.
            if (id == 131185 || id == 131218)
            {
                return;
            }

            string message = Marshal.PtrToStringAnsi(messagePtr, length);

            switch (severity)
            {
                case DebugSeverity.DontCare:
                    Console.WriteLine($"[DontCare] [{source}|{type}] (ID: {id}) {message}");
                    break;
                case DebugSeverity.DebugSeverityNotification:
                    Console.Error.WriteLine($"DebugSeverityNotification: [{source}|{type}] (ID: {id}) {message}");
                    break;
                case DebugSeverity.DebugSeverityHigh:
                    Console.Error.WriteLine($"Error: [{source}|{type}] (ID: {id}) {message}");
                    break;
                case DebugSeverity.DebugSeverityMedium:
                    Console.WriteLine($"Warning: [{source}|{type}] (ID: {id}) {message}");
                    break;
                case DebugSeverity.DebugSeverityLow:
                    Console.WriteLine($"Info: [{source}|{type}] (ID: {id}) {message}");
                    break;
                default:
                    Console.WriteLine($"[default] [{source}|{type}] (ID: {id}) {message}");
                    break;
            }


        }


    }


}
