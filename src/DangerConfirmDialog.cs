using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace img2webp
{
    /// <summary>
    /// 勾选“转换成功后删除源文件”时弹出的醒目高危确认对话框。
    /// </summary>
    public sealed class DangerConfirmDialog : Form
    {
        private static readonly Color HeaderRed = Color.FromArgb(185, 28, 28);
        private static readonly Color PrimaryRed = Color.FromArgb(220, 38, 38);
        private static readonly Color PrimaryRedHover = Color.FromArgb(185, 28, 28);
        private static readonly Color SafeNavy = Color.FromArgb(30, 41, 59);
        private static readonly Color SafeNavyHover = Color.FromArgb(51, 65, 85);

        private DangerConfirmDialog(int taskCount)
        {
            InitializeDialog(taskCount);
        }

        /// <summary>
        /// 显示高危删除确认对话框；默认焦点位于“取消（不删除）”以防误触回车。
        /// </summary>
        public static bool ShowConfirm(IWin32Window owner, int taskCount)
        {
            using (var dialog = new DangerConfirmDialog(taskCount))
            {
                return dialog.ShowDialog(owner) == DialogResult.Yes;
            }
        }

        private void InitializeDialog(int taskCount)
        {
            SuspendLayout();

            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(640, 360);
            Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "高风险操作确认";

            // 顶部红色警示横幅
            var pnlHeader = new Panel();
            pnlHeader.BackColor = HeaderRed;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 68;

            var picWarning = new PictureBox();
            picWarning.BackColor = Color.Transparent;
            picWarning.Location = new Point(24, 14);
            picWarning.Size = new Size(40, 40);
            picWarning.Paint += OnPaintWarningBadge;

            var lblHeaderTitle = new Label();
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(76, 19);
            lblHeaderTitle.Text = "高风险操作确认";

            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(picWarning);

            // 主警示标题
            var lblHeadline = new Label();
            lblHeadline.AutoSize = true;
            lblHeadline.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblHeadline.ForeColor = PrimaryRed;
            lblHeadline.Location = new Point(26, 86);
            lblHeadline.Text = "警告：已勾选【转换成功后将源文件删除到回收站】！";

            // 任务数量说明
            var lblCount = new Label();
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft YaHei UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblCount.ForeColor = Color.FromArgb(15, 23, 42);
            lblCount.Location = new Point(26, 126);
            lblCount.Text = string.Format("本次待处理图片共 {0} 个，转换完成后将会：", taskCount);

            // 红色高亮提示卡片
            var pnlWarnBox = new RoundedCardPanel();
            pnlWarnBox.BackColor = Color.FromArgb(254, 242, 242);
            pnlWarnBox.BorderColor = Color.FromArgb(239, 68, 68);
            pnlWarnBox.CornerRadius = 8;
            pnlWarnBox.Location = new Point(26, 162);
            pnlWarnBox.Size = new Size(588, 86);

            var lblWarnPermanent = new Label();
            lblWarnPermanent.AutoSize = true;
            lblWarnPermanent.BackColor = Color.FromArgb(254, 242, 242);
            lblWarnPermanent.Font = new Font("Microsoft YaHei UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblWarnPermanent.ForeColor = HeaderRed;
            lblWarnPermanent.Location = new Point(16, 14);
            lblWarnPermanent.Text = "● 原图将被删除到回收站（可在回收站中还原）！";

            var lblWarnScope = new Label();
            lblWarnScope.AutoSize = true;
            lblWarnScope.BackColor = Color.FromArgb(254, 242, 242);
            lblWarnScope.Font = new Font("Microsoft YaHei UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblWarnScope.ForeColor = Color.FromArgb(51, 65, 85);
            lblWarnScope.Location = new Point(16, 48);
            lblWarnScope.Text = "● 仅成功生成新图后才移入回收站（失败或跳过的文件会保留）。";

            pnlWarnBox.Controls.Add(lblWarnPermanent);
            pnlWarnBox.Controls.Add(lblWarnScope);

            // 二次确认提问
            var lblConfirmAsk = new Label();
            lblConfirmAsk.AutoSize = true;
            lblConfirmAsk.Font = new Font("Microsoft YaHei UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblConfirmAsk.ForeColor = HeaderRed;
            lblConfirmAsk.Location = new Point(26, 260);
            lblConfirmAsk.Text = "请确认是否继续转换并将对应源文件删除到回收站？";

            // 底部按钮栏
            var pnlFooter = new Panel();
            pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Height = 68;
            pnlFooter.Paint += OnPaintFooterDivider;

            var btnConfirmDelete = new Button();
            btnConfirmDelete.BackColor = PrimaryRed;
            btnConfirmDelete.Cursor = Cursors.Hand;
            btnConfirmDelete.DialogResult = DialogResult.Yes;
            btnConfirmDelete.FlatAppearance.BorderSize = 0;
            btnConfirmDelete.FlatStyle = FlatStyle.Flat;
            btnConfirmDelete.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            btnConfirmDelete.ForeColor = Color.White;
            btnConfirmDelete.Location = new Point(236, 13);
            btnConfirmDelete.Size = new Size(216, 42);
            btnConfirmDelete.TabIndex = 1;
            btnConfirmDelete.Text = "确认转换并移入回收站";
            btnConfirmDelete.UseVisualStyleBackColor = false;
            btnConfirmDelete.MouseEnter += delegate { btnConfirmDelete.BackColor = PrimaryRedHover; };
            btnConfirmDelete.MouseLeave += delegate { btnConfirmDelete.BackColor = PrimaryRed; };

            var btnCancel = new Button();
            btnCancel.BackColor = SafeNavy;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.No;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(464, 13);
            btnCancel.Size = new Size(150, 42);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "取消（不删除）";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.MouseEnter += delegate { btnCancel.BackColor = SafeNavyHover; };
            btnCancel.MouseLeave += delegate { btnCancel.BackColor = SafeNavy; };

            pnlFooter.Controls.Add(btnConfirmDelete);
            pnlFooter.Controls.Add(btnCancel);

            Controls.Add(lblConfirmAsk);
            Controls.Add(pnlWarnBox);
            Controls.Add(lblCount);
            Controls.Add(lblHeadline);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);

            AcceptButton = btnCancel;
            CancelButton = btnCancel;
            ActiveControl = btnCancel;

            ResumeLayout(false);
            PerformLayout();
        }

        private static void OnPaintWarningBadge(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            PointF[] triangle = new[]
            {
                new PointF(20f, 3f),
                new PointF(37f, 35f),
                new PointF(3f, 35f)
            };

            using (var triBrush = new SolidBrush(Color.FromArgb(254, 240, 138)))
            using (var triPen = new Pen(Color.White, 1.5f))
            using (var markBrush = new SolidBrush(Color.FromArgb(185, 28, 28)))
            {
                e.Graphics.FillPolygon(triBrush, triangle);
                e.Graphics.DrawPolygon(triPen, triangle);
                e.Graphics.FillRectangle(markBrush, 18.2f, 13f, 3.6f, 12f);
                e.Graphics.FillEllipse(markBrush, 18f, 27.5f, 4f, 4f);
            }
        }

        private static void OnPaintFooterDivider(object sender, PaintEventArgs e)
        {
            var panel = sender as Panel;
            if (panel == null) return;
            using (var pen = new Pen(Color.FromArgb(226, 232, 240), 1f))
            {
                e.Graphics.DrawLine(pen, 0, 0, panel.Width, 0);
            }
        }
    }
}
