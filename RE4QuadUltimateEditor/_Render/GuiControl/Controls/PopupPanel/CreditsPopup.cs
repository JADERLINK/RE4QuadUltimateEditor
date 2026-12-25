using Archives.Others;
using GuiControl.Utility;
using ImGuiNET;
using MultiPlatformOS;
using OpenTK.Graphics.OpenGL4;
using Re4QuadUtils;

namespace GuiControl.Controls.PopupPanel
{
    public static class CreditsPopup
    {
        public static bool ShowCreditsPopup = false;

        public static void Draw()
        {
            if (ShowCreditsPopup)
            {
                RenderCreditsPopup();
            }
        }

        private static void RenderCreditsPopup()
        {
            TinyUtf16 refText = new TinyUtf16();

            static void CloseThisPopup()
            {
                ShowCreditsPopup = false;
                ImGui.CloseCurrentPopup();
            }

            var popupId = "Credits###Credits";
            if (!ImGui.IsPopupOpen(popupId)) { ImGui.OpenPopup(popupId); }

            //center window
            SysVector2 center = ImGui.GetMainViewport().GetCenter();
            ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new SysVector2(0.5f, 0.5f));

            var WindowViewport = ImGui.GetWindowViewport().Size;
            SysVector2 size = new SysVector2(UtilityFont.AverageFontWidth * 88, UtilityFont.FontSize * 32);
            if (size.X > WindowViewport.X) { size.X = WindowViewport.X - 4; }
            if (size.Y > WindowViewport.Y) { size.Y = WindowViewport.Y - 4; }

            //size
            ImGui.SetNextWindowSize(size, ImGuiCond.Always);

            bool IsOpen = true;

            ImGui.PushFont(UtilityFont.mainFontBold);
            bool IsPopupModalOpen = ImGui.BeginPopupModal(popupId, ref IsOpen, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.Modal);
            ImGui.PopFont();

            if (IsOpen == false) { CloseThisPopup(); }

            if (IsPopupModalOpen)
            {
                var initialCursor = ImGui.GetCursorPosY();
                ImGui.SetCursorPosY(initialCursor - 5);

                _Tabs();

                ImGui.SetCursorPosX(size.X - (UtilityFont.AverageFontWidth * 18) - 9);
                ImGui.SetCursorPosY(initialCursor - 7);
                ImGui.PushFont(UtilityFont.mainFontBold);
                if (ImGui.Button("Close", new SysVector2(UtilityFont.AverageFontWidth * 18, 0)) || (ImGui.IsKeyPressed(ImGuiKey.Escape)))
                {
                    CloseThisPopup();
                }
                ImGui.PopFont();

                ImGui.EndPopup();
            }



        }

        private static void _Tabs()
        {
            if (ImGui.BeginTabBar("CreditsTabs"))
            {
                if (ImGui.BeginTabItem("Main / Thanks###CreditsTab1"))
                {
                    ImGui.SetCursorPosY(ImGui.GetCursorPosY() - 5);
                    _Tab1();
                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem("Libs / Third Party###CreditsTab2"))
                {
                    ImGui.SetCursorPosY(ImGui.GetCursorPosY() - 5);
                    _Tab2();
                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem("Licenses###CreditsTab3"))
                {
                    ImGui.SetCursorPosY(ImGui.GetCursorPosY() - 5);
                    _Tab3();
                    ImGui.EndTabItem();
                }

                ImGui.EndTabBar();

            }
        }

