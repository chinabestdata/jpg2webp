using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace img2webp
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (!RuntimeGuard.EnsureRuntimeSupported())
            {
                return;
            }

            RunApplication();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void RunApplication()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            EmbeddedDependencyLoader.RegisterAssemblyResolver();
            Application.Run(new MainFrm());
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowFriendlyError(e.Exception);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowFriendlyError(e.ExceptionObject as Exception);
        }

        private static void ShowFriendlyError(Exception ex)
        {
            string detail = ex != null ? ex.Message : "未知错误";
            MessageBox.Show(
                "程序运行遇到异常，请检查运行环境是否完整（需要 .NET Framework 4.7.2+，且临时目录可写）：\n\n" + detail,
                "运行提示",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
