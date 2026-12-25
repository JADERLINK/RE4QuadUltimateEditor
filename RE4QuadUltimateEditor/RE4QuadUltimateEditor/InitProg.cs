using MainGui;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Common.Input;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Re4QuadSRC;
using SkiaSharp;
using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using ZNativePickerDialogZ.Platform;

namespace RE4QuadUltimateEditor
{
    public static class InitProg
    {
        public static MainWindow MyMainWindow { get; private set; } = null;

        public static void Start()
        {
            GuiControl.Utility.UtilityFont.SetupSKFonts();
            Re4QuadJSON.Configs.StartLoadConfigs();
            RE4Quad.Resources.Default_layout.Check();
            GuiControl.Utility.ManageImguiINI.Init();

            WindowIcon MyWindowIcon = CreateWindowIcon();

            GameWindowSettings gameWindowSettings = new GameWindowSettings() {
                UpdateFrequency = Globals.MaxFPS
            };

            var monitor = Monitors.GetPrimaryMonitor();
            int monitorWidth = monitor.HorizontalResolution;
            int monitorHeight = monitor.VerticalResolution;
            var mySize = new Vector2i(500, 400);

            NativeWindowSettings nativeWindowSettings = new NativeWindowSettings() {
                Location = new Vector2i(monitorWidth / 2 - mySize.X / 2, monitorHeight / 2 - mySize.Y / 2),
                ClientSize = mySize,
                MinimumClientSize = mySize,
                StartVisible = false,
                WindowBorder = WindowBorder.Fixed,
                WindowState = WindowState.Normal,
                APIVersion = new Version(3, 3),
                Title = Credits.ProgramTitle,
                Icon = MyWindowIcon,
                Vsync = VSyncMode.Off
            };

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)){ GLFW.InitHint(InitHintPlatform.Platform, Platform.X11); }

            _ = TopLevel.StorageProvider; // init StorageProvider

            MyMainWindow = new MainWindow(nativeWindowSettings, gameWindowSettings);
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) { unsafe { TopLevel.SetParentWindow(GLFW.GetWin32Window(MyMainWindow.WindowPtr)); } }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) { unsafe { TopLevel.SetParentWindow((IntPtr)GLFW.GetX11Window(MyMainWindow.WindowPtr)); } }
            MyMainWindow.Run();
            MyMainWindow.OnClosed();
        }

        private static WindowIcon CreateWindowIcon()
        {
            using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("RE4QuadUltimateEditor.Assets.MyIcon.png");
            using var bitmap = SKBitmap.Decode(stream);

            int width = bitmap.Width;
            int height = bitmap.Height;
            int totalBytes = width * height * 4; // BGRA = 4 bytes por pixel

            // Cria um Span para acessar os bytes da imagem
            Span<byte> rgbaBytes = new byte[totalBytes];

            // Copia os bytes nativos do SKBitmap para o Span gerenciado
            unsafe
            {
                fixed (byte* destPtr = rgbaBytes)
                {
                    Buffer.MemoryCopy((void*)bitmap.GetPixels(), destPtr, totalBytes, totalBytes);
                }
            }

            // Converte BGRA -> RGBA (vetorizado com Span)
            var pixels = MemoryMarshal.Cast<byte, (byte B, byte G, byte R, byte A)>(rgbaBytes);
            foreach (ref var px in pixels)
            {
                (px.B, px.R) = (px.R, px.B);
            }

            // Cria o ícone no formato esperado pelo OpenTK
            return new WindowIcon(new OpenTK.Windowing.Common.Input.Image(width, height, rgbaBytes.ToArray()));
        }
    }
}
