using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImageMagick;

namespace img2webp
{
    public partial class MainFrm : Form
    {
        private const string AuthorGithubUrl = "https://github.com/chinabestdata";
        private const string ImageFilter = "图片文件 (*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff;*.webp;*.ico;*.jfif;*.heic;*.avif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff;*.webp;*.ico;*.jfif;*.heic;*.avif|所有文件 (*.*)|*.*";

        private static readonly Color BrandRed = Color.FromArgb(201, 36, 36);
        private static readonly Color BrandRedHover = Color.FromArgb(220, 48, 48);
        private static readonly Color BrandNavy = Color.FromArgb(27, 49, 71);
        private static readonly Color BrandNavyHover = Color.FromArgb(39, 69, 99);
        private static readonly Color SuccessGreen = Color.FromArgb(22, 163, 74);
        private static readonly Color CancelAmber = Color.FromArgb(217, 119, 6);

        private static readonly Color WarnBgNormal = Color.FromArgb(254, 242, 242);
        private static readonly Color WarnBorderNormal = Color.FromArgb(252, 165, 165);
        private static readonly Color WarnBgActive = Color.FromArgb(254, 226, 226);
        private static readonly Color WarnBorderActive = Color.FromArgb(220, 38, 38);

        private CancellationTokenSource _cts;
        private bool _isConverting;
        private int _runId;

        public MainFrm()
        {
            InitializeComponent();
            ConfigureHoverEffects();
        }

        private void ConfigureHoverEffects()
        {
            btnConvertWebp.MouseEnter += delegate { if (btnConvertWebp.Enabled) btnConvertWebp.BackColor = BrandRedHover; };
            btnConvertWebp.MouseLeave += delegate { btnConvertWebp.BackColor = BrandRed; };

            btnConvertJpg.MouseEnter += delegate { if (btnConvertJpg.Enabled) btnConvertJpg.BackColor = BrandNavyHover; };
            btnConvertJpg.MouseLeave += delegate { btnConvertJpg.BackColor = BrandNavy; };
        }

        private void rdoSourceMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOptionStates();
        }

        private void chkDeleteSource_CheckedChanged(object sender, EventArgs e)
        {
            bool active = chkDeleteSource.Checked;
            pnlDeleteWarning.BackColor = active ? WarnBgActive : WarnBgNormal;
            pnlDeleteWarning.BorderColor = active ? WarnBorderActive : WarnBorderNormal;
            chkDeleteSource.BackColor = pnlDeleteWarning.BackColor;
        }

        private void UpdateOptionStates()
        {
            bool isDirectoryMode = rdoDirectory.Checked;
            chkIncludeSubdirs.Enabled = !_isConverting && isDirectoryMode;
        }

        private void btnSrcPath_Click(object sender, EventArgs e)
        {
            if (rdoDirectory.Checked)
            {
                ChooseSourceDirectory();
            }
            else
            {
                ChooseSourceFiles();
            }
        }

