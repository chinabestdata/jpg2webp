using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace img2webp
{
    /// <summary>
    /// 带圆角与细边框的现代卡片容器。
    /// </summary>
    public class RoundedCardPanel : Panel
    {
        private Color _borderColor = Color.FromArgb(220, 227, 236);
        private int _cornerRadius = 10;

        public RoundedCardPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            ResizeRedraw = true;
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; Invalidate(); }
        }

        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = CreateRoundedRect(rect, _cornerRadius))
            using (SolidBrush bgBrush = new SolidBrush(BackColor))
            using (Pen borderPen = new Pen(_borderColor, 1f))
            {
                if (Parent != null)
                {
                    using (SolidBrush parentBrush = new SolidBrush(Parent.BackColor))
                    {
                        e.Graphics.FillRectangle(parentBrush, ClientRectangle);
                    }
                }

                e.Graphics.FillPath(bgBrush, path);
                e.Graphics.DrawPath(borderPen, path);
            }
        }

        internal static GraphicsPath CreateRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// 带舒适内边距与焦点高亮边框的文本输入框。
    /// </summary>
    public class StyledInputBox : Panel
    {
        private readonly TextBox _innerTextBox;
        private readonly Color _normalBorder = Color.FromArgb(203, 213, 225);
        private readonly Color _focusBorder = Color.FromArgb(30, 58, 95);
        private bool _focused;

        public StyledInputBox()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            Padding = new Padding(12, 8, 12, 6);
            Cursor = Cursors.IBeam;

            _innerTextBox = new TextBox();
            _innerTextBox.BorderStyle = BorderStyle.None;
            _innerTextBox.Dock = DockStyle.Fill;
            _innerTextBox.BackColor = Color.White;
            _innerTextBox.ForeColor = Color.FromArgb(15, 23, 42);
            _innerTextBox.Enter += OnInnerEnter;
            _innerTextBox.Leave += OnInnerLeave;
            _innerTextBox.DragEnter += OnInnerDragEnter;
            _innerTextBox.DragDrop += OnInnerDragDrop;
            _innerTextBox.TextChanged += OnInnerTextChanged;

            Controls.Add(_innerTextBox);
            Click += OnContainerClick;
        }

        public override Font Font
        {
            get { return base.Font; }
            set
            {
                base.Font = value;
                if (_innerTextBox != null)
                {
                    _innerTextBox.Font = value;
                }
            }
        }

        public override string Text
        {
            get { return _innerTextBox.Text; }
            set { _innerTextBox.Text = value ?? string.Empty; }
        }

        public override bool AllowDrop
        {
            get { return base.AllowDrop; }
            set
            {
                base.AllowDrop = value;
                if (_innerTextBox != null)
                {
                    _innerTextBox.AllowDrop = value;
                }
            }
        }

        public new event DragEventHandler DragEnter;
        public new event DragEventHandler DragDrop;
        public new event EventHandler TextChanged;

        public void Clear()
        {
            _innerTextBox.Clear();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Color bg = Enabled ? Color.White : Color.FromArgb(248, 250, 252);
            BackColor = bg;
            _innerTextBox.BackColor = bg;
            _innerTextBox.Enabled = Enabled;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color border = _focused && Enabled ? _focusBorder : _normalBorder;
            float penWidth = _focused && Enabled ? 1.5f : 1f;

            using (GraphicsPath path = RoundedCardPanel.CreateRoundedRect(rect, 6))
            using (SolidBrush bgBrush = new SolidBrush(BackColor))
            using (Pen borderPen = new Pen(border, penWidth))
            {
                if (Parent != null)
                {
                    using (SolidBrush parentBrush = new SolidBrush(Parent.BackColor))
                    {
                        e.Graphics.FillRectangle(parentBrush, ClientRectangle);
                    }
                }

                e.Graphics.FillPath(bgBrush, path);
                e.Graphics.DrawPath(borderPen, path);
            }
        }

        private void OnContainerClick(object sender, EventArgs e)
        {
            _innerTextBox.Focus();
        }

        private void OnInnerEnter(object sender, EventArgs e)
        {
            _focused = true;
            Invalidate();
        }

        private void OnInnerLeave(object sender, EventArgs e)
        {
            _focused = false;
            Invalidate();
        }

        private void OnInnerDragEnter(object sender, DragEventArgs e)
        {
            if (DragEnter != null)
            {
                DragEnter(this, e);
            }
        }

        private void OnInnerDragDrop(object sender, DragEventArgs e)
        {
            if (DragDrop != null)
            {
                DragDrop(this, e);
            }
        }

        private void OnInnerTextChanged(object sender, EventArgs e)
        {
            if (TextChanged != null)
            {
                TextChanged(this, e);
            }
        }
    }

    /// <summary>
    /// 现代扁平圆角进度条控件。
    /// </summary>
    public class ModernProgressBar : Control
    {
        private int _minimum = 0;
        private int _maximum = 100;
        private int _value = 0;
        private Color _fillColor = Color.FromArgb(201, 36, 36);

        public ModernProgressBar()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        public int Minimum
        {
            get { return _minimum; }
            set { _minimum = value; Invalidate(); }
        }

        public int Maximum
        {
            get { return _maximum; }
            set { _maximum = Math.Max(_minimum + 1, value); Invalidate(); }
        }

        public int Value
        {
            get { return _value; }
            set
            {
                _value = Math.Max(_minimum, Math.Min(_maximum, value));
                Invalidate();
            }
        }

        public Color FillColor
        {
            get { return _fillColor; }
            set { _fillColor = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle trackRect = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = Math.Max(2, Height / 2);

            using (GraphicsPath trackPath = RoundedCardPanel.CreateRoundedRect(trackRect, radius))
            using (SolidBrush trackBrush = new SolidBrush(Color.FromArgb(226, 232, 240)))
            {
                e.Graphics.FillPath(trackBrush, trackPath);
            }

            double range = Math.Max(1, _maximum - _minimum);
            double ratio = (_value - _minimum) / range;
            int fillWidth = (int)Math.Round(ratio * (Width - 1));
            if (fillWidth <= 0)
            {
                return;
            }

            int clampedWidth = Math.Max(Math.Min(fillWidth, Width - 1), Math.Min(Height - 1, Width - 1));
            Rectangle fillRect = new Rectangle(0, 0, clampedWidth, Height - 1);
            using (GraphicsPath fillPath = RoundedCardPanel.CreateRoundedRect(fillRect, radius))
            using (SolidBrush fillBrush = new SolidBrush(_fillColor))
            {
                e.Graphics.FillPath(fillBrush, fillPath);
            }
        }
    }
}
