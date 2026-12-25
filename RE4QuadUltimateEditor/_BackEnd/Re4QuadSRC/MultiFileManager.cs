using Archives.AProject;
using GuiControl.Controls.PopupPanel;
using Re4QuadLangSRC;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace Re4QuadSRC
{
    public static class MultiFileManager
    {
        public static void OpenFileIDX(FileInfo info, StreamReader file, ProjectVersion version) 
        {
            Dictionary<string, (int DatID, string FileName)> Arqs = [];

            while (!file.EndOfStream)
            {
                string line = file.ReadLine()?.Trim();

                if (!(string.IsNullOrEmpty(line)
                   || line.StartsWith('#')
                   || line.StartsWith('\\')
                   || line.StartsWith('/')
                   || line.StartsWith(':')
                   || line.StartsWith('!')
                   || line.StartsWith('@')
                ))
                {
                    var split = line.Split([':']);
                    if (split.Length >= 2)
                    {
                        string key = split[0].ToUpperInvariant().Trim();
                        string value = split[1].Trim().Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);

                        if (key.StartsWith("DAT_"))
                        {
                            int datId = int.TryParse(key.Replace("DAT_", ""), out datId) ? datId : int.MaxValue;
                            string fileName = value;
                            string format = Path.GetExtension(value).ToUpperInvariant();

                            if (Arqs.ContainsKey(format))
                            {
                                if (datId < Arqs[format].DatID)
                                {
                                    Arqs[format] = (datId, fileName);
                                }
                            }
                            else 
                            {
                                Arqs.Add(format, (datId, fileName));
                            }
                        }

                    }
                }

            }

            IsRe4VersionBLK OpenIsRe4VersionBLK = IsRe4VersionBLK.NULL;
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.NULL;
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.NULL;
            Endianness OpenIsEndian = Endianness.LittleEndian;

            var project = new ProjectContainer((ProjectOrigin.OpenWithSource, version));

            project.ProjectName = $"Project {info.Name}";
            switch (version)
            {
                case ProjectVersion.BIG_ENDIAN:
                    project.ProjectName += " (BigEndian)";
                    OpenIsRe4VersionBLK = IsRe4VersionBLK.BIG_ENDIAN;
                    OpenIsRe4Version4 = IsRe4Version4.BIG_ENDIAN;
                    OpenIsRe4Version3 = IsRe4Version3.BIG_ENDIAN;
                    OpenIsEndian = Endianness.BigEndian;
                    break;
                case ProjectVersion.V2007_PS2:
                    project.ProjectName += " (2007/PS2)";
                    OpenIsRe4Version4 = IsRe4Version4.V2007PS2;
                    OpenIsRe4Version3 = IsRe4Version3.V2007PS2;
                    break;
                case ProjectVersion.UHD_VR:
                    project.ProjectName += " (UHD/VR)";
                    OpenIsRe4VersionBLK = IsRe4VersionBLK.UHD;
                    OpenIsRe4Version4 = IsRe4Version4.UHD;
                    OpenIsRe4Version3 = IsRe4Version3.UHD_PS4NS;
                    break;
                case ProjectVersion.PS4_NS:
                    project.ProjectName += " (PS4/NS)";
                    OpenIsRe4VersionBLK = IsRe4VersionBLK.PS4NS;
                    OpenIsRe4Version4 = IsRe4Version4.PS4NS;
                    OpenIsRe4Version3 = IsRe4Version3.UHD_PS4NS;
                    break;
            }
            project.ProjectName += $" |{DateTime.Now:HH:mm:ss}|";

            project.FilePathIDX = info.FullName;

            if (Arqs.ContainsKey(".CAM"))
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".CAM"].FileName);
                FileManagementMenu.Open_CAM(fileFullPath, project, OpenIsRe4Version4);
            }

            if (Arqs.ContainsKey(".LIT"))
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".LIT"].FileName);
                FileManagementMenu.Open_LIT(fileFullPath, project, OpenIsRe4Version3);
            }

            if (Arqs.ContainsKey(".ETS"))
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".ETS"].FileName);
                FileManagementMenu.Open_ETS(fileFullPath, project, OpenIsRe4Version3);
            }

            if (Arqs.ContainsKey(".EAR"))
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".EAR"].FileName);
                FileManagementMenu.Open_EAR(fileFullPath, project, OpenIsEndian);
            }

            if (Arqs.ContainsKey(".SAR"))
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".SAR"].FileName);
                FileManagementMenu.Open_SAR(fileFullPath, project, OpenIsEndian);
            }

            if (Arqs.ContainsKey(".AEV"))
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".AEV"].FileName);
                FileManagementMenu.Open_AEV(fileFullPath, project, OpenIsRe4Version4);
            }

            if (Arqs.ContainsKey(".FSE"))
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".FSE"].FileName);
                FileManagementMenu.Open_FSE(fileFullPath, project, OpenIsEndian);
            }

            if (Arqs.ContainsKey(".ESE"))
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".ESE"].FileName);
                FileManagementMenu.Open_ESE(fileFullPath, project, OpenIsRe4Version3);
            }

            if (Arqs.ContainsKey(".BLK") && OpenIsRe4VersionBLK != IsRe4VersionBLK.NULL)
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".BLK"].FileName);
                FileManagementMenu.Open_BLK(fileFullPath, project, OpenIsRe4VersionBLK);
            }

            if (Arqs.ContainsKey(".ITA"))
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".ITA"].FileName);
                FileManagementMenu.Open_ITA(fileFullPath, project, OpenIsRe4Version4);
            }

            if (Arqs.ContainsKey(".DSE"))
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".DSE"].FileName);
                FileManagementMenu.Open_DSE(fileFullPath, project, OpenIsEndian);
            }

            if (Arqs.ContainsKey(".EMI"))
            {
                string fileFullPath = Path.Combine(info.Directory.FullName, Arqs[".EMI"].FileName);
                FileManagementMenu.Open_EMI(fileFullPath, project, OpenIsRe4Version3);
            }

            if (Arqs.ContainsKey(".EFF")) 
            {
                string fileFullPathEFF = Path.Combine(info.Directory.FullName, Arqs[".EFF"].FileName);

                string baseDirectory = Path.GetDirectoryName(fileFullPathEFF);
                string baseFileName = Path.GetFileNameWithoutExtension(fileFullPathEFF);

                string baseDirectoryPath = Path.Combine(baseDirectory, baseFileName);

                string pattern = "^(00)([0-9]{2})$";
                System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(pattern, System.Text.RegularExpressions.RegexOptions.CultureInvariant);

                if (regex.IsMatch(baseFileName))
                {
                    baseDirectoryPath = Path.Combine(baseDirectory, baseFileName + "_EFF");
                }


                if (OpenIsEndian == Endianness.BigEndian)
                {
                    string effBlobPath = Path.Combine(baseDirectoryPath, $"{baseFileName}.EFFBLOBBIG");
                    FileManagementMenu.Open_EFFBLOBBIG(effBlobPath, project);
                }
                else 
                {
                    string effBlobPath = Path.Combine(baseDirectoryPath, $"{baseFileName}.EFFBLOB");
                    FileManagementMenu.Open_EFFBLOB(effBlobPath, project);
                }
               
            }

            SceneManager.SelectedProject = project;
            SceneManager.ProjectsDic.Add(project.ProjectID, project);
        }

        public static void Project_Repack_SelectedProject() 
        {
            RepackingPopup.ShowRepackingPopup = true;
            ToMakeThread(_Repack_SelectedProject);
        }

        public static void Project_Repack_AllProjects()
        {
            RepackingPopup.ShowRepackingPopup = true;
            ToMakeThread(_Repack_AllProjects);
        }

        private static void ToMakeThread(Action ToDo)
        {
            Action<Action> act = (Action a) => {
                
                void b() 
                {
                    ToDo?.Invoke();
                    a?.Invoke();
                };

                Thread thread = new Thread(b);
                thread.IsBackground = true;
                thread.Start();
            };
            RepackingPopup.StaticToAction(act);
        }

        private static void _Repack_SelectedProject()
        {
            string WineExecutable = null;
            string WinePrefix = null;

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) && ValidateWine(out WineExecutable, out WinePrefix) == false) { return; }

            Repack_One_Project(SceneManager.SelectedProject, WineExecutable, WinePrefix);
        }

        private static void _Repack_AllProjects() 
        {
            string WineExecutable = null;
            string WinePrefix = null;

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) && ValidateWine(out WineExecutable, out WinePrefix) == false) { return; }

            foreach (var item in SceneManager.ProjectsDic)
            {
                Repack_One_Project(item.Value, WineExecutable, WinePrefix);
            }
        }

 
        private static void Repack_One_Project(ProjectContainer project, string WineExecutable, string WinePrefix) 
        {
            lock (RepackingPopup.RepakingLog)
            {
                RepackingPopup.RepakingLog.Add($"{LangText.Repacking_popup_Text_Preparing_to_repack_the_project} {project.ProjectName}");
            }

            if (project.ProjectType.Origin == ProjectOrigin.NewEmptyProject || project.ProjectType.Version == ProjectVersion.ALL_VERSION)
            {
                lock (RepackingPopup.RepakingLog)
                {
                    RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_Projects_of_the_type_NewEmptyProject_cannot_be_repacked);
                }
                return;
            }
     
            string EFF_TOOL1 = null;
            string EFF_TOOL2 = null;
            string UDASDAT_TOOL = null;

            if (project.ProjectType.Version == ProjectVersion.BIG_ENDIAN)
            {
                if (File.Exists(Globals.RE4_PS3X360_EFF_SPLIT) && Globals.RE4_PS3X360_EFF_SPLIT.EndsWith(".EXE", StringComparison.OrdinalIgnoreCase))
                {
                    EFF_TOOL1 = Globals.RE4_PS3X360_EFF_SPLIT;
                }
                else
                {
                    lock (RepackingPopup.RepakingLog)
                    {
                        RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_The_program_does_not_exist.Replace("{PROGRAM}", "RE4_PS3X360_EFF_SPLIT"));
                    }
                }

                if (File.Exists(Globals.RE4_GCWII_EFF_SPLIT) && Globals.RE4_GCWII_EFF_SPLIT.EndsWith(".EXE", StringComparison.OrdinalIgnoreCase))
                {
                    EFF_TOOL2 = Globals.RE4_GCWII_EFF_SPLIT;
                }
                else
                {
                    lock (RepackingPopup.RepakingLog)
                    {
                        RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_The_program_does_not_exist.Replace("{PROGRAM}", "RE4_GCWII_EFF_SPLIT"));
                    }
                }

                if (File.Exists(Globals.RE4_DASYZ2_TOOL) && Globals.RE4_DASYZ2_TOOL.EndsWith(".EXE", StringComparison.OrdinalIgnoreCase))
                {
                    UDASDAT_TOOL = Globals.RE4_DASYZ2_TOOL;
                }
                else 
                {
                    lock (RepackingPopup.RepakingLog)
                    {
                        RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_The_program_does_not_exist.Replace("{PROGRAM}", "RE4_DASYZ2_TOOL"));
                        RepackingPopup.RepakingLog.Add($"{LangText.Repacking_popup_Text_Without_this_program} {project.ProjectName}");
                    }
                    return;
                }
            }
            else if (project.ProjectType.Version == ProjectVersion.V2007_PS2)
            {
                if (File.Exists(Globals.RE4_2007PS2_EFF_SPLIT) && Globals.RE4_2007PS2_EFF_SPLIT.EndsWith(".EXE", StringComparison.OrdinalIgnoreCase))
                {
                    EFF_TOOL1 = Globals.RE4_2007PS2_EFF_SPLIT;
                }
                else
                {
                    lock (RepackingPopup.RepakingLog)
                    {
                        RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_The_program_does_not_exist.Replace("{PROGRAM}", "RE4_2007PS2_EFF_SPLIT"));
                    }
                }

                if (File.Exists(Globals.JADERLINK_DATUDAS_TOOL) && Globals.JADERLINK_DATUDAS_TOOL.EndsWith(".EXE", StringComparison.OrdinalIgnoreCase))
                {
                    UDASDAT_TOOL = Globals.JADERLINK_DATUDAS_TOOL;
                }
                else
                {
                    lock (RepackingPopup.RepakingLog)
                    {
                        RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_The_program_does_not_exist.Replace("{PROGRAM}", "JADERLINK_DATUDAS_TOOL"));
                        RepackingPopup.RepakingLog.Add($"{LangText.Repacking_popup_Text_Without_this_program} {project.ProjectName}");
                    }
                    return;
                }
            }
            else if (project.ProjectType.Version == ProjectVersion.PS4_NS)
            {
                if (File.Exists(Globals.RE4_PS4NS_EFF_SPLIT) && Globals.RE4_PS4NS_EFF_SPLIT.EndsWith(".EXE", StringComparison.OrdinalIgnoreCase))
                {
                    EFF_TOOL1 = Globals.RE4_PS4NS_EFF_SPLIT;
                }
                else
                {
                    lock (RepackingPopup.RepakingLog)
                    {
                        RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_The_program_does_not_exist.Replace("{PROGRAM}", "RE4_PS4NS_EFF_SPLIT"));
                    }
                }

                if (File.Exists(Globals.JADERLINK_DATUDAS_TOOL) && Globals.JADERLINK_DATUDAS_TOOL.EndsWith(".EXE", StringComparison.OrdinalIgnoreCase))
                {
                    UDASDAT_TOOL = Globals.JADERLINK_DATUDAS_TOOL;
                }
                else
                {
                    lock (RepackingPopup.RepakingLog)
                    {
                        RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_The_program_does_not_exist.Replace("{PROGRAM}", "JADERLINK_DATUDAS_TOOL"));
                        RepackingPopup.RepakingLog.Add($"{LangText.Repacking_popup_Text_Without_this_program} {project.ProjectName}");
                    }
                    return;
                }
            }
            else if (project.ProjectType.Version == ProjectVersion.UHD_VR)
            {

                if (File.Exists(Globals.RE4_UHD_EFF_SPLIT) && Globals.RE4_UHD_EFF_SPLIT.EndsWith(".EXE", StringComparison.OrdinalIgnoreCase))
                {
                    EFF_TOOL1 = Globals.RE4_UHD_EFF_SPLIT;
                }
                else
                {
                    lock (RepackingPopup.RepakingLog)
                    {
                        RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_The_program_does_not_exist.Replace("{PROGRAM}", "RE4_UHD_EFF_SPLIT"));
                    }
                }

                if (project.FilePathIDX.EndsWith(".IDXRE4VRDAS", StringComparison.OrdinalIgnoreCase)) //RE4 OG VR
                {
                    if (File.Exists(Globals.RE4_VR_OG_NEWDAS_TOOL) && Globals.RE4_VR_OG_NEWDAS_TOOL.EndsWith(".EXE", StringComparison.OrdinalIgnoreCase))
                    {
                        UDASDAT_TOOL = Globals.RE4_VR_OG_NEWDAS_TOOL;
                    }
                    else
                    {
                        lock (RepackingPopup.RepakingLog)
                        {
                            RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_The_program_does_not_exist.Replace("{PROGRAM}", "RE4_VR_OG_NEWDAS_TOOL"));
                            RepackingPopup.RepakingLog.Add($"{LangText.Repacking_popup_Text_Without_this_program} {project.ProjectName}");
                        }
                        return;
                    }
                }
                else // UHD UDAS
                {
                    if (File.Exists(Globals.JADERLINK_DATUDAS_TOOL) && Globals.JADERLINK_DATUDAS_TOOL.EndsWith(".EXE", StringComparison.OrdinalIgnoreCase))
                    {
                        UDASDAT_TOOL = Globals.JADERLINK_DATUDAS_TOOL;
                    }
                    else
                    {
                        lock (RepackingPopup.RepakingLog)
                        {
                            RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_The_program_does_not_exist.Replace("{PROGRAM}", "JADERLINK_DATUDAS_TOOL"));
                            RepackingPopup.RepakingLog.Add($"{LangText.Repacking_popup_Text_Without_this_program} {project.ProjectName}");
                        }
                        return;
                    }
                }
            }


            // pega os arquivos EFF pra fazer o repack.

            string[] EFF_IDX = [];
            if (project.FilePathEFFBLOB != null)
            {
                try
                {
                    string baseDirectory = Path.GetDirectoryName(Path.GetDirectoryName(project.FilePathEFFBLOB));
                    string baseFileName = Path.GetFileNameWithoutExtension(project.FilePathEFFBLOB);
                    EFF_IDX = Directory.GetFiles(baseDirectory, baseFileName + ".*").Where(a => a.EndsWith("_EFF_SPLIT", StringComparison.OrdinalIgnoreCase)).ToArray();
                }
                catch (Exception ex)
                {
                    lock (RepackingPopup.RepakingLog)
                    {
                        RepackingPopup.RepakingLog.Add(LangText.Repacking_popup_Text_Error_retrieving_the_file_for_the_EFF_repack);
                        RepackingPopup.RepakingLog.Add(ex.ToString());
                    }
                }
            }
            

            if (EFF_TOOL1 != null)
            {
                foreach (var eff_idx in EFF_IDX)
                {
                    RepackEFF(EFF_TOOL1, eff_idx, WineExecutable, WinePrefix);
                }
            }

            if (EFF_TOOL2 != null)
            {
                foreach (var eff_idx in EFF_IDX)
                {
                    RepackEFF(EFF_TOOL2, eff_idx, WineExecutable, WinePrefix);
                }
            }

            // faz repack do IDXJ, IDXBIG ou IDXRE4VRDAS
            if (UDASDAT_TOOL != null) { RepackUDASDAT(UDASDAT_TOOL, project.FilePathIDX, WineExecutable, WinePrefix); }
           
            lock (RepackingPopup.RepakingLog)
            {
                RepackingPopup.RepakingLog.Add($"{LangText.Repacking_popup_Text_Repack_completed_successfully} {project.ProjectName}");
            }
        }

        private static string ValidatePathToTools(string path) 
        {
            return path.StartsWith('/') ? "Z:" + path.Replace("/", "\\") : path;
        }

        private static void RepackEFF(string EXE_TOOL, string FileToRepack, string WineExecutable, string WinePrefix) 
        {
            if (FileToRepack.EndsWith("_EFF_SPLIT", StringComparison.OrdinalIgnoreCase))
            {
                string file = ValidatePathToTools(FileToRepack);
                lock (RepackingPopup.RepakingLog)
                {
                    RepackingPopup.RepakingLog.Add($"File: {file}");
                }
                ExecuteExternalExe(EXE_TOOL, $"-bat \"{file}\"", WineExecutable, WinePrefix);
            }
        }

        private static void RepackUDASDAT(string EXE_TOOL, string FileToRepack, string WineExecutable, string WinePrefix) 
        {
            string file = ValidatePathToTools(FileToRepack);
            lock (RepackingPopup.RepakingLog)
            {
                RepackingPopup.RepakingLog.Add($"File: {file}");
            }
            ExecuteExternalExe(EXE_TOOL, $"-bat \"{file}\"", WineExecutable, WinePrefix);
        }

        private static bool ValidateWine(out string WineExecutable, out string WinePrefix) 
        {
            WineExecutable = Globals.WineExecutable;
            WinePrefix = GetAbsolutePrefix(Globals.WinePrefix);

            if (!File.Exists(WineExecutable) && WineExecutable != "wine")
            {
                lock (RepackingPopup.RepakingLog)
                {
                    RepackingPopup.RepakingLog.Add($"{LangText.Repacking_popup_Text_Wine_file_does_not_exist} {WineExecutable}");
                }
                return false;
            }

            if (!Directory.Exists(WinePrefix) && WinePrefix.Length > 0)
            {
                lock (RepackingPopup.RepakingLog)
                {
                    RepackingPopup.RepakingLog.Add($"{LangText.Repacking_popup_Text_WinePrefix_directory_does_not_exist} {WinePrefix}");
                }
                return false;
            }

            if (WinePrefix.Length > 0 && !File.Exists(Path.Combine(WinePrefix, "system.reg")))
            {
                RepackingPopup.RepakingLog.Add($"{LangText.Repacking_popup_Text_WinePrefix_directory_not_valid_Wine_directory} {WinePrefix}");
                return false;
            }

            return true;
        }

        private static void ExecuteExternalExe(string exePath, string arguments, string WineExecutable, string WinePrefix)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                // No Windows, executa direto
                startInfo.FileName = exePath;
                startInfo.Arguments = arguments;
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                // No Linux, chama o wine e passa o exe como parâmetro
                if (WinePrefix != null && WinePrefix.Length > 0) { try { startInfo.EnvironmentVariables["WINEPREFIX"] = WinePrefix; } catch (Exception) { } }
                startInfo.FileName = WineExecutable;
                startInfo.Arguments = $"\"{exePath}\" {arguments}";
            }

            startInfo.WorkingDirectory = AppContext.BaseDirectory;

            // Configurações para capturar a saída do console
            startInfo.UseShellExecute = false;        // Necessário para redirecionar streams
            startInfo.RedirectStandardOutput = true;  // Captura o texto de saída
            startInfo.RedirectStandardError = true;   // Captura erros
            startInfo.CreateNoWindow = true;          // Não abre uma janela externa

            try
            {
                using (Process process = Process.Start(startInfo)!)
                {
                    process.ErrorDataReceived += (sender, e) => {
                        if (e.Data != null)
                        {
                            lock (RepackingPopup.RepakingLog)
                            {
                                RepackingPopup.RepakingLog.Add($"!> {e.Data}");
                            }
                        }
                    };

                    process.OutputDataReceived += (sender, e) => {
                        if (e.Data != null)
                        {
                            lock (RepackingPopup.RepakingLog)
                            {
                                RepackingPopup.RepakingLog.Add($"> {e.Data}");
                            }
                        }
                    };

                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();

                    process.WaitForExit();
                }
            }
            catch (Exception ex)
            {
                lock (RepackingPopup.RepakingLog)
                {
                    RepackingPopup.RepakingLog.Add($"{LangText.Repacking_popup_Text_Error_while_running} {ex.Message}");
                }
            }
        }

        private static string GetAbsolutePrefix(string inputPath)
        {
            if (string.IsNullOrWhiteSpace(inputPath)) { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".wine"); }

            if (inputPath.StartsWith("~", StringComparison.OrdinalIgnoreCase))
            {
                // Substitui o ~ pelo caminho real da Home do usuário (/home/usuario)
                string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                return inputPath.Replace("~", home);
            }

            // Se for um caminho absoluto (/home/...), retorna como está
            return Path.GetFullPath(inputPath);
        }

    }
}