        private static void PutLink(string url)
        {
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() - ImGui.GetStyle().ItemSpacing.X);
            ImGui.TextLink(url);
            if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
            {
                OpenLink.To(url);
            }
        }

        private static void AltLink(string linkText, string realUrl)
        {
            ImGui.TextLink(linkText);
            if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
            {
                OpenLink.To(realUrl);
            }
        }

        private static void TextAndLink(string text, string url)
        {
            ImGui.Text(text);
            ImGui.SameLine();
            PutLink(url);
        }

        private static void SelectableText(string selectableText, string fakeLabel)
        {
            ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, SysVector2.Zero);
            ImGui.PushStyleColor(ImGuiCol.Border, SysVector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.FrameBg, SysVector4.Zero);

            ImGui.SetCursorPosX(ImGui.GetCursorPosX() - ImGui.GetStyle().ItemSpacing.X);
            ImGui.PushItemWidth(ImGui.CalcTextSize(selectableText).X);
            ImGui.InputText(fakeLabel, ref selectableText, (uint)selectableText.Length, ImGuiInputTextFlags.ReadOnly);
            ImGui.PopItemWidth();

            ImGui.PopStyleColor(2);
            ImGui.PopStyleVar(1);
        }

        private static void TextAndSelectableText(string text, string selectableText, string fakeLabel)
        {
            ImGui.Text(text);
            ImGui.SameLine();
            SelectableText(selectableText, fakeLabel);
        }

        private static void _Tab1()
        {
            ImGui.BeginChild("Credits___Scroll1", new SysVector2(-1, -1), ImGuiChildFlags.Borders, ImGuiWindowFlags.HorizontalScrollbar);

            ImGui.PushFont(UtilityFont.mainFontBold);
            ImGui.Text("Project Links:");
            ImGui.PopFont();

            ImGui.Spacing();

            TextAndLink("Project Repository (Github):", "https://github.com/JADERLINK/RE4QuadUltimateEditor");
            TextAndLink("To donate to JADERLINK go to:", "https://jaderlink.github.io/Donate/");

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();


            ImGui.PushFont(UtilityFont.mainFontBold);
            ImGui.Text("Authors:");
            ImGui.PopFont();

            ImGui.Spacing();

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "Main-Author: JADERLINK");
            TextAndLink("Blog Link:", "https://jaderlink.blogspot.com");
            TextAndLink("GitHub:", "https://github.com/JADERLINK");
            TextAndLink("Youtube:", "https://www.youtube.com/@JADERLINK");
            TextAndSelectableText("Contact:", "jaderlinkproject@gmail.com", "##emailJader");

            ImGui.Spacing();

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "Co-Author: Renzk");
            TextAndLink("Site:", "https://renzk.dev");
            TextAndLink("GitHub:", "https://github.com/r3nzk");
            TextAndLink("Youtube:", "https://www.youtube.com/@Renzk");
            TextAndSelectableText("Contact:", "renzkeditor@gmail.com", "##emailRenzk");


            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();
            ImGui.Spacing();

            ImGui.PushFont(UtilityFont.mainFontBold);
            ImGui.Text("Thanks:");
            ImGui.PopFont();
            ImGui.Text("Thank you for helping me, directly or indirectly.");

            ImGui.Spacing();
            ImGui.Spacing();
            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "Zatarita");
            ImGui.TextDisabled("Research, Documentation and code ideas.");
            AltLink("Remod User: zatarita", "https://residentevilmodding.boards.net/user/29688");

            ImGui.Spacing();
            ImGui.Spacing();
            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "Mariokart64n  (Data)");
            ImGui.TextDisabled("Research, Documentation and code ideas.");
            AltLink("Remod User: mariokart64n", "https://residentevilmodding.boards.net/user/473");
            AltLink("Youtube: @mariokart64n", "https://www.youtube.com/@mariokart64n");

            ImGui.Spacing();
            ImGui.Spacing();
            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "Mr. Curious");
            ImGui.TextDisabled("Research and Documentation.");
            AltLink("Remod User: Mr. Curious", "https://residentevilmodding.boards.net/user/5592");
            AltLink("Youtube: @MrCuriousModding", "https://www.youtube.com/@MrCuriousModding");
            AltLink("RE4UHD Tutorials by Mr. Curious", "https://docs.google.com/document/d/1XWXl8naf8NZhV0k56cdAPYTOobgOcmVtHN1QYQnC7mA/edit");

            ImGui.Spacing();
            ImGui.Spacing();
            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "Son of Persia");
            ImGui.TextDisabled("Research and another tool maker.");
            AltLink("Remod User: Son of Persia", "https://residentevilmodding.boards.net/user/987");
            AltLink("RE4UHD Toolset by Son of Persia", "https://residentevilmodding.boards.net/thread/9780/2018-re4uhd-toolset-persia-released");

            ImGui.Spacing();
            ImGui.Spacing();
            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "HardRain");
            ImGui.TextDisabled("Research, Documentation and another tool maker.");
            AltLink("Remod User: HardRain", "https://residentevilmodding.boards.net/user/26610");
            AltLink("Youtube: @HardRainModder", "https://www.youtube.com/@HardRainModder");

            ImGui.Spacing();
            ImGui.Spacing();
            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "Futon");
            ImGui.TextDisabled("Research and Documentation.");
            AltLink("Remod User: Futon", "https://residentevilmodding.boards.net/user/11703");
            AltLink("Youtube: @FutonGama", "https://www.youtube.com/@FutonGama");

            ImGui.Spacing();
            ImGui.Spacing();
            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "Re-Play games");
            ImGui.TextDisabled("Research and Documentation.");
            AltLink("Remod User: Re-Play games", "https://residentevilmodding.boards.net/user/5390");
            AltLink("Youtube: @REPlaygames", "https://www.youtube.com/@REPlaygames");

            ImGui.Spacing();
            ImGui.Spacing();
            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "DarthxVoid");
            ImGui.TextDisabled("Research and Documentation.");
            AltLink("Remod User: darthxvoid", "https://residentevilmodding.boards.net/user/32724");

            ImGui.Spacing();
            ImGui.Spacing();

            ImGui.EndChild();
        }
        
        private static void _Tab2()
        {
            ImGui.BeginChild("Credits___Scroll2", new SysVector2(-1, -1), ImGuiChildFlags.Borders, ImGuiWindowFlags.HorizontalScrollbar);

            ImGui.PushFont(UtilityFont.mainFontBold);
            ImGui.Text("Licence List");
            ImGui.PopFont();
            ImGui.Text("List of the program's licenses and dependencies (DLLs and code-embedded components)");

            ImGui.Text(string.Empty);

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "** ZNativePickerDialogZ **");
            ImGui.Text("DLL: ZNativePickerDialogZ");
            ImGui.Text("What it does: Used for save/open/select-folder dialog windows.");
            ImGui.Text("License: MIT License - Copyright (c) oDevJader");
            AltLink("[Licence Link]##1", "https://github.com/oDevJader/ZNativePickerDialogZ/blob/main/License.md");
            AltLink("Source code: https://github.com/oDevJader/ZNativePickerDialogZ", "https://github.com/oDevJader/ZNativePickerDialogZ");

            ImGui.Text(string.Empty);

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "** SkiaSharp **");
            ImGui.Text("DLL: SkiaSharp, SkiaSharp.NativeAssets.*");
            ImGui.Text("What it does: Image editing; used to generate text for the background of the screen.");
            ImGui.Text("License: MIT License - Copyright (c) 2015-2016 Xamarin, Inc. Copyright (c) 2017-2018 Microsoft Corporation.");
            AltLink("[Licence Link]##2", "https://github.com/mono/SkiaSharp/blob/main/LICENSE.txt");
            AltLink("Source code: https://github.com/mono/SkiaSharp", "https://github.com/mono/SkiaSharp");

            ImGui.Text(string.Empty);

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "** StbImageSharp **");
            ImGui.Text("What it does: Image loading; used to load TGA files.");
            ImGui.Text("DLL: StbImageSharp");
            ImGui.Text("License: Public Domain");
            AltLink("Source code: https://github.com/StbSharp/StbImageSharp", "https://github.com/StbSharp/StbImageSharp");

            ImGui.Text(string.Empty);

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "** Twizzle.ImGui-Bundle.NET **");
            ImGui.Text("What it does: DEAR IMGUI");
            ImGui.Text("DLL: Twizzle.ImGui-Bundle.NET");
            ImGui.Text("License: MIT License - Copyright (c) 2017 Eric Mellino and ImGui.NET contributors");
            AltLink("[Licence Link]##3", "https://github.com/JoeTwizzle/ImGui.NET/blob/docking/LICENSE");
            AltLink("Source code: https://github.com/JoeTwizzle/ImGui.NET", "https://github.com/JoeTwizzle/ImGui.NET");

            ImGui.Text(string.Empty);

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "** OpenTK **");
            ImGui.Text("What it does: OpenGL");
            ImGui.Text("DLL: OpenTK, OpenTK.*");
            ImGui.Text("License: MIT License - Copyright (c) 2006-2019 Stefanos Apostolopoulos for the Open Toolkit project.");
            AltLink("[Licence Link]##4", "https://github.com/opentk/opentk/blob/master/LICENSE.md");
            AltLink("Source code: https://github.com/opentk/opentk", "https://github.com/opentk/opentk");

            ImGui.Text(string.Empty);

            ImGui.PushFont(UtilityFont.mainFontBold);
            ImGui.Text("The items listed below are all included in the code");
            ImGui.PopFont();

            ImGui.Text(string.Empty);

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "** DDSReaderSharp **");
            ImGui.Text("What it does: decodes DDS");
            ImGui.Text("In: _MODEL_VIEWER/DDS_LIB");
            AltLink("[Licence Link]##5", "https://github.com/ALEXGREENALEX/DDSReaderSharp/blob/master/LICENSE");
            AltLink("Source code: https://github.com/ALEXGREENALEX/DDSReaderSharp", "https://github.com/ALEXGREENALEX/DDSReaderSharp");

            ImGui.Text(string.Empty);

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "** ScarletLibrary **");
            ImGui.Text("What it does: decodes GNF/DDS");
            ImGui.Text("In: _MODEL_VIEWER/ScarletLibrary");
            AltLink("[Licence Link]##6", "https://github.com/xdanieldzd/Scarlet/blob/master/LICENSE.md");
            AltLink("Source code: https://github.com/xdanieldzd/Scarlet", "https://github.com/xdanieldzd/Scarlet");

            ImGui.Text(string.Empty);

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "** JADERLINK_MODEL_WIEWER **");
            ImGui.Text("What it does: It contains the code to decode the RE4 3D models");
            ImGui.Text("In: _MODEL_VIEWER/*");
            AltLink("[Licence Link]##7", "https://github.com/JADERLINK/JADERLINK_MODEL_VIEWER/blob/main/LICENSE");
            AltLink("Source code: https://github.com/JADERLINK/JADERLINK_MODEL_VIEWER", "https://github.com/JADERLINK/JADERLINK_MODEL_VIEWER");

            ImGui.Text(string.Empty);

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "** ImGui.NET_OpenTK_Sample **");
            ImGui.Text("What it does: What it does: implements the ImGui backend in OpenTK");
            ImGui.Text("In: _Render/MainGui/Backends");
            ImGui.Text("License: MIT License - Copyright (c) 2025 Julius Häger");
            AltLink("Source code: https://github.com/NogginBops/ImGui.NET_OpenTK_Sample", "https://github.com/NogginBops/ImGui.NET_OpenTK_Sample");


            ImGui.Text(string.Empty);

            ImGui.TextColored(OtkColor4.Teal.ColorToSysVector4(), "** NotoSansMono **");
            ImGui.Text("What it does: Font used in the program");
            ImGui.Text("Copyright 2022 The Noto Project Authors (https://github.com/notofonts)");
            ImGui.Text("This Font Software is licensed under the SIL Open Font License, Version 1.1. This license is available with a FAQ at: https://scripts.sil.org/OFL");
            AltLink("Source code: https://github.com/notofonts", "https://github.com/notofonts");
            AltLink("https://fonts.google.com/noto", "https://fonts.google.com/noto");

            ImGui.Text(string.Empty);

            ImGui.EndChild();
        }
       
        private unsafe static void _Tab3()
        {

#region LICENSES
var LICENSES =
"""
MIT License

Copyright (c) 2026 JADERLINK feat. Renzk

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM,
DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE
OR OTHER DEALINGS IN THE SOFTWARE.
                
-------------------------------------------------------------------------------------------

https://github.com/JADERLINK/Re4QuadNewAge/blob/main/LICENSE
https://github.com/JADERLINK/Re4QuadExtremeEditor/blob/main/LICENSE

MIT License

Copyright (c) 2022 JADERLINK
https://github.com/JADERLINK/Re4QuadExtremeEditor

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

-------------------------------------------------------------------------------------------

https://github.com/JADERLINK/JADERLINK_MODEL_VIEWER/blob/main/LICENSE

MIT License

Copyright (c) 2024 JADERLINK

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

-------------------------------------------------------------------------------------------

https://github.com/JoeTwizzle/ImGui.NET
https://www.nuget.org/packages/Twizzle.ImGui-Bundle.NET
The MIT License (MIT)

Copyright (c) 2017 Eric Mellino and ImGui.NET contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

-------------------------------------------------------------------------------------------

https://github.com/opentk/opentk/blob/master/LICENSE.md
https://www.nuget.org/packages/OpenTK

# MIT License

Copyright (c) 2006-2019 Stefanos Apostolopoulos for the Open Toolkit project.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

- The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

- THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

#### Third party licenses may be applicable. These have been disclosed in [THIRD_PARTIES.md](THIRD_PARTIES.md)

-------------------------------------------------------------------------------------------

https://github.com/opentk/opentk/blob/master/THIRD_PARTIES.md

# Third parties

## OpenEXR

> OpenTK.Half offers Half-to-Single and Single-to-Half conversions based on OpenEXR source code, 
which is covered by the following license:

Copyright (c) 2002, Industrial Light & Magic, a division of Lucas Digital Ltd. LLC. All rights reserved.

Redistribution and use in source and binary forms, with or without modification, are permitted provided 
that the following conditions are met:
* Redistributions of source code must retain the above copyright notice, this list of conditions and the 
following disclaimer.
* Redistributions in binary form must reproduce the above copyright notice, this list of conditions and 
the following disclaimer in the documentation and/or other materials provided with the distribution.
* Neither the name of Industrial Light & Magic nor the names of its contributors may be used to endorse 
or promote products derived from this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED 
WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A 
PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR 
ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT 
LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS 
INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR 
TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF 
ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

-------------------------------------------------------------------------------------------

https://github.com/mono/SkiaSharp/blob/main/LICENSE.txt
https://www.nuget.org/packages/SkiaSharp
Copyright (c) 2015-2016 Xamarin, Inc.
Copyright (c) 2017-2018 Microsoft Corporation.

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of
the Software, and to permit persons to whom the Software is furnished to do so,
subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR 
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS
FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR
COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER
IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN
CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

-------------------------------------------------------------------------------------------

https://github.com/StbSharp/StbImageSharp
https://www.nuget.org/packages/StbImageSharp
License: Public Domain

-------------------------------------------------------------------------------------------

https://github.com/NogginBops/ImGui.NET_OpenTK_Sample

MIT License

Copyright (c) 2025 Julius Häger

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

-------------------------------------------------------------------------------------------

https://github.com/ALEXGREENALEX/DDSReaderSharp
https://gitlab.com/Alex_Green/DDSReaderSharp

https://github.com/ALEXGREENALEX/DDSReaderSharp/blob/master/DDSReaderSharpTest/DDSReaderSharp.cs

MIT License

Copyright (c) 2017 DDSReaderSharp

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

-------------------------------------------------------------------------------------------

https://github.com/xdanieldzd/Scarlet

Scarlet License
===============
The MIT License (MIT)

Copyright (c) 2016 xdaniel (Daniel R.) / DigitalZero Domain

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

-------------------------------------------------------------------------------------------

https://github.com/DavidSM64/Quad64/blob/master/LICENSE

MIT License

Copyright (c) 2017 David Benepe

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

-------------------------------------------------------------------------------------------

https://github.com/oDevJader/ZNativePickerDialogZ/blob/main/License.md

The MIT License (MIT)

Copyright (c) oDevJader / ZNativePickerDialogZ
Copyright (c) AvaloniaUI All Rights Reserved
Copyright (c) Jonathan Pobst / Modern.Forms
Copyright (c) Modern.WindowKit / Modern.WindowKit.Backend.Mac
Copyright (c) .NET Foundation and Contributors All Rights Reserved


Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the Software), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, andor sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED AS IS, WITHOUT WARRANTY OF ANY KIND,
EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM,
DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE
OR OTHER DEALINGS IN THE SOFTWARE.

-------------------------------------------------------------------------------------------

https://fonts.google.com/noto/specimen/Noto+Sans+Mono/license

Noto Sans Mono

License
Copyright 2022 The Noto Project Authors (https://github.com/notofonts/latin-greek-cyrillic)
This Font Software is licensed under the SIL Open Font License, Version 1.1 . This license 
is copied below, and is also available with a FAQ at: https://openfontlicense.org

SIL OPEN FONT LICENSE Version 1.1 - 26 February 2007

PREAMBLE
The goals of the Open Font License (OFL) are to stimulate worldwide development of collaborative 
font projects, to support the font creation efforts of academic and linguistic communities, and 
to provide a free and open framework in which fonts may be shared and improved in partnership 
with others.

The OFL allows the licensed fonts to be used, studied, modified and redistributed freely as long 
as they are not sold by themselves. The fonts, including any derivative works, can be bundled, 
embedded, redistributed and/or sold with any software provided that any reserved names are not 
used by derivative works. The fonts and derivatives, however, cannot be released under any other 
type of license. The requirement for fonts to remain under this license does not apply to any 
document created using the fonts or their derivatives.

DEFINITIONS
"Font Software" refers to the set of files released by the Copyright Holder(s) under this license 
and clearly marked as such. This may include source files, build scripts and documentation.

"Reserved Font Name" refers to any names specified as such after the copyright statement(s).

"Original Version" refers to the collection of Font Software components as distributed by the 
Copyright Holder(s).
"Modified Version" refers to any derivative made by adding to, deleting, or substituting -- in part 
or in whole -- any of the components of the Original Version, by changing formats or by porting 
the Font Software to a new environment.

"Author" refers to any designer, engineer, programmer, technical writer or other person who 
contributed to the Font Software.

PERMISSION & CONDITIONS
Permission is hereby granted, free of charge, to any person obtaining a copy of the Font Software, 
to use, study, copy, merge, embed, modify, redistribute, and sell modified and unmodified copies 
of the Font Software, subject to the following conditions:

Neither the Font Software nor any of its individual components, in Original or Modified Versions, 
may be sold by itself.
Original or Modified Versions of the Font Software may be bundled, redistributed and/or sold with 
any software, provided that each copy contains the above copyright notice and this license. These 
can be included either as stand-alone text files, human-readable headers or in the appropriate 
machine-readable metadata fields within text or binary files as long as those fields can be easily 
viewed by the user.
No Modified Version of the Font Software may use the Reserved Font Name(s) unless explicit written 
permission is granted by the corresponding Copyright Holder. This restriction only applies to the 
primary font name as presented to the users.
The name(s) of the Copyright Holder(s) or the Author(s) of the Font Software shall not be used to 
promote, endorse or advertise any Modified Version, except to acknowledge the contribution(s) of 
the Copyright Holder(s) and the Author(s) or with their explicit written permission.
The Font Software, modified or unmodified, in part or in whole, must be distributed entirely under 
this license, and must not be distributed under any other license. The requirement for fonts to 
remain under this license does not apply to any document created using the Font Software.
TERMINATION
This license becomes null and void if any of the above conditions are not met.

DISCLAIMER
THE FONT SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING 
BUT NOT LIMITED TO ANY WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND 
NONINFRINGEMENT OF COPYRIGHT, PATENT, TRADEMARK, OR OTHER RIGHT. IN NO EVENT SHALL THE COPYRIGHT 
HOLDER BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, INCLUDING ANY GENERAL, SPECIAL, 
INDIRECT, INCIDENTAL, OR CONSEQUENTIAL DAMAGES, WHETHER IN AN ACTION OF CONTRACT, TORT OR 
OTHERWISE, ARISING FROM, OUT OF THE USE OR INABILITY TO USE THE FONT SOFTWARE OR FROM OTHER 
DEALINGS IN THE FONT SOFTWARE.

These fonts are licensed under the Open Font License.

You can use them in your products & projects – print or digital, commercial or otherwise.

This isn't legal advice, please consider consulting a lawyer and see the full license for 
all details.

"""u8;

#endregion

            ImGui.BeginChild("Credits___Scroll3", new SysVector2(-1, -1), ImGuiChildFlags.Borders, ImGuiWindowFlags.HorizontalScrollbar);

            fixed (byte* buf = LICENSES)
            {
                ImGuiNative.igTextUnformatted(buf, buf + LICENSES.Length);
            }

            ImGui.EndChild();

        }


    }

}

