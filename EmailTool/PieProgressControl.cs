using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EmailTool
{
    /// <summary>
    /// Pie-chart style progress indicator used by Form3 (and optionally Form1/Form2).
    ///   • Indeterminate mode  → a coloured arc sweeps continuously (spinning).
    ///   • Determinate mode    → fills a solid arc to <see cref="Value"/> percent
    ///                           and draws the percentage string in the centre.
    /// </summary>
    public class PieProgressControl : Control
    {
        // ── designer-visible colours ──────────────────────────────────
        private Color _backCircleColor = Color.FromArgb(0, 0, 180);
        private Color _progressColor = Color.FromArgb(100, 160, 255);
        private Color _textColor = Color.White;

        public Color BackCircleColor
        {
            get => _backCircleColor;
            set { _backCircleColor = value; Invalidate(); }
        }

        public Color ProgressColor
        {
            get => _progressColor;
            set { _progressColor = value; Invalidate(); }
        }

        // ── state ─────────────────────────────────────────────────────
        private int _value = 0;
        private bool _showPercentText = true;
        private bool _isAnimating = false;

        public int Value
        {
            get => _value;
            set { _value = Math.Max(0, Math.Min(100, value)); if (!_isAnimating) Invalidate(); }
        }

        public bool ShowPercentText
        {
            get => _showPercentText;
            set { _showPercentText = value; Invalidate(); }
        }

        // ── animation internals ───────────────────────────────────────
        private readonly System.Windows.Forms.Timer _timer;
        private float _sweepAngle = 90f;
        private float _startAngle = -90f;
        private const float SpinStep = 6f;   // degrees per tick (~30 ms)

        // ── public API ────────────────────────────────────────────────

        /// <summary>Start indeterminate spinning animation.</summary>
        public void StartAnimation()
        {
            _isAnimating = true;
            _sweepAngle = 90f;
            _startAngle = -90f;
            _showPercentText = false;
            _timer.Start();
        }

        /// <summary>Stop spinning; switches to determinate (arc + % text) rendering.</summary>
        public void StopAnimation()
        {
            _timer.Stop();
            _isAnimating = false;
            Invalidate();
        }

        // ── constructor ───────────────────────────────────────────────

        public PieProgressControl()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint, true);

            Size = new Size(151, 152);

            _timer = new System.Windows.Forms.Timer { Interval = 30 };
            _timer.Tick += (s, e) =>
            {
                _startAngle = (_startAngle + SpinStep) % 360f;
                // sweep pulses between 60° and 270°
                _sweepAngle = 180f + 90f * (float)Math.Sin((_startAngle * Math.PI) / 180.0);
                Invalidate();
            };
        }

        // ── painting ──────────────────────────────────────────────────

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int pad = 4;
            var rect = new RectangleF(pad, pad, Width - pad * 2, Height - pad * 2);

            // background circle
            using (var bgBrush = new SolidBrush(_backCircleColor))
                g.FillEllipse(bgBrush, rect);

            // arc / fill
            using (var fillBrush = new SolidBrush(_progressColor))
            {
                if (_isAnimating)
                {
                    // indeterminate: spinning arc
                    g.FillPie(fillBrush, rect.X, rect.Y, rect.Width, rect.Height,
                              _startAngle, _sweepAngle);
                }
                else
                {
                    // determinate: solid arc proportional to Value
                    float sweep = (_value / 100f) * 360f;
                    if (sweep > 0f)
                        g.FillPie(fillBrush, rect.X, rect.Y, rect.Width, rect.Height,
                                  -90f, sweep);
                }
            }

            // percentage text
            if (!_isAnimating && _showPercentText)
            {
                string txt = $"{_value}%";
                using (var font = new Font("Segoe UI", Math.Max(8f, Width * 0.14f),
                                            FontStyle.Bold, GraphicsUnit.Pixel))
                using (var brush = new SolidBrush(_textColor))
                {
                    SizeF sz = g.MeasureString(txt, font);
                    g.DrawString(txt, font, brush,
                        (Width - sz.Width) / 2f,
                        (Height - sz.Height) / 2f);
                }
            }
            else if (!_isAnimating && !_showPercentText && _value == 0)
            {
                // idle: show dimmed "0%"
                string txt = "0%";
                using (var font = new Font("Segoe UI", Math.Max(8f, Width * 0.14f),
                                            FontStyle.Bold, GraphicsUnit.Pixel))
                using (var brush = new SolidBrush(Color.FromArgb(160, 255, 255, 255)))
                {
                    SizeF sz = g.MeasureString(txt, font);
                    g.DrawString(txt, font, brush,
                        (Width - sz.Width) / 2f,
                        (Height - sz.Height) / 2f);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer?.Dispose();
            base.Dispose(disposing);
        }
    }
}