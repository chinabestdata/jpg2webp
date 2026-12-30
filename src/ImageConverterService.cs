using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ImageMagick;

namespace img2webp
{
    /// <summary>
    /// 表示单个待转换的图片任务。
    /// </summary>
    public sealed class ConversionItem
    {
        public ConversionItem(string inputPath, string outputPath)
        {
            InputPath = inputPath;
            OutputPath = outputPath;
        }

        public string InputPath { get; private set; }
        public string OutputPath { get; private set; }
    }

    /// <summary>
    /// 批量转换进度报告。
    /// </summary>
    public sealed class ConversionProgress
    {
        public int ProcessedCount { get; set; }
        public int TotalCount { get; set; }
        public string CurrentFile { get; set; }
        public int SuccessCount { get; set; }
        public int SkippedCount { get; set; }
        public int FailedCount { get; set; }
        public int DeletedCount { get; set; }
    }

    /// <summary>
    /// 单文件转换错误信息。
    /// </summary>
    public sealed class ConversionError
    {
        public ConversionError(string inputPath, string message)
        {
            InputPath = inputPath;
            Message = message;
        }

        public string InputPath { get; private set; }
        public string Message { get; private set; }
    }

    /// <summary>
    /// 整体转换结果汇总。
    /// </summary>
    public sealed class ConversionResult
    {
        public ConversionResult()
        {
            Errors = new List<ConversionError>();
        }

        public int TotalCount { get; set; }
        public int SuccessCount { get; set; }
        public int SkippedCount { get; set; }
        public int FailedCount { get; set; }
        public int DeletedCount { get; set; }
        public bool Cancelled { get; set; }
        public List<ConversionError> Errors { get; private set; }
    }

    /// <summary>
    /// 封装图片扫描、路径解析和格式转换逻辑。
    /// </summary>
    public static class ImageConverterService
    {
        public const string PathSeparator = "|";

        static ImageConverterService()
        {
            EmbeddedDependencyLoader.EnsureNativeLibraryReady();
        }

        private static readonly HashSet<string> SupportedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff", ".webp", ".ico", ".jfif", ".heic", ".avif"
        };

        /// <summary>
        /// 获取目标格式对应的标准文件扩展名。
        /// </summary>
        public static string GetTargetExtension(MagickFormat targetFormat)
        {
            switch (targetFormat)
            {
                case MagickFormat.WebP:
                    return ".webp";
                case MagickFormat.Jpg:
                case MagickFormat.Jpeg:
                    return ".jpg";
                default:
                    throw new ArgumentOutOfRangeException("targetFormat", "不支持的目标图片格式。");
            }
        }

        /// <summary>
        /// 将文本框或拖拽输入的路径文本拆分为规范化路径列表。
        /// </summary>
        public static List<string> ParseSourceInputs(string rawInputText)
        {
            var results = new List<string>();
            if (string.IsNullOrWhiteSpace(rawInputText))
            {
                return results;
            }

            string[] parts = rawInputText.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in parts)
            {
                string trimmed = part.Trim().Trim('"');
                if (!string.IsNullOrWhiteSpace(trimmed))
                {
                    results.Add(trimmed);
                }
            }