namespace RE4QuadUltimateEditor
{
    public static class Credits
    {
        /// <summary>
        /// versão do programa
        /// </summary>
        private const string VERSION = "V.1.3.0 (Early Access)";

        /// <summary>
        /// Titulo do programa que aparece na barra de tarefa
        /// </summary>
        public const string ProgramTitle = $"RE4 QUAD ULTIMATE EDITOR | {VERSION} | YOUTUBE.COM/@JADERLINK";

        public const string Advertisement_Re4Quad_Version = $"Re4 Quad Ultimate Editor {VERSION}";
        public const string Advertisement_Tool_Created_By = "Tool created by: JADERLINK feat. Renzk";
        public const string Advertisement_Subscribe_channel_Youtube = "Subscribe on my channel: youtube.com/@JADERLINK";
        public const string Advertisement_Subscribe_channel = "Subscribe on my channel:";
        public const string Advertisement_Youtube_JADERLINK = "youtube.com/@JADERLINK";
        public const string Advertisement_Donate = "Donate: jaderlink.github.io/Donate";
        public const string AdRootBar = "Subscribe on my channel: youtube.com/@JADERLINK  |  Donate: jaderlink.github.io/Donate";

        private static string GLGetStringStringNameVersion = null;
        private static string GLGetStringStringNameShadingLanguageVersion = null;
        public static void EmptySelectionCredits()
        {
            GLGetStringStringNameVersion ??= GL.GetString(StringName.Version);
            GLGetStringStringNameShadingLanguageVersion ??= GL.GetString(StringName.ShadingLanguageVersion);

            ImGui.PushFont(UtilityFont.mainFontBold);
            ImGui.Text("Infos:");
            ImGui.PopFont();
            ImGui.Text($"Re4 Quad Ultimate Editor {VERSION}");
            ImGui.Text((new TinyUtf16() + "OpenGL Version: " + GLGetStringStringNameVersion).Text);
            ImGui.Text((new TinyUtf16() + "Shading Language Version: " + GLGetStringStringNameShadingLanguageVersion).Text);
            ImGui.Text((new TinyUtf16() + "Info PlaformOS: " + PlatformUtils.GetInfoPlaformOS).Text);
            ImGui.Text((new TinyUtf16() + "Detected PlaformOS: " + PlatformUtils.DisplayPlaformOS()).Text);
            ImGui.Text(string.Empty);
            ImGui.PushFont(UtilityFont.mainFontBold);
            ImGui.Text("Credits:");
            ImGui.PopFont();
            ImGui.Text("Tool created by: JADERLINK feat. Renzk");
            ImGui.Text("Youtube JADERLINK: https://www.youtube.com/@JADERLINK");
            ImGui.Text("Youtube Renzk: https://www.youtube.com/renzk");
            ImGui.Text("GitHub JADERLINK: https://github.com/JADERLINK");
            ImGui.Text("GitHub Renzk: https://github.com/r3nzk");
            ImGui.Text("Blog: https://jaderlink.blogspot.com");
            ImGui.Text("Donate: https://jaderlink.github.io/Donate");
            ImGui.Spacing();
        }
    }

}