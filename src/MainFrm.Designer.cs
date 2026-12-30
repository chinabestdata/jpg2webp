using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace img2webp
{
    partial class MainFrm
    {
        private IContainer components = null;
        private Panel pnlHeader;
        private Panel pnlHeaderAccent;
        private PictureBox picLogo;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private RoundedCardPanel cardSettings;
        private Label lblMode;
        private RadioButton rdoSingleFile;
        private RadioButton rdoDirectory;
        private Label lblDragHint;
        private Label lblSrcPath;
        private StyledInputBox txtBoxSrcPath;
        private Button btnSrcPath;
        private Label lblSavePath;
        private StyledInputBox txtBoxSavePath;
        private Button btnSavePath;
        private Button btnClearSavePath;
        private CheckBox chkIncludeSubdirs;
        private CheckBox chkOverwrite;
        private RoundedCardPanel pnlDeleteWarning;
        private CheckBox chkDeleteSource;
        private Label lblSaveHint;
        private RoundedCardPanel cardAction;
        private ModernProgressBar progressBar;
        private Label lblPercent;
        private Label lblStatus;
        private Label lblFormats;
        private Button btnCancel;
        private Button btnConvertJpg;
        private Button btnConvertWebp;
        private Label lblAuthor;
        private LinkLabel lnkGithub;
        private Label lblVersion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(MainFrm));
            this.pnlHeader = new Panel();
            this.pnlHeaderAccent = new Panel();
            this.picLogo = new PictureBox();
            this.lblHeaderTitle = new Label();
            this.lblHeaderSubtitle = new Label();
            this.cardSettings = new RoundedCardPanel();
            this.lblMode = new Label();
            this.rdoSingleFile = new RadioButton();
            this.rdoDirectory = new RadioButton();
            this.lblDragHint = new Label();
            this.lblSrcPath = new Label();
            this.txtBoxSrcPath = new StyledInputBox();
            this.btnSrcPath = new Button();
            this.lblSavePath = new Label();
            this.txtBoxSavePath = new StyledInputBox();
            this.btnSavePath = new Button();
            this.btnClearSavePath = new Button();
            this.chkIncludeSubdirs = new CheckBox();
            this.chkOverwrite = new CheckBox();
            this.pnlDeleteWarning = new RoundedCardPanel();
            this.chkDeleteSource = new CheckBox();
            this.lblSaveHint = new Label();
            this.cardAction = new RoundedCardPanel();
            this.progressBar = new ModernProgressBar();
            this.lblPercent = new Label();
            this.lblStatus = new Label();
            this.lblFormats = new Label();
            this.btnCancel = new Button();
            this.btnConvertJpg = new Button();
            this.btnConvertWebp = new Button();
            this.lblAuthor = new Label();
            this.lnkGithub = new LinkLabel();
            this.lblVersion = new Label();

            this.pnlHeader.SuspendLayout();
            ((ISupportInitialize)(this.picLogo)).BeginInit();
            this.cardSettings.SuspendLayout();
            this.pnlDeleteWarning.SuspendLayout();
            this.cardAction.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = Color.FromArgb(20, 35, 52);
            this.pnlHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Controls.Add(this.pnlHeaderAccent);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(880, 86);
            this.pnlHeader.TabIndex = 0;

            // pnlHeaderAccent
            this.pnlHeaderAccent.BackColor = Color.FromArgb(201, 36, 36);
            this.pnlHeaderAccent.Dock = DockStyle.Bottom;
            this.pnlHeaderAccent.Location = new Point(0, 83);
            this.pnlHeaderAccent.Name = "pnlHeaderAccent";
            this.pnlHeaderAccent.Size = new Size(880, 3);
            this.pnlHeaderAccent.TabIndex = 3;

            // picLogo
            this.picLogo.BackColor = Color.Transparent;
            this.picLogo.Image = ((Image)(resources.GetObject("logoHeader")));
            this.picLogo.Location = new Point(26, 16);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new Size(50, 50);
            this.picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;

            // lblHeaderTitle
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.lblHeaderTitle.ForeColor = Color.White;
            this.lblHeaderTitle.Location = new Point(92, 15);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new Size(256, 28);
            this.lblHeaderTitle.TabIndex = 1;
            this.lblHeaderTitle.Text = "图片格式批量转换工具";

            // lblHeaderSubtitle
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.lblHeaderSubtitle.ForeColor = Color.FromArgb(184, 199, 217);
            this.lblHeaderSubtitle.Location = new Point(94, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new Size(410, 19);
            this.lblHeaderSubtitle.TabIndex = 2;
            this.lblHeaderSubtitle.Text = "支持单个文件、多选文件及整个目录批量转换为 WebP / JPG";

            // cardSettings
            this.cardSettings.BackColor = Color.White;
            this.cardSettings.BorderColor = Color.FromArgb(220, 227, 236);
            this.cardSettings.Controls.Add(this.lblSaveHint);
            this.cardSettings.Controls.Add(this.pnlDeleteWarning);
            this.cardSettings.Controls.Add(this.chkOverwrite);
            this.cardSettings.Controls.Add(this.chkIncludeSubdirs);
            this.cardSettings.Controls.Add(this.btnClearSavePath);
            this.cardSettings.Controls.Add(this.btnSavePath);
            this.cardSettings.Controls.Add(this.txtBoxSavePath);
            this.cardSettings.Controls.Add(this.lblSavePath);
            this.cardSettings.Controls.Add(this.btnSrcPath);
            this.cardSettings.Controls.Add(this.txtBoxSrcPath);
            this.cardSettings.Controls.Add(this.lblSrcPath);
            this.cardSettings.Controls.Add(this.lblDragHint);
            this.cardSettings.Controls.Add(this.rdoDirectory);
            this.cardSettings.Controls.Add(this.rdoSingleFile);
            this.cardSettings.Controls.Add(this.lblMode);
            this.cardSettings.CornerRadius = 10;
            this.cardSettings.Location = new Point(24, 106);
            this.cardSettings.Name = "cardSettings";
            this.cardSettings.Size = new Size(832, 290);
            this.cardSettings.TabIndex = 1;

            // lblMode
            this.lblMode.AutoSize = true;
            this.lblMode.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblMode.Location = new Point(24, 23);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new Size(92, 20);
            this.lblMode.TabIndex = 0;
            this.lblMode.Text = "转换模式：";

            // rdoSingleFile
            this.rdoSingleFile.AutoSize = true;
            this.rdoSingleFile.Checked = true;
            this.rdoSingleFile.ForeColor = Color.FromArgb(15, 23, 42);
            this.rdoSingleFile.Location = new Point(128, 21);
            this.rdoSingleFile.Name = "rdoSingleFile";
            this.rdoSingleFile.Size = new Size(176, 24);
            this.rdoSingleFile.TabIndex = 1;
            this.rdoSingleFile.TabStop = true;
            this.rdoSingleFile.Text = "单个文件（可多选）";
            this.rdoSingleFile.UseVisualStyleBackColor = true;
            this.rdoSingleFile.CheckedChanged += new System.EventHandler(this.rdoSourceMode_CheckedChanged);

            // rdoDirectory
            this.rdoDirectory.AutoSize = true;
            this.rdoDirectory.ForeColor = Color.FromArgb(15, 23, 42);
            this.rdoDirectory.Location = new Point(324, 21);
            this.rdoDirectory.Name = "rdoDirectory";
            this.rdoDirectory.Size = new Size(98, 24);
            this.rdoDirectory.TabIndex = 2;
            this.rdoDirectory.Text = "整个目录";
            this.rdoDirectory.UseVisualStyleBackColor = true;
            this.rdoDirectory.CheckedChanged += new System.EventHandler(this.rdoSourceMode_CheckedChanged);

            // lblDragHint
            this.lblDragHint.AutoSize = true;
            this.lblDragHint.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.lblDragHint.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblDragHint.Location = new Point(442, 23);
            this.lblDragHint.Name = "lblDragHint";
            this.lblDragHint.Size = new Size(254, 19);
            this.lblDragHint.TabIndex = 3;
            this.lblDragHint.Text = "（支持直接拖拽文件或目录到窗口）";

            // lblSrcPath
            this.lblSrcPath.AutoSize = true;
            this.lblSrcPath.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblSrcPath.Location = new Point(24, 74);
            this.lblSrcPath.Name = "lblSrcPath";
            this.lblSrcPath.Size = new Size(92, 20);
            this.lblSrcPath.TabIndex = 4;
            this.lblSrcPath.Text = "来源路径：";

            // txtBoxSrcPath
            this.txtBoxSrcPath.AllowDrop = true;
            this.txtBoxSrcPath.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.txtBoxSrcPath.Location = new Point(128, 66);
            this.txtBoxSrcPath.Name = "txtBoxSrcPath";
            this.txtBoxSrcPath.Size = new Size(552, 38);
            this.txtBoxSrcPath.TabIndex = 5;
            this.txtBoxSrcPath.DragDrop += new DragEventHandler(this.MainFrm_DragDrop);
            this.txtBoxSrcPath.DragEnter += new DragEventHandler(this.MainFrm_DragEnter);

            // btnSrcPath
            this.btnSrcPath.BackColor = Color.FromArgb(241, 245, 249);
            this.btnSrcPath.Cursor = Cursors.Hand;
            this.btnSrcPath.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            this.btnSrcPath.FlatAppearance.BorderSize = 1;
            this.btnSrcPath.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
            this.btnSrcPath.FlatStyle = FlatStyle.Flat;
            this.btnSrcPath.ForeColor = Color.FromArgb(30, 41, 59);
            this.btnSrcPath.Location = new Point(692, 66);
            this.btnSrcPath.Name = "btnSrcPath";
            this.btnSrcPath.Size = new Size(116, 38);
            this.btnSrcPath.TabIndex = 6;
            this.btnSrcPath.Text = "选择...";
            this.btnSrcPath.UseVisualStyleBackColor = false;
            this.btnSrcPath.Click += new System.EventHandler(this.btnSrcPath_Click);

            // lblSavePath
            this.lblSavePath.AutoSize = true;
            this.lblSavePath.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblSavePath.Location = new Point(24, 128);
            this.lblSavePath.Name = "lblSavePath";
            this.lblSavePath.Size = new Size(92, 20);
            this.lblSavePath.TabIndex = 7;
            this.lblSavePath.Text = "保存路径：";

            // txtBoxSavePath
            this.txtBoxSavePath.AllowDrop = true;
            this.txtBoxSavePath.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.txtBoxSavePath.Location = new Point(128, 120);
            this.txtBoxSavePath.Name = "txtBoxSavePath";
            this.txtBoxSavePath.Size = new Size(452, 38);
            this.txtBoxSavePath.TabIndex = 8;
            this.txtBoxSavePath.DragDrop += new DragEventHandler(this.txtBoxSavePath_DragDrop);
            this.txtBoxSavePath.DragEnter += new DragEventHandler(this.txtBoxSavePath_DragEnter);

            // btnSavePath
            this.btnSavePath.BackColor = Color.FromArgb(241, 245, 249);
            this.btnSavePath.Cursor = Cursors.Hand;
            this.btnSavePath.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            this.btnSavePath.FlatAppearance.BorderSize = 1;
            this.btnSavePath.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
            this.btnSavePath.FlatStyle = FlatStyle.Flat;
            this.btnSavePath.ForeColor = Color.FromArgb(30, 41, 59);
            this.btnSavePath.Location = new Point(592, 120);
            this.btnSavePath.Name = "btnSavePath";
            this.btnSavePath.Size = new Size(116, 38);
            this.btnSavePath.TabIndex = 9;
            this.btnSavePath.Text = "选择...";
            this.btnSavePath.UseVisualStyleBackColor = false;
            this.btnSavePath.Click += new System.EventHandler(this.btnSavePath_Click);

            // btnClearSavePath
            this.btnClearSavePath.BackColor = Color.White;
            this.btnClearSavePath.Cursor = Cursors.Hand;
            this.btnClearSavePath.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            this.btnClearSavePath.FlatAppearance.BorderSize = 1;
            this.btnClearSavePath.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            this.btnClearSavePath.FlatStyle = FlatStyle.Flat;
            this.btnClearSavePath.ForeColor = Color.FromArgb(71, 85, 105);
            this.btnClearSavePath.Location = new Point(718, 120);
            this.btnClearSavePath.Name = "btnClearSavePath";
            this.btnClearSavePath.Size = new Size(90, 38);
            this.btnClearSavePath.TabIndex = 10;
            this.btnClearSavePath.Text = "清空";
            this.btnClearSavePath.UseVisualStyleBackColor = false;
            this.btnClearSavePath.Click += new System.EventHandler(this.btnClearSavePath_Click);

            // chkIncludeSubdirs
            this.chkIncludeSubdirs.AutoSize = true;
            this.chkIncludeSubdirs.Checked = true;
            this.chkIncludeSubdirs.CheckState = CheckState.Checked;
            this.chkIncludeSubdirs.Enabled = false;
            this.chkIncludeSubdirs.ForeColor = Color.FromArgb(15, 23, 42);
            this.chkIncludeSubdirs.Location = new Point(128, 173);
            this.chkIncludeSubdirs.Name = "chkIncludeSubdirs";
            this.chkIncludeSubdirs.Size = new Size(112, 24);
            this.chkIncludeSubdirs.TabIndex = 11;
            this.chkIncludeSubdirs.Text = "包含子目录";
            this.chkIncludeSubdirs.UseVisualStyleBackColor = true;

            // chkOverwrite
            this.chkOverwrite.AutoSize = true;
            this.chkOverwrite.Checked = true;
            this.chkOverwrite.CheckState = CheckState.Checked;
            this.chkOverwrite.ForeColor = Color.FromArgb(15, 23, 42);
            this.chkOverwrite.Location = new Point(276, 173);
            this.chkOverwrite.Name = "chkOverwrite";
            this.chkOverwrite.Size = new Size(144, 24);
            this.chkOverwrite.TabIndex = 12;
            this.chkOverwrite.Text = "覆盖已存在文件";
            this.chkOverwrite.UseVisualStyleBackColor = true;

            // pnlDeleteWarning
            this.pnlDeleteWarning.BackColor = Color.FromArgb(254, 242, 242);
            this.pnlDeleteWarning.BorderColor = Color.FromArgb(252, 165, 165);
            this.pnlDeleteWarning.Controls.Add(this.chkDeleteSource);
            this.pnlDeleteWarning.CornerRadius = 6;
            this.pnlDeleteWarning.Location = new Point(128, 207);
            this.pnlDeleteWarning.Name = "pnlDeleteWarning";
            this.pnlDeleteWarning.Size = new Size(680, 40);
            this.pnlDeleteWarning.TabIndex = 13;

            // chkDeleteSource
            this.chkDeleteSource.AutoSize = true;
            this.chkDeleteSource.BackColor = Color.FromArgb(254, 242, 242);
            this.chkDeleteSource.Cursor = Cursors.Hand;
            this.chkDeleteSource.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.chkDeleteSource.ForeColor = Color.FromArgb(185, 28, 28);
            this.chkDeleteSource.Location = new Point(12, 8);
            this.chkDeleteSource.Name = "chkDeleteSource";
            this.chkDeleteSource.Size = new Size(440, 24);
            this.chkDeleteSource.TabIndex = 0;
            this.chkDeleteSource.Text = "[高危] 转换成功后将源文件删除到回收站（请谨慎勾选！）";
            this.chkDeleteSource.UseVisualStyleBackColor = false;
            this.chkDeleteSource.CheckedChanged += new System.EventHandler(this.chkDeleteSource_CheckedChanged);

            // lblSaveHint
            this.lblSaveHint.AutoSize = true;
            this.lblSaveHint.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.lblSaveHint.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSaveHint.Location = new Point(128, 256);
            this.lblSaveHint.Name = "lblSaveHint";
            this.lblSaveHint.Size = new Size(498, 19);
            this.lblSaveHint.TabIndex = 14;
            this.lblSaveHint.Text = "保存路径为空时保留在原路径；目录模式含子目录时按原目录结构输出。";

            // cardAction
            this.cardAction.BackColor = Color.White;
            this.cardAction.BorderColor = Color.FromArgb(220, 227, 236);
            this.cardAction.Controls.Add(this.btnConvertWebp);
            this.cardAction.Controls.Add(this.btnConvertJpg);
            this.cardAction.Controls.Add(this.btnCancel);
            this.cardAction.Controls.Add(this.lblFormats);
            this.cardAction.Controls.Add(this.lblStatus);
            this.cardAction.Controls.Add(this.lblPercent);
            this.cardAction.Controls.Add(this.progressBar);
            this.cardAction.CornerRadius = 10;
            this.cardAction.Location = new Point(24, 412);
            this.cardAction.Name = "cardAction";
            this.cardAction.Size = new Size(832, 140);
            this.cardAction.TabIndex = 2;

            // progressBar
            this.progressBar.Location = new Point(24, 24);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new Size(704, 16);
            this.progressBar.TabIndex = 0;

            // lblPercent
            this.lblPercent.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.lblPercent.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblPercent.Location = new Point(736, 19);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Size = new Size(72, 26);
            this.lblPercent.TabIndex = 1;
            this.lblPercent.Text = "0%";
            this.lblPercent.TextAlign = ContentAlignment.MiddleRight;

            // lblStatus
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblStatus.Location = new Point(24, 50);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(784, 24);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "就绪，请选择文件或目录，或直接拖拽到窗口中";

            // lblFormats
            this.lblFormats.AutoSize = true;
            this.lblFormats.Font = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.lblFormats.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblFormats.Location = new Point(24, 94);
            this.lblFormats.Name = "lblFormats";
            this.lblFormats.Size = new Size(304, 18);
            this.lblFormats.TabIndex = 3;
            this.lblFormats.Text = "支持：JPG / PNG / WebP / BMP / GIF / TIFF 等";

            // btnCancel
            this.btnCancel.BackColor = Color.FromArgb(248, 250, 252);
            this.btnCancel.Cursor = Cursors.Hand;
            this.btnCancel.Enabled = false;
            this.btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            this.btnCancel.FlatAppearance.BorderSize = 1;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            this.btnCancel.Location = new Point(426, 82);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(94, 42);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // btnConvertJpg
            this.btnConvertJpg.BackColor = Color.FromArgb(27, 49, 71);
            this.btnConvertJpg.Cursor = Cursors.Hand;
            this.btnConvertJpg.FlatAppearance.BorderSize = 0;
            this.btnConvertJpg.FlatStyle = FlatStyle.Flat;
            this.btnConvertJpg.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.btnConvertJpg.ForeColor = Color.White;
            this.btnConvertJpg.Location = new Point(532, 82);
            this.btnConvertJpg.Name = "btnConvertJpg";
            this.btnConvertJpg.Size = new Size(132, 42);
            this.btnConvertJpg.TabIndex = 5;
            this.btnConvertJpg.Text = "转换成 JPG";
            this.btnConvertJpg.UseVisualStyleBackColor = false;
            this.btnConvertJpg.Click += new System.EventHandler(this.btnConvertJpg_Click);

            // btnConvertWebp
            this.btnConvertWebp.BackColor = Color.FromArgb(201, 36, 36);
            this.btnConvertWebp.Cursor = Cursors.Hand;
            this.btnConvertWebp.FlatAppearance.BorderSize = 0;
            this.btnConvertWebp.FlatStyle = FlatStyle.Flat;
            this.btnConvertWebp.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.btnConvertWebp.ForeColor = Color.White;
            this.btnConvertWebp.Location = new Point(676, 82);
            this.btnConvertWebp.Name = "btnConvertWebp";
            this.btnConvertWebp.Size = new Size(132, 42);
            this.btnConvertWebp.TabIndex = 6;
            this.btnConvertWebp.Text = "转换成 WebP";
            this.btnConvertWebp.UseVisualStyleBackColor = false;
            this.btnConvertWebp.Click += new System.EventHandler(this.btnConvertWebp_Click);

            // lblAuthor
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.lblAuthor.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblAuthor.Location = new Point(26, 566);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new Size(116, 20);
            this.lblAuthor.TabIndex = 3;
            this.lblAuthor.Text = "作者：bestdata";

            // lnkGithub
            this.lnkGithub.ActiveLinkColor = Color.FromArgb(201, 36, 36);
            this.lnkGithub.AutoSize = true;
            this.lnkGithub.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.lnkGithub.LinkBehavior = LinkBehavior.HoverUnderline;
            this.lnkGithub.LinkColor = Color.FromArgb(29, 78, 216);
            this.lnkGithub.Location = new Point(152, 566);
            this.lnkGithub.Name = "lnkGithub";
            this.lnkGithub.Size = new Size(274, 20);
            this.lnkGithub.TabIndex = 4;
            this.lnkGithub.TabStop = true;
            this.lnkGithub.Text = "https://github.com/chinabestdata";
            this.lnkGithub.LinkClicked += new LinkLabelLinkClickedEventHandler(this.lnkGithub_LinkClicked);

            // lblVersion
            this.lblVersion.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.lblVersion.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblVersion.Location = new Point(756, 565);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new Size(100, 22);
            this.lblVersion.TabIndex = 5;
            this.lblVersion.Text = "v2.0";
            this.lblVersion.TextAlign = ContentAlignment.MiddleRight;

            // MainFrm
            this.AllowDrop = true;
            this.AutoScaleDimensions = new SizeF(9F, 19F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(243, 245, 248);
            this.ClientSize = new Size(880, 602);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.lnkGithub);
            this.Controls.Add(this.lblAuthor);
            this.Controls.Add(this.cardAction);
            this.Controls.Add(this.cardSettings);
            this.Controls.Add(this.pnlHeader);
            this.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = ((Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainFrm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "图片格式批量转换工具";
            this.DragDrop += new DragEventHandler(this.MainFrm_DragDrop);
            this.DragEnter += new DragEventHandler(this.MainFrm_DragEnter);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((ISupportInitialize)(this.picLogo)).EndInit();
            this.cardSettings.ResumeLayout(false);
            this.cardSettings.PerformLayout();
            this.pnlDeleteWarning.ResumeLayout(false);
            this.pnlDeleteWarning.PerformLayout();
            this.cardAction.ResumeLayout(false);
            this.cardAction.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
