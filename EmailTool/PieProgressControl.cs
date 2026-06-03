using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EmailTool
{
    /// <summary>
    /// A circular pie-chart style progress control that mimics the blue pie animation.
    /// Set Value (0–100) to update the filled arc. Call StartAnimation() / StopAnimation()
    /// for indeterminate spinning mode when no real progress value is available.
    /// </summary>
    public class PieProgressControl : Control
    {
        // ── Public properties ────────────────────────────────────────────────
        private int _value = 0;
        public int Value
        {
            get => _value;
            set
            {
                _value = Math.Max(0, Math.Min(100, value));
                Invalidate();
            }
        }

        private bool _showPercentText = true;
        public bool ShowPercentText
        {
            get => _showPercentText;
            set { _showPercentText = value; Invalidate(); }
        }

        // Dark navy background of the pie disc
        private Color _backCircleColor = Color.FromArgb(0, 0, 180);
        public Color BackCircleColor
        {
            get => _backCircleColor;
            set { _backCircleColor = value; Invalidate(); }
        }

        // Light blue slice that shows elapsed progress
        private Color _progressColor = Color.FromArgb(100, 160, 255);
        public Color ProgressColor
        {
            get => _progressColor;
            set { _progressColor = value; Invalidate(); }
        }

        // ── Animation (indeterminate mode) ───────────────────────────────────
        private Timer _animTimer;
        private float _animAngle = 0f;
        private bool _isAnimating = false;

        public PieProgressControl()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(60, 60);

            _animTimer = new Timer { Interval = 30 };
            _animTimer.Tick += (s, e) =>
            {
                _animAngle = (_animAngle + 6f) % 360f;
                Invalidate();
            };
        }

        /// <summary>Spin the pie indefinitely (indeterminate mode).</summary>
        public void StartAnimation()
        {
            _isAnimating = true;
            _animTimer.Start();
        }

        /// <summary>Stop spinning. The control will render the current Value.</summary>
        public void StopAnimation()
        {
            _isAnimating = false;
            _animTimer.Stop();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            int size = Math.Min(Width, Height) - 4;
            int x = (Width - size) / 2;
            int y = (Height - size) / 2;
            Rectangle rect = new Rectangle(x, y, size, size);

            // ── 1. Dark blue filled disc (background) ────────────────────────
            using (SolidBrush bg = new SolidBrush(_backCircleColor))
                g.FillEllipse(bg, rect);

            // ── 2. Light blue progress slice ─────────────────────────────────
            float startAngle, sweepAngle;
            if (_isAnimating)
            {
                // Indeterminate: a fixed 60° arc that rotates
                startAngle = _animAngle - 270f;  // top of circle = -90°
                sweepAngle = 60f;
            }
            else
            {
                // Determinate: arc from top, clockwise
                startAngle = -90f;
                sweepAngle = 360f * _value / 100f;
            }

            if (sweepAngle > 0)
            {
                using (SolidBrush prog = new SolidBrush(_progressColor))
                    g.FillPie(prog, rect, startAngle, sweepAngle);
            }

            // ── 3. Thin circle border ─────────────────────────────────────────
            using (Pen border = new Pen(Color.FromArgb(60, 80, 160), 1.5f))
                g.DrawEllipse(border, rect);

            // ── 4. Percentage text ────────────────────────────────────────────
            if (_showPercentText && !_isAnimating)
            {
                string text = _value + "%";
                Font f = new Font("Segoe UI", size * 0.18f, FontStyle.Bold, GraphicsUnit.Pixel);
                SizeF ts = g.MeasureString(text, f);
                PointF pt = new PointF(
                    x + (size - ts.Width) / 2f,
                    y + (size - ts.Height) / 2f);
                g.DrawString(text, f, Brushes.White, pt);
                f.Dispose();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _animTimer?.Dispose();
            base.Dispose(disposing);
        }
    }
}