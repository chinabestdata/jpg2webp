using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using ImageMagick;

namespace img2webp
{
    /// <summary>
    /// 负责从内嵌压缩资源按需加载托管程序集与当前架构所需的原生动态库，实现单文件运行。
    /// </summary>
    internal static class EmbeddedDependencyLoader
    {
        private const string NativeVersionTag = "13.5.0";
        private const string ResourcePrefix = "img2webp.deps.";
        private static int _resolverRegistered;
        private static int _nativePrepared;

        /// <summary>
        /// 注册托管程序集解析回调（必须在引用 ImageMagick 类型前调用）。
        /// </summary>
        public static void RegisterAssemblyResolver()
        {
            if (Interlocked.Exchange(ref _resolverRegistered, 1) != 0)
            {
                return;
            }

            AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
        }

        /// <summary>
        /// 确保当前进程架构对应的 Magick.Native 动态库可用并指向其目录。
        /// </summary>
        public static void EnsureNativeLibraryReady()
        {
            if (Interlocked.Exchange(ref _nativePrepared, 1) != 0)
            {
                return;
            }

            string nativeDllName = GetNativeLibraryFileName();
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            if (File.Exists(Path.Combine(baseDir, nativeDllName)))
            {
                return;
            }

            string resourceName = ResourcePrefix + nativeDllName + ".gz";
            string[] candidateDirs = new[]
            {
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "img2webp",
                    "native",
                    NativeVersionTag),
                Path.Combine(
                    Path.GetTempPath(),
                    "img2webp",
                    "native",
                    NativeVersionTag)
            };

            Exception lastError = null;
            foreach (string cacheDir in candidateDirs)
            {
                try
                {
                    Directory.CreateDirectory(cacheDir);
                    string targetPath = Path.Combine(cacheDir, nativeDllName);
                    string markerPath = targetPath + ".ready";

                    using (Stream compressedStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
                    {
                        if (compressedStream == null)
                        {
                            return;
                        }

                        if (!IsNativeCacheValid(targetPath, markerPath))
                        {
                            ExtractAtomically(compressedStream, targetPath, markerPath);
                        }
                    }

                    ApplyNativeDirectory(cacheDir);
                    return;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                }
            }

            if (lastError != null)
            {
                throw new InvalidOperationException(
                    "无法解压或加载图像处理引擎 (" + nativeDllName + ")，请检查磁盘权限或杀毒软件拦截：" + lastError.Message,
                    lastError);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ApplyNativeDirectory(string cacheDir)
        {
            MagickNET.SetNativeLibraryDirectory(cacheDir);
        }

        private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            AssemblyName requested = new AssemblyName(args.Name);
            string resourceName = ResourcePrefix + requested.Name + ".dll.gz";

            using (Stream compressedStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (compressedStream == null)
                {
                    return null;
                }

                using (var gzip = new GZipStream(compressedStream, CompressionMode.Decompress))
                using (var ms = new MemoryStream())
                {
                    gzip.CopyTo(ms);
                    return Assembly.Load(ms.ToArray());
                }
            }
        }

        private static string GetNativeLibraryFileName()
        {
            if (!Environment.Is64BitProcess)
            {
                return "Magick.Native-Q8-x86.dll";
            }

            string procArch = Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE");
            if (string.Equals(procArch, "ARM64", StringComparison.OrdinalIgnoreCase))
            {
                return "Magick.Native-Q8-arm64.dll";
            }

            return "Magick.Native-Q8-x64.dll";
        }

        private static bool IsNativeCacheValid(string targetPath, string markerPath)
        {
            if (!File.Exists(targetPath) || !File.Exists(markerPath))
            {
                return false;
            }

            long expectedLength;
            if (!long.TryParse(File.ReadAllText(markerPath).Trim(), out expectedLength))
            {
                return false;
            }

            return new FileInfo(targetPath).Length == expectedLength;
        }

        private static void ExtractAtomically(Stream compressedStream, string targetPath, string markerPath)
        {
            using (var mutex = new Mutex(false, "Local\\img2webp_native_extract_" + NativeVersionTag))
            {
                bool acquired = false;
                try
                {
                    acquired = mutex.WaitOne(TimeSpan.FromSeconds(15));
                }
                catch (AbandonedMutexException)
                {
                    acquired = true;
                }

                try
                {
                    if (IsNativeCacheValid(targetPath, markerPath))
                    {
                        return;
                    }

                    string tempPath = targetPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
                    long writtenBytes;
                    using (var gzip = new GZipStream(compressedStream, CompressionMode.Decompress))
                    using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        gzip.CopyTo(fs);
                        fs.Flush();
                        writtenBytes = fs.Length;
                    }

                    if (File.Exists(targetPath))
                    {
                        File.Delete(targetPath);
                    }

                    File.Move(tempPath, targetPath);
                    File.WriteAllText(markerPath, writtenBytes.ToString());
                }
                finally
                {
                    if (acquired)
                    {
                        mutex.ReleaseMutex();
                    }
                }
            }
        }
    }
}
