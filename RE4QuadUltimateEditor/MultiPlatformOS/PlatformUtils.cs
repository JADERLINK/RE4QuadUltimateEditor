using System;
using System.Runtime.InteropServices;

namespace MultiPlatformOS
{
    public static class PlatformUtils
    {
        public static PlaformOS GetPlaformOS {
            get {
                if (_plaformOS == null)
                {
                    bool isWine = IsRunningUnderWine();
                    bool isLinux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
                    bool IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

                    if (isWine)
                    {
                        _plaformOS = PlaformOS.Wine;
                    }
                    else if (isLinux)
                    {
                        _plaformOS = PlaformOS.Linux;
                    }
                    else if (IsWindows)
                    {
                        _plaformOS = PlaformOS.Windows;
                    }
                }
                return _plaformOS.Value;
            }
        }

        private static PlaformOS? _plaformOS = null;
        private static string _infoPlaformOS = null;

        public static string GetInfoPlaformOS { 
            get {
                if (_infoPlaformOS == null)
                {
                    if (GetPlaformOS != PlaformOS.Wine)
                    {
                        _infoPlaformOS = GetOSInfo() + " + " + GetRuntimeInfo();
                    }
                    else 
                    {
                        _infoPlaformOS = "Wine Version: " + (GetWineVersion() ?? "???") + " + " + GetOSInfo() + " + " + GetRuntimeInfo();
                    }
                }
                return _infoPlaformOS;
            } 
       
        }

        public static string DisplayPlaformOS() 
        {
            return _plaformOS switch
            {
                PlaformOS.Windows => "Windows",
                PlaformOS.Linux => "Linux",
                PlaformOS.Wine => "Wine",
                _ => "Unknown",
            };
        }

        private static string GetRuntimeInfo()
        {
            return ".NET " + Environment.Version.ToString();
        }

        private static string GetOSInfo()
        {
            string os = Environment.OSVersion.ToString();

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return "Windows - " + os;
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                return "Linux - " + os;
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "macOS - " + os;

            return "Another - " + os;
        }

        private static bool IsRunningUnderWine()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) { return false; }
            
            try
            {
                // Procura a DLL ntdll que é sobrescrita no Wine
                nint hModule = GetModuleHandle("ntdll.dll");
                if (hModule == nint.Zero) { return false; }

                nint procAddr = GetProcAddress(hModule, "wine_get_version");
                return procAddr != nint.Zero;
            }
            catch
            {
                return false;
            }
        }

        private static string GetWineVersion()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return null;

            try
            {
                nint ntdll = LoadLibrary("ntdll.dll");
                if (ntdll != nint.Zero)
                {
                    nint proc = GetProcAddress(ntdll, "wine_get_version");
                    if (proc != nint.Zero)
                    {
                        WineGetVersionDelegate func = (WineGetVersionDelegate)Marshal.GetDelegateForFunctionPointer(proc, typeof(WineGetVersionDelegate));
                        return func();
                    }
                }
            }
            catch { }

            return null;
        }

        private delegate string WineGetVersionDelegate();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern nint LoadLibrary(string dllToLoad);


        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern nint GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern nint GetProcAddress(nint hModule, string lpProcName);
    }

    public enum PlaformOS : byte 
    {
        Unknown = 0,
        Windows = 1,
        Linux = 2,
        Wine = 3,
    }

}
