# How Building Release

Go to the project folder, open a CMD, and use the commands below:
<br>Note: You must have .NET 10 installed on your PC;
<br>You might need to download the NuGet dependencies first, in case you haven't opened the project in Visual Studio yet.

## Linux

To compile for Linux, use the command below:
```
dotnet publish -c Release -r linux-x64 
```
It will create a file named "RE4QuadUltimateEditor" in .\RE4QuadUltimateEditor\bin\Release\net10.0\linux-x64\publish
<br> And depending on the 'DLLs' that will come along with it:
<br> libSkiaSharp.so
<br> libcimgui.so
<br> libglfw.so.3
<br>This is the program for the Linux version; just open it on a Linux system—dotnet is already included.

## Windows

To compile for Windows, use the command below:
```
dotnet publish -c Release -r win-x64 
```
There will be a file named "RE4QuadUltimateEditor.exe" in ./RE4QuadUltimateEditor\bin\Release\net10.0\win-x64\publish
<br>It also has .NET included in the .exe;
<br>It will depend on the following DLLs:
<br>cimgui.dll
<br>glfw3.dll
<br>libSkiaSharp.dll


## Wine (Linux)

To get this working in Wine, you must place the following DLLs in the same folder as the executable for the program to open:

cimgui.dll
<br>glfw3.dll
<br>libSkiaSharp.dll

These are native files, and Wine cannot locate them when they are embedded within the program's executable.

Note: Previously, I was compiling the DLLs into the executable, but since they ended up being created in a different folder, I decided to keep them as separate, standalone files in the folder instead.