            return results;
        }

        /// <summary>
        /// 根据用户选择的单个/多个文件或整个目录构建转换任务列表。
        /// </summary>
        public static List<ConversionItem> BuildConversionTasks(
            string rawInputText,
            string outputDirectory,
            MagickFormat targetFormat,
            bool includeSubdirectories)
        {
            List<string> inputs = ParseSourceInputs(rawInputText);
            if (inputs.Count == 0)
            {
                throw new InvalidOperationException("请先选择图片文件或目录！");
            }

            string normalizedOutputDir = string.IsNullOrWhiteSpace(outputDirectory)
                ? null
                : Path.GetFullPath(outputDirectory.Trim().Trim('"'));

            string targetExt = GetTargetExtension(targetFormat);
            var tasks = new List<ConversionItem>();
            var seenInputs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string input in inputs)
            {
                string fullInput = Path.GetFullPath(input);
                if (Directory.Exists(fullInput))
                {
                    CollectDirectoryTasks(
                        fullInput,
                        normalizedOutputDir,
                        targetExt,
                        includeSubdirectories,
                        seenInputs,
                        tasks);
                }
                else if (File.Exists(fullInput))
                {
                    AddTaskIfUnique(
                        fullInput,
                        ComputeOutputPathForFile(fullInput, null, normalizedOutputDir, targetExt),
                        seenInputs,
                        tasks);
                }
                else
                {
                    throw new FileNotFoundException("找不到指定的路径：" + input, input);
                }
            }

            return tasks;
        }

        private static void CollectDirectoryTasks(
            string rootDirectory,
            string normalizedOutputDir,
            string targetExt,
            bool includeSubdirectories,
            HashSet<string> seenInputs,
            List<ConversionItem> tasks)
        {
            // 若输出目录位于源目录内部，扫描时跳过输出目录以防重复处理生成文件。
            bool skipOutputSubtree = !string.IsNullOrEmpty(normalizedOutputDir)
                && IsSubPathOf(normalizedOutputDir, rootDirectory)
                && !PathsEqual(normalizedOutputDir, rootDirectory);

            foreach (string filePath in EnumerateFilesSafely(rootDirectory, includeSubdirectories, skipOutputSubtree ? normalizedOutputDir : null))
            {
                string ext = Path.GetExtension(filePath);
                if (!SupportedExtensions.Contains(ext))
                {
                    continue;
                }

                // 目录批量转换时跳过已是目标格式的图片，避免无意义重编码或覆盖源文件。
                if (ext.Equals(targetExt, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string outputPath = ComputeOutputPathForFile(filePath, rootDirectory, normalizedOutputDir, targetExt);
                AddTaskIfUnique(filePath, outputPath, seenInputs, tasks);
            }
        }

        private static void AddTaskIfUnique(
            string inputPath,
            string outputPath,
            HashSet<string> seenInputs,
            List<ConversionItem> tasks)
        {
            if (seenInputs.Add(inputPath))
            {
                tasks.Add(new ConversionItem(inputPath, outputPath));
            }
        }

        private static string ComputeOutputPathForFile(
            string inputFile,
            string sourceRootDirectory,
            string normalizedOutputDir,
            string targetExt)
        {
            string baseName = Path.GetFileNameWithoutExtension(inputFile) + targetExt;
            if (string.IsNullOrEmpty(normalizedOutputDir))
            {
                return Path.Combine(Path.GetDirectoryName(inputFile), baseName);
            }

            if (!string.IsNullOrEmpty(sourceRootDirectory))
            {
                string fileDir = Path.GetDirectoryName(inputFile);
                string relativeDir = GetRelativeDirectory(sourceRootDirectory, fileDir);
                if (!string.IsNullOrEmpty(relativeDir))
                {
                    return Path.Combine(normalizedOutputDir, relativeDir, baseName);
                }
            }

            return Path.Combine(normalizedOutputDir, baseName);
        }

        private static IEnumerable<string> EnumerateFilesSafely(
            string rootDirectory,
            bool includeSubdirectories,
            string excludedDirectory)
        {
            var pendingDirs = new Stack<string>();
            pendingDirs.Push(rootDirectory);

            while (pendingDirs.Count > 0)
            {
                string currentDir = pendingDirs.Pop();
                if (!string.IsNullOrEmpty(excludedDirectory) && PathsEqual(currentDir, excludedDirectory))
                {
                    continue;
                }

                string[] files = null;
                try
                {
                    files = Directory.GetFiles(currentDir);
                }
                catch (UnauthorizedAccessException)
                {
                }
                catch (IOException)
                {
                }

                if (files != null)
                {
                    Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                    foreach (string file in files)
                    {
                        yield return file;
                    }
                }

                if (!includeSubdirectories)
                {
                    continue;
                }

                string[] subDirs = null;
                try
                {
                    subDirs = Directory.GetDirectories(currentDir);
                }
                catch (UnauthorizedAccessException)
                {
                }
                catch (IOException)
                {
                }

                if (subDirs != null)
                {
                    Array.Sort(subDirs, StringComparer.OrdinalIgnoreCase);
                    for (int i = subDirs.Length - 1; i >= 0; i--)
                    {
                        pendingDirs.Push(subDirs[i]);
                    }
                }
            }
        }

        private static string GetRelativeDirectory(string baseDir, string targetDir)
        {
            string normalizedBase = Path.GetFullPath(baseDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string normalizedTarget = Path.GetFullPath(targetDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            if (PathsEqual(normalizedBase, normalizedTarget))
            {
                return string.Empty;
            }

            string prefix = normalizedBase + Path.DirectorySeparatorChar;
            if (normalizedTarget.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return normalizedTarget.Substring(prefix.Length);
            }

            return string.Empty;
        }

        private static bool IsSubPathOf(string candidateChild, string parent)
        {
            string childNorm = Path.GetFullPath(candidateChild).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string parentNorm = Path.GetFullPath(parent).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return childNorm.StartsWith(parentNorm, StringComparison.OrdinalIgnoreCase);
        }

        private static bool PathsEqual(string left, string right)
        {
            string normLeft = Path.GetFullPath(left).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string normRight = Path.GetFullPath(right).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return string.Equals(normLeft, normRight, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 在后台异步执行所有图片格式转换任务。
        /// </summary>
        public static Task<ConversionResult> ConvertAllAsync(
            IReadOnlyList<ConversionItem> tasks,
            MagickFormat targetFormat,
            bool overwriteExisting,
            IProgress<ConversionProgress> progress,
            CancellationToken cancellationToken,
            bool deleteSourceOnSuccess = false)
        {
            return Task.Run(() =>
            {
                var result = new ConversionResult { TotalCount = tasks.Count };

                for (int i = 0; i < tasks.Count; i++)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        result.Cancelled = true;
                        break;
                    }

                    ConversionItem item = tasks[i];
                    try
                    {
                        if (PathsEqual(item.InputPath, item.OutputPath) || (!overwriteExisting && File.Exists(item.OutputPath)))
                        {
                            result.SkippedCount++;
                        }
                        else
                        {
                            ConvertSingleImage(item.InputPath, item.OutputPath, targetFormat);
                            result.SuccessCount++;

                            if (deleteSourceOnSuccess && !PathsEqual(item.InputPath, item.OutputPath))
                            {
                                TryDeleteSourceFile(item.InputPath, item.OutputPath, result);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        result.FailedCount++;
                        result.Errors.Add(new ConversionError(item.InputPath, ex.Message));
                    }

                    if (progress != null)
                    {
                        progress.Report(new ConversionProgress
                        {
                            ProcessedCount = i + 1,
                            TotalCount = tasks.Count,
                            CurrentFile = Path.GetFileName(item.InputPath),
                            SuccessCount = result.SuccessCount,
                            SkippedCount = result.SkippedCount,
                            FailedCount = result.FailedCount,
                            DeletedCount = result.DeletedCount
                        });
                    }
                }

                return result;
            }, cancellationToken);
        }

        private static void TryDeleteSourceFile(string inputPath, string outputPath, ConversionResult result)
        {
            try
            {
                var outInfo = new FileInfo(outputPath);
                if (outInfo.Exists && outInfo.Length > 0 && File.Exists(inputPath))
                {
                    SendToRecycleBin(inputPath);
                    result.DeletedCount++;
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add(new ConversionError(inputPath, "图片已转换，但将源文件移入回收站失败：" + ex.Message));
            }
        }

        private const uint FoDelete = 0x0003;
        private const ushort FofSilent = 0x0004;
        private const ushort FofNoConfirmation = 0x0010;
        private const ushort FofAllowUndo = 0x0040;
        private const ushort FofNoErrorUi = 0x0400;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
        private struct ShFileOpStruct32
        {
            public IntPtr hwnd;
            public uint wFunc;
            public string pFrom;
            public string pTo;
            public ushort fFlags;
            [MarshalAs(UnmanagedType.Bool)]
            public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            public string lpszProgressTitle;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct ShFileOpStruct64
        {
            public IntPtr hwnd;
            public uint wFunc;
            public string pFrom;
            public string pTo;
            public ushort fFlags;
            [MarshalAs(UnmanagedType.Bool)]
            public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            public string lpszProgressTitle;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHFileOperationW")]
        private static extern int SHFileOperation32(ref ShFileOpStruct32 lpFileOp);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHFileOperationW")]
        private static extern int SHFileOperation64(ref ShFileOpStruct64 lpFileOp);

        /// <summary>
        /// 将指定文件静默删除到 Windows 回收站。
        /// </summary>
        public static void SendToRecycleBin(string path)
        {
            ushort flags = FofAllowUndo | FofNoConfirmation | FofSilent | FofNoErrorUi;
            string pFrom = Path.GetFullPath(path) + "\0\0";
            int errorCode;
            bool aborted;

            if (IntPtr.Size == 8)
            {
                var op = new ShFileOpStruct64 { wFunc = FoDelete, pFrom = pFrom, fFlags = flags };
                errorCode = SHFileOperation64(ref op);
                aborted = op.fAnyOperationsAborted;
            }
            else
            {
                var op = new ShFileOpStruct32 { wFunc = FoDelete, pFrom = pFrom, fFlags = flags };
                errorCode = SHFileOperation32(ref op);
                aborted = op.fAnyOperationsAborted;
            }

            if (errorCode != 0 || aborted)
            {
                throw new Win32Exception(errorCode != 0 ? errorCode : 1223, "移入回收站失败（错误码：" + errorCode + "）");
            }
        }

        /// <summary>
        /// 将单张图片转换为指定格式并写入输出路径。
        /// </summary>
        public static void ConvertSingleImage(string inputPath, string outputPath, MagickFormat targetFormat)
        {
            var fileInfo = new FileInfo(inputPath);
            if (!fileInfo.Exists)
            {
                throw new FileNotFoundException("找不到输入文件。", inputPath);
            }

            if (fileInfo.Length == 0)
            {
                throw new InvalidDataException("文件为空（0 字节），无法解析图像数据");
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (var image = new MagickImage(inputPath))
            {
                image.AutoOrient();

                // JPG 不支持透明通道，先用白色背景填充后再移除 Alpha，避免透明区域变黑。
                if ((targetFormat == MagickFormat.Jpg || targetFormat == MagickFormat.Jpeg) && image.HasAlpha)
                {
                    image.BackgroundColor = MagickColors.White;
                    image.Alpha(AlphaOption.Remove);
                }

                image.Format = targetFormat;
                image.Write(outputPath);
            }
        }
    }
}