        private void ChooseSourceFiles()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "选择要转换的图片（支持多选）";
                dialog.Filter = ImageFilter;
                dialog.Multiselect = true;

                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.FileNames.Length > 0)
                {
                    txtBoxSrcPath.Text = string.Join(ImageConverterService.PathSeparator, dialog.FileNames);
                }
            }
        }

        private void ChooseSourceDirectory()
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择包含图片的目录";
                if (Directory.Exists(txtBoxSrcPath.Text.Trim()))
                {
                    dialog.SelectedPath = txtBoxSrcPath.Text.Trim();
                }

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    txtBoxSrcPath.Text = dialog.SelectedPath;
                }
            }
        }

        private void btnSavePath_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择转换后图片的保存目录";
                if (Directory.Exists(txtBoxSavePath.Text.Trim()))
                {
                    dialog.SelectedPath = txtBoxSavePath.Text.Trim();
                }

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    txtBoxSavePath.Text = dialog.SelectedPath;
                }
            }
        }

        private void btnClearSavePath_Click(object sender, EventArgs e)
        {
            txtBoxSavePath.Clear();
        }

        private void MainFrm_DragEnter(object sender, DragEventArgs e)
        {
            if (!_isConverting && e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void MainFrm_DragDrop(object sender, DragEventArgs e)
        {
            if (_isConverting || e.Data == null)
            {
                return;
            }

            var dropped = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (dropped == null || dropped.Length == 0)
            {
                return;
            }

            bool allDirectories = dropped.All(Directory.Exists);
            rdoDirectory.Checked = allDirectories;
            rdoSingleFile.Checked = !allDirectories;
            txtBoxSrcPath.Text = string.Join(ImageConverterService.PathSeparator, dropped);
        }

        private void txtBoxSavePath_DragEnter(object sender, DragEventArgs e)
        {
            if (!_isConverting && e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                var dropped = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (dropped != null && dropped.Length > 0 && Directory.Exists(dropped[0]))
                {
                    e.Effect = DragDropEffects.Copy;
                    return;
                }
            }

            e.Effect = DragDropEffects.None;
        }

        private void txtBoxSavePath_DragDrop(object sender, DragEventArgs e)
        {
            if (_isConverting || e.Data == null)
            {
                return;
            }

            var dropped = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (dropped != null && dropped.Length > 0 && Directory.Exists(dropped[0]))
            {
                txtBoxSavePath.Text = dropped[0];
            }
        }

        private async void btnConvertWebp_Click(object sender, EventArgs e)
        {
            await StartConversionAsync(MagickFormat.WebP);
        }

        private async void btnConvertJpg_Click(object sender, EventArgs e)
        {
            await StartConversionAsync(MagickFormat.Jpg);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_cts != null && !_cts.IsCancellationRequested)
            {
                btnCancel.Enabled = false;
                lblStatus.Text = "正在取消...";
                _cts.Cancel();
            }
        }

        private void lnkGithub_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(AuthorGithubUrl) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("无法打开浏览器：" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task StartConversionAsync(MagickFormat targetFormat)
        {
            if (_isConverting)
            {
                return;
            }

            List<ConversionItem> tasks;
            try
            {
                SyncModeFromTextIfSinglePath();
                tasks = ImageConverterService.BuildConversionTasks(
                    txtBoxSrcPath.Text,
                    txtBoxSavePath.Text,
                    targetFormat,
                    chkIncludeSubdirs.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tasks.Count == 0)
            {
                MessageBox.Show("未找到可转换的图片文件（已自动跳过非图片或目标格式文件）。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool deleteSource = chkDeleteSource.Checked;
            if (deleteSource && !DangerConfirmDialog.ShowConfirm(this, tasks.Count))
            {
                return;
            }

            int currentRunId = ++_runId;
            SetBusyState(true, tasks.Count);
            _cts = new CancellationTokenSource();

            var progress = new Progress<ConversionProgress>(p =>
            {
                if (!_isConverting || currentRunId != _runId)
                {
                    return;
                }

                int val = Math.Min(p.ProcessedCount, progressBar.Maximum);
                progressBar.Value = val;
                lblPercent.Text = string.Format("{0}%", (int)Math.Round(val * 100.0 / Math.Max(1, progressBar.Maximum)));
                lblStatus.Text = deleteSource
                    ? string.Format(
                        "正在转换 ({0}/{1})：{2}  |  成功 {3}，已删原图 {4}，跳过 {5}，失败 {6}",
                        p.ProcessedCount,
                        p.TotalCount,
                        p.CurrentFile,
                        p.SuccessCount,
                        p.DeletedCount,
                        p.SkippedCount,
                        p.FailedCount)
                    : string.Format(
                        "正在转换 ({0}/{1})：{2}  |  成功 {3}，跳过 {4}，失败 {5}",
                        p.ProcessedCount,
                        p.TotalCount,
                        p.CurrentFile,
                        p.SuccessCount,
                        p.SkippedCount,
                        p.FailedCount);
            });

            try
            {
                ConversionResult result = await ImageConverterService.ConvertAllAsync(
                    tasks,
                    targetFormat,
                    chkOverwrite.Checked,
                    progress,
                    _cts.Token,
                    deleteSource);

                SetBusyState(false, 0);
                if (result.Cancelled)
                {
                    progressBar.FillColor = CancelAmber;
                }
                else
                {
                    progressBar.FillColor = (result.FailedCount > 0 || result.Errors.Count > 0) ? CancelAmber : SuccessGreen;
                    progressBar.Value = progressBar.Maximum;
                    lblPercent.Text = "100%";
                }

                ShowCompletionSummary(result, deleteSource);
            }
            catch (OperationCanceledException)
            {
                SetBusyState(false, 0);
                progressBar.FillColor = CancelAmber;
                lblStatus.Text = "转换已取消。";
                MessageBox.Show("转换已取消。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                if (_cts != null)
                {
                    _cts.Dispose();
                    _cts = null;
                }

                if (_isConverting)
                {
                    SetBusyState(false, 0);
                }
            }
        }

        private void SyncModeFromTextIfSinglePath()
        {
            List<string> inputs = ImageConverterService.ParseSourceInputs(txtBoxSrcPath.Text);
            if (inputs.Count == 1)
            {
                if (Directory.Exists(inputs[0]))
                {
                    rdoDirectory.Checked = true;
                }
                else if (File.Exists(inputs[0]))
                {
                    rdoSingleFile.Checked = true;
                }
            }
        }

        private void SetBusyState(bool busy, int totalCount)
        {
            _isConverting = busy;
            rdoSingleFile.Enabled = !busy;
            rdoDirectory.Enabled = !busy;
            txtBoxSrcPath.Enabled = !busy;
            btnSrcPath.Enabled = !busy;
            txtBoxSavePath.Enabled = !busy;
            btnSavePath.Enabled = !busy;
            btnClearSavePath.Enabled = !busy;
            chkOverwrite.Enabled = !busy;
            chkDeleteSource.Enabled = !busy;
            btnConvertWebp.Enabled = !busy;
            btnConvertJpg.Enabled = !busy;
            btnCancel.Enabled = busy;
            UpdateOptionStates();

            if (busy)
            {
                progressBar.FillColor = BrandRed;
                progressBar.Minimum = 0;
                progressBar.Maximum = Math.Max(1, totalCount);
                progressBar.Value = 0;
                lblPercent.Text = "0%";
                lblStatus.Text = string.Format("准备转换共 {0} 个文件...", totalCount);
            }
        }

        private void ShowCompletionSummary(ConversionResult result, bool deleteSource)
        {
            string summaryTitle = result.Cancelled ? "转换已取消" : "转换完成";
            lblStatus.Text = deleteSource
                ? string.Format(
                    "{0}：总计 {1}，成功 {2}，已删原图 {3}，跳过 {4}，失败 {5}",
                    summaryTitle,
                    result.TotalCount,
                    result.SuccessCount,
                    result.DeletedCount,
                    result.SkippedCount,
                    result.FailedCount)
                : string.Format(
                    "{0}：总计 {1}，成功 {2}，跳过 {3}，失败 {4}",
                    summaryTitle,
                    result.TotalCount,
                    result.SuccessCount,
                    result.SkippedCount,
                    result.FailedCount);

            var sb = new StringBuilder();
            sb.AppendFormat("{0}！\n\n总计：{1}\n成功：{2}\n跳过：{3}\n失败：{4}",
                summaryTitle,
                result.TotalCount,
                result.SuccessCount,
                result.SkippedCount,
                result.FailedCount);

            if (deleteSource || result.DeletedCount > 0)
            {
                sb.AppendFormat("\n已移入回收站源文件：{0}", result.DeletedCount);
            }

            if (result.Errors.Count > 0)
            {
                sb.AppendLine("\n\n异常明细（最多显示前 5 条）：");
                int previewCount = Math.Min(5, result.Errors.Count);
                for (int i = 0; i < previewCount; i++)
                {
                    sb.AppendFormat("- {0}：{1}\n", Path.GetFileName(result.Errors[i].InputPath), result.Errors[i].Message);
                }
            }

            MessageBoxIcon icon = (result.FailedCount > 0 || result.Errors.Count > 0)
                ? MessageBoxIcon.Warning
                : MessageBoxIcon.Information;
            MessageBox.Show(sb.ToString(), "提示", MessageBoxButtons.OK, icon);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isConverting && _cts != null)
            {
                _cts.Cancel();
            }

            base.OnFormClosing(e);
        }
    }
}
