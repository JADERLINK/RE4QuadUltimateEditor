using GuiControl.Controls;
using MainGui.Backends;
using ZNativePickerDialogZ.PickerDialog;
using RE4QuadUltimateEditor;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace FilePicker
{
    public static class UseFilePicker 
    {
        public static bool BlockMainWindow { get; private set; } = false;

        private static void SetBlockMainWindow(bool value) 
        {
            BlockMainWindow = value;
            ImguiImplOpenTK4.HideShowWindowOnInguiNoRender(InitProg.MyMainWindow);
        }

        public static void OpenFileDialog(OpenFileDialog openFileDialog, Action callback)
        {
            if (BlockMainWindow == false)
            {
                SetBlockMainWindow(true);
                new Thread(() =>
                {
                    new InitOpenFileDialog(openFileDialog, callback);
                }).Start();
            }
        }

        public static void SaveFileDialog(SaveFileDialog saveFileDialog, Action callback)
        {
            if (BlockMainWindow == false)
            {
                SetBlockMainWindow(true);
                new Thread(() =>
                {
                    new InitSaveFileDialog(saveFileDialog, callback);
                }).Start();
            }
        }

        private class InitOpenFileDialog
        {
            OpenFileDialog openFileDialog;
            Action callback;

            public InitOpenFileDialog(OpenFileDialog openFileDialog, Action callback)
            {
                this.openFileDialog = openFileDialog;
                this.callback = callback;

                startOpenDialog();
            }

            private void startOpenDialog()
            {
                try
                {
                    UseOpenDialogAsync().Wait();
                }
                catch (Exception ex)
                {
                    ConsoleLog.Add(ex);
                }
                SetBlockMainWindow(false);
            }

            private async Task UseOpenDialogAsync()
            {
                if ((await openFileDialog.ShowDialog()) == DialogResult.OK)
                {
                    callback();
                }
            }

        }

        private class InitSaveFileDialog
        {
            SaveFileDialog saveFileDialog;
            Action callback;

            public InitSaveFileDialog(SaveFileDialog saveFileDialog, Action callback)
            {
                this.saveFileDialog = saveFileDialog;
                this.callback = callback;

                startOpenDialog();
            }

            private void startOpenDialog()
            {
                try
                {
                    UseSaveDialogAsync().Wait();
                }
                catch (Exception ex)
                {
                    ConsoleLog.Add(ex);
                }
                SetBlockMainWindow(false);
            }

            private async Task UseSaveDialogAsync()
            {
                if ((await saveFileDialog.ShowDialog()) == DialogResult.OK)
                {
                    callback();
                }
            }
        }

        //-----------------------------------
        public static void OpenFileDialog<T>(OpenFileDialog openFileDialog, Action<T> callback, T value)
        {
            if (BlockMainWindow == false)
            {
                SetBlockMainWindow(true);
                new Thread(() =>
                {
                    new InitOpenFileDialog<T>(openFileDialog, callback, value);
                }).Start();
            }
        }

        public static void SaveFileDialog<T>(SaveFileDialog saveFileDialog, Action<T> callback, T value)
        {
            if (BlockMainWindow == false)
            {
                SetBlockMainWindow(true);
                new Thread(() =>
                {
                    new InitSaveFileDialog<T>(saveFileDialog, callback, value);
                }).Start();
            }
        }

        private class InitOpenFileDialog<T>
        {
            OpenFileDialog openFileDialog;
            Action<T> callback;
            T value;

            public InitOpenFileDialog(OpenFileDialog openFileDialog, Action<T> callback, T value)
            {
                this.openFileDialog = openFileDialog;
                this.callback = callback;
                this.value = value;

                startOpenDialog();    
            }

            private void startOpenDialog()
            {
                try
                {
                    UseOpenDialogAsync().Wait();
                }
                catch (Exception ex)
                {
                    ConsoleLog.Add(ex);
                }
                SetBlockMainWindow(false);
            }

            private async Task UseOpenDialogAsync()
            {
                if ((await openFileDialog.ShowDialog()) == DialogResult.OK)
                {
                    callback(value);
                }
            }

        }

        private class InitSaveFileDialog<T>
        {
            SaveFileDialog saveFileDialog;
            Action<T> callback;
            T value;

            public InitSaveFileDialog(SaveFileDialog saveFileDialog, Action<T> callback, T value)
            {
                this.saveFileDialog = saveFileDialog;
                this.callback = callback;
                this.value = value;

                startOpenDialog();
            }

            private void startOpenDialog()
            {
                try
                {
                    UseSaveDialogAsync().Wait();
                }
                catch (Exception ex)
                {
                    ConsoleLog.Add(ex);
                }
                SetBlockMainWindow(false);
            }

            private async Task UseSaveDialogAsync()
            {
                if ((await saveFileDialog.ShowDialog()) == DialogResult.OK)
                {
                    callback(value);
                }
            }
        }

        public static void FolderBrowserDialog(FolderBrowserDialog folderBrowserDialog, Action callback) 
        {
            if (BlockMainWindow == false)
            {
                SetBlockMainWindow(true);
                new Thread(() =>
                {
                    new InitFolderBrowserDialog(folderBrowserDialog, callback);
                }).Start();
            }
        }

        private class InitFolderBrowserDialog
        {
            FolderBrowserDialog folderBrowserDialog;
            Action callback;

            public InitFolderBrowserDialog(FolderBrowserDialog folderBrowserDialog, Action callback)
            {
                this.folderBrowserDialog = folderBrowserDialog;
                this.callback = callback;

                startFolderBrowserDialog();
            }

            private void startFolderBrowserDialog()
            {
                try
                {
                    UseFolderBrowserDialogAsync().Wait();
                }
                catch (Exception ex)
                {
                    ConsoleLog.Add(ex);
                }
                SetBlockMainWindow(false);
            }

            private async Task UseFolderBrowserDialogAsync()
            {
                if ((await folderBrowserDialog.ShowDialog()) == DialogResult.OK)
                {
                    callback();
                }
            }
        }

    }


}
