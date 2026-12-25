using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Windowing.Desktop;
using System;
using System.IO;

namespace RE4QuadUltimateEditor
{
    static class Program
    {
        /// <summary>
        /// Ativa funções de desenvolvedor (desativar para build de Release)
        /// </summary>
        public const bool DEV_MODE = false;

        /// <summary>
        /// Permite mover as subjanelas para fora da janela principal, pode estar lagando, e o fundo da janela principal não renderiza.
        /// </summary>
        public const bool HasFlagImGuiConfigFlagsViewportsEnable = false;

        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
            System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.InvariantCulture;
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = System.Globalization.CultureInfo.InvariantCulture;

            GLFWProvider.SetErrorCallback((errorCode, description) =>
            {
                if (errorCode == ErrorCode.CursorUnavailable
                 || description.Contains("Failed to open clipboard")
                 || description.Contains("Failed to convert clipboard")
                 || description.Contains("No clipboard data available")
                 || description.Contains("X11: Failed to convert selection to string")
                 )
                {
                    return;
                }

                // Apenas logue o erro em vez de deixar o OpenTK lançar uma exceção
                Console.WriteLine($"GLFW Error ({errorCode}): {description}");
            });

            // Configurar manipuladores globais de exceção
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            try
            {
                InitProg.Start();
            }
            catch (Exception ex)
            {
                HandleException(ex, "Exception Error");
            }
            // Não tem como capturar a System.ObjectDisposedException
            // Essa Exception é gerada quando o openGL é de uma versão não suportada pelo programa
            // O try catch impede do windows gerar um "CrashDumps"
        }

        // Manipulador para exceções não tratadas de threads não-UI
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                HandleException(ex, "General Error");
            }
        }

        // Método para lidar com exceções
        private static void HandleException(Exception ex, string context)
        {
            string message = $"{context}: {ex.Message}\nAn unexpected error occurred, the program may not work correctly from now on.\n{ex}";
            Console.WriteLine(message);
            try { File.WriteAllText($"log-{DateTime.Now:yyyy-MM-dd-HH-mm-ss-FFFFF}.txt", message); } catch{ }
        }
    }
}
