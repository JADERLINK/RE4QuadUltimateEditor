using ImGuiNET;
using Re4QuadJSON;
using Re4QuadSRC;
using SkiaSharp;
using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace GuiControl.Utility;

public static class UtilityFont
{
    public const int DefaultFontSize = 16;

    public static ImFontPtr mainFont { get; private set; }
    public static ImFontPtr mainFontBold { get; private set; }

    /// <summary>
    /// O valor padrão de referencia é 16 considerando a font Noto default
    /// </summary>
    public static int FontSize { get; private set; }

    /// <summary>
    /// O valor padrão de referencia é 7, considerando a font de tamanho 16 e a font Noto default
    /// </summary>
    public static int AverageFontWidth { get { _AverageFontWidth ??= (int)(ImGui.CalcTextSize("MW").X / 2); return _AverageFontWidth.Value; } }
    private static int? _AverageFontWidth = null;

    #region fonts

    public static void SetupFontsWithConfig(ImGuiIOPtr io) 
    {
        FontSize = Globals.FontSize;
 
        string path = Path.Combine(AppContext.BaseDirectory, Consts.FontDirectory, Globals.FontJsonFile ?? "");
        if (Globals.LoadCustomFont && File.Exists(path))
        {
            var fontJsonForList = FontJsonFile.ParseFromFileForList(path);
            
            string mainFontPath = Path.Combine(AppContext.BaseDirectory, Consts.FontDirectory, fontJsonForList?.MainFontName ?? "");
            if (fontJsonForList != null && File.Exists(mainFontPath))
            {
                try
                {
                    mainFont = LoadFontFromFile(mainFontPath, FontSize, io, fontJsonForList);
                }
                catch (Exception)
                {
                    SetupFontMain(io);
                }
            }
            else
            {
                SetupFontMain(io);
            }

            string boldFontPath = Path.Combine(AppContext.BaseDirectory, Consts.FontDirectory, fontJsonForList?.BoldFontName ?? "");
            if (fontJsonForList != null && File.Exists(boldFontPath))
            {
                if (boldFontPath == mainFontPath)
                {
                    mainFontBold = mainFont;
                }
                else
                {
                    try
                    {
                        mainFontBold = LoadFontFromFile(boldFontPath, FontSize, io, fontJsonForList);
                    }
                    catch (Exception)
                    {
                        SetupBoldMain(io);
                    }
                }
            }
            else 
            {
                SetupBoldMain(io);
            }
        }
        else 
        {
            SetupFontMain(io);
            SetupBoldMain(io);
        }
    }


    private static void SetupFontMain(ImGuiIOPtr io) 
    {
        //NotoSansMono (main font)
        string regularFontName = "RE4QuadUltimateEditor.Assets.Font.NotoSansMono-Regular.ttf";
        mainFont = LoadFontFromResource(regularFontName, FontSize, io);
    }

    private static void SetupBoldMain(ImGuiIOPtr io) 
    {
        string boldFontName = "RE4QuadUltimateEditor.Assets.Font.NotoSansMono-Bold.ttf";
        mainFontBold = LoadFontFromResource(boldFontName, FontSize, io);
    }


    private static unsafe ImFontPtr LoadFontFromFile(string FilePath, float fontSize, ImGuiIOPtr io, FontJsonForList info)
    {
        byte[] fontData = File.ReadAllBytes(FilePath);

        int dataLength = fontData.Length;
        IntPtr unmanagedPointer = Marshal.AllocHGlobal(dataLength);
        Marshal.Copy(fontData, 0, unmanagedPointer, dataLength);

        ImFontConfigPtr fontConfig = ImGuiNative.ImFontConfig_ImFontConfig();

        fontConfig.FontDataOwnedByAtlas = true;

        ImFontGlyphRangesBuilderPtr builder = new ImFontGlyphRangesBuilderPtr(ImGuiNative.ImFontGlyphRangesBuilder_ImFontGlyphRangesBuilder());
        builder.AddRanges(io.Fonts.GetGlyphRangesDefault());
     
        if (info.TextGlyphRanges != null && info.TextGlyphRanges.Length > 0)
        {
            builder.AddText(info.TextGlyphRanges);
        }
        
        // nota: o ranger 0, 255, na verdade deve começar com 32, 255 se não, não é considerado, e o ranger deve ser em pares de 2, e finalizado com 0
        if (info.UshortGlyphRanges != null && info.UshortGlyphRanges.Length > 0)
        {
            fixed (ushort* ptr = info.UshortGlyphRanges)
            {
                builder.AddRanges((nint)ptr);
            }
        }

        builder.BuildRanges(out ImVector ranges);

        return io.Fonts.AddFontFromMemoryTTF(unmanagedPointer, dataLength, fontSize, fontConfig, ranges.Data);
    }

    private static unsafe ImFontPtr LoadFontFromResource(string resourceName, float fontSize, ImGuiIOPtr io)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();

        using Stream resourceStream = assembly.GetManifestResourceStream(resourceName) ?? throw new ApplicationException($"Error missing resource: {resourceName}");

        byte[] fontData;
        using (MemoryStream ms = new MemoryStream())
        {
            resourceStream.CopyTo(ms);
            fontData = ms.ToArray();
        }

        int dataLength = fontData.Length;
        IntPtr unmanagedPointer = Marshal.AllocHGlobal(dataLength);
        Marshal.Copy(fontData, 0, unmanagedPointer, dataLength);

        ImFontConfigPtr fontConfig = ImGuiNative.ImFontConfig_ImFontConfig();

        fontConfig.FontDataOwnedByAtlas = true;
        return io.Fonts.AddFontFromMemoryTTF(unmanagedPointer, dataLength, fontSize, fontConfig, (nint)null);
    }

    #endregion

    public static SKTypeface skMainFont { get; private set; }
    public static SKTypeface skMainFontBold { get; private set; }

    #region fonts Skia
    public static void SetupSKFonts()
    {
        //NotoSansMono (main font)
        string regularFontName = "RE4QuadUltimateEditor.Assets.Font.NotoSansMono-Regular.ttf";
        string boldFontName = "RE4QuadUltimateEditor.Assets.Font.NotoSansMono-Bold.ttf";

        skMainFont = LoadFontFromResource(regularFontName);
        skMainFontBold = LoadFontFromResource(boldFontName);

    }

    private static SKTypeface LoadFontFromResource(string resourceName)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();

        using Stream stream = assembly.GetManifestResourceStream(resourceName) ?? throw new ApplicationException($"Font not found: {resourceName}");
        stream.Position = 0;

        return SKTypeface.FromStream(stream);
    }
    #endregion

}