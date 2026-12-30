using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace img2webp
{
    /// <summary>
    /// 在加载依赖库前检查系统运行环境（仅使用 .NET 4.0 基础 API，确保低版本环境也能弹出友好引导）。
    /// </summary>
    internal static class RuntimeGuard
    {
        // .NET Framework 4.7.2 对应的官方注册表 Release 最小版本号
        private const int MinNet472Release = 461808;
        private const string OfficialDownloadPageUrl = "https://dotnet.microsoft.com/zh-cn/download/dotnet-framework/net48";
        private const string DirectWebInstallerUrl = "https://go.microsoft.com/fwlink/?linkid=2088631";

        /// <summary>
        /// 检查系统是否具备 .NET Framework 4.7.2 及以上运行环境；若缺失则引导用户下载安装。
        /// </summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool EnsureRuntimeSupported()
        {
            int release = GetNet4xReleaseNumber();
            if (release >= MinNet472Release)
            {
                return true;
            }

            string detectedText = DescribeNetVersion(release);
            string message = string.Format(
                "运行本程序需要 Microsoft .NET Framework 4.7.2 或更高版本。\n" +
                "当前检测到的运行环境：{0}\n\n" +
                "点击【是】将为您打开微软官方下载页面（推荐安装 .NET Framework 4.8，约 1MB 在线安装包），安装完成后重新打开本程序即可使用。\n\n" +
                "官方下载页：{1}",
                detectedText,
                OfficialDownloadPageUrl);

            DialogResult choice = MessageBox.Show(
                message,
                "缺少运行环境 - 需要安装 .NET Framework",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button1);

            if (choice == DialogResult.Yes)
            {
                OpenDownloadUrl(OfficialDownloadPageUrl);
            }

            return false;
        }

        /// <summary>
        /// 判断指定 Release 数值是否满足最低要求（用于测试与诊断）。
        /// </summary>
        public static bool IsReleaseSupported(int release)
        {
            return release >= MinNet472Release;
        }

        /// <summary>
        /// 返回易于阅读的 .NET 版本描述。
        /// </summary>
        public static string DescribeNetVersion(int release)
        {
            if (release <= 0) return "未检测到 .NET Framework 4.5+";
            if (release >= 533320) return ".NET Framework 4.8.1 或更高";
            if (release >= 528040) return ".NET Framework 4.8";
            if (release >= 461808) return ".NET Framework 4.7.2";
            if (release >= 461308) return ".NET Framework 4.7.1";
            if (release >= 460798) return ".NET Framework 4.7";
            if (release >= 394802) return ".NET Framework 4.6.2";
            if (release >= 394254) return ".NET Framework 4.6.1";
            if (release >= 393295) return ".NET Framework 4.6";
            if (release >= 379893) return ".NET Framework 4.5.2";
            if (release >= 378675) return ".NET Framework 4.5.1";
            if (release >= 378389) return ".NET Framework 4.5";
            return "低于 .NET Framework 4.5（Release=" + release + "）";
        }

        internal static int GetNet4xReleaseNumber()
        {
            try
            {
                RegistryView view = IntPtr.Size == 8 ? RegistryView.Registry64 : RegistryView.Registry32;
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                using (RegistryKey ndpKey = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full"))
                {
                    if (ndpKey == null)
                    {
                        return 0;
                    }

                    object releaseValue = ndpKey.GetValue("Release");
                    if (releaseValue is int)
                    {
                        return (int)releaseValue;
                    }

                    int parsed;
                    if (releaseValue != null && int.TryParse(releaseValue.ToString(), out parsed))
                    {
                        return parsed;
                    }
                }
            }
            catch
            {
                // 注册表读取异常时返回 0 触发友好引导，避免直接崩溃。
            }

            return 0;
        }

        private static void OpenDownloadUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch
            {
                try
                {
                    Process.Start(url);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "未能自动打开浏览器，请手动复制以下网址到浏览器下载：\n\n" +
                        url + "\n\n或微软在线安装包直链：\n" + DirectWebInstallerUrl +
                        "\n\n错误详情：" + ex.Message,
                        "请手动打开下载链接",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }
    }
}
