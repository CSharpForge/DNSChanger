using System;
using System.Threading;
using System.Windows.Forms;
using DNSChanger.Dns;

namespace DNSChanger
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        private static int Main(string[] args)
        {
            // The elevated copy started for one DNS change: do it and exit, no window.
            if (ElevatedHelper.IsHelperCall(args))
                return ElevatedHelper.Run(args);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Show a message instead of the crash dialog if something unexpected goes wrong.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            Application.Run(new MainForm());
            return 0;
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowUnexpectedError(e.Exception);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowUnexpectedError(e.ExceptionObject as Exception);
        }

        private static void ShowUnexpectedError(Exception ex)
        {
            MessageBox.Show(
                "Something went wrong.\n\n" + (ex != null ? ex.Message : "Unknown error."),
                "CSharpForge DNS Changer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
