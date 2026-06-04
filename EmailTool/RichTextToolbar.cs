using System;
using System.Drawing;
using System.Windows.Forms;

namespace EmailTool
{
    public class RichTextToolbar : Panel
    {
        private RichTextBox _target;

        // Buttons
        private ToolStripButton btnBold, btnItalic, btnUnderline;
        private ToolStripButton btnAlignLeft, btnAlignCenter, btnAlignRight;
        private ToolStripButton btnBullet;
        private ToolStripButton btnFontColor;
        private ToolStripComboBox cmbFontFamily, cmbFontSize;
        private ToolStrip strip;

        public RichTextToolbar()
        {
            this.Height = 32;
            this.Dock = DockStyle.None;

            strip = new ToolStrip();
            strip.Dock = DockStyle.Fill;
            strip.BackColor = Color.FromArgb(235, 238, 245);
            strip.GripStyle = ToolStripGripStyle.Hidden;
            strip.Renderer = new ToolStripProfessionalRenderer(new FlatColorTable());

            // Font Family
            cmbFontFamily = new ToolStripComboBox();
            cmbFontFamily.Width = 130;
            cmbFontFamily.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (FontFamily ff in FontFamily.Families)
                cmbFontFamily.Items.Add(ff.Name);
            cmbFontFamily.SelectedItem = "Segoe UI";
            cmbFontFamily.SelectedIndexChanged += (s, e) => ApplyFont();

            // Font Size
            cmbFontSize = new ToolStripComboBox();
            cmbFontSize.Width = 48;
            cmbFontSize.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (var sz in new[] { "8", "9", "10", "11", "12", "14", "16", "18", "20", "24", "28", "32", "36", "48", "72" })
                cmbFontSize.Items.Add(sz);
            cmbFontSize.SelectedItem = "9";
            cmbFontSize.SelectedIndexChanged += (s, e) => ApplyFont();

            // Bold
            btnBold = MakeButton("B", "Bold (Ctrl+B)");
            btnBold.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnBold.Click += (s, e) => ToggleStyle(FontStyle.Bold);

            // Italic
            btnItalic = MakeButton("I", "Italic (Ctrl+I)");
            btnItalic.Font = new Font("Segoe UI", 9f, FontStyle.Italic);
            btnItalic.Click += (s, e) => ToggleStyle(FontStyle.Italic);

            // Underline
            btnUnderline = MakeButton("U", "Underline (Ctrl+U)");
            btnUnderline.Font = new Font("Segoe UI", 9f, FontStyle.Underline);
            btnUnderline.Click += (s, e) => ToggleStyle(FontStyle.Underline);

            // Align
            btnAlignLeft = MakeButton("≡←", "Align Left");
            btnAlignCenter = MakeButton("≡", "Align Center");
            btnAlignRight = MakeButton("≡→", "Align Right");
            btnAlignLeft.Click += (s, e) => SetAlignment(HorizontalAlignment.Left);
            btnAlignCenter.Click += (s, e) => SetAlignment(HorizontalAlignment.Center);
            btnAlignRight.Click += (s, e) => SetAlignment(HorizontalAlignment.Right);

            // Bullet
            btnBullet = MakeButton("•≡", "Bullet List");
            btnBullet.Click += (s, e) => InsertBullet();

            // Font Color
            btnFontColor = MakeButton("A▾", "Font Color");
            btnFontColor.Click += (s, e) => PickColor();

            // Build strip
            strip.Items.Add(cmbFontFamily);
            strip.Items.Add(cmbFontSize);
            strip.Items.Add(new ToolStripSeparator());
            strip.Items.Add(btnBold);
            strip.Items.Add(btnItalic);
            strip.Items.Add(btnUnderline);
            strip.Items.Add(new ToolStripSeparator());
            strip.Items.Add(btnAlignLeft);
            strip.Items.Add(btnAlignCenter);
            strip.Items.Add(btnAlignRight);
            strip.Items.Add(new ToolStripSeparator());
            strip.Items.Add(btnBullet);
            strip.Items.Add(btnFontColor);

            this.Controls.Add(strip);
        }

        /// <summary>Call this after InitializeComponent() to link the toolbar to a RichTextBox.</summary>
        public void AttachTo(RichTextBox rtb)
        {
            _target = rtb;
            rtb.SelectionChanged += RtbSelectionChanged;
            rtb.KeyDown += RtbKeyDown;
        }

        private ToolStripButton MakeButton(string text, string tooltip)
        {
            return new ToolStripButton
            {
                Text = text,
                ToolTipText = tooltip,
                AutoSize = true,
                DisplayStyle = ToolStripItemDisplayStyle.Text
            };
        }

        // ── Apply font family + size ─────────────────────────────

        private void ApplyFont()
        {
            if (_target == null || _target.SelectionLength == 0) return;
            string family = cmbFontFamily.SelectedItem?.ToString() ?? "Segoe UI";
            if (!float.TryParse(cmbFontSize.SelectedItem?.ToString(), out float size)) size = 9f;
            _target.SelectionFont = new Font(family, size, _target.SelectionFont?.Style ?? FontStyle.Regular);
        }

        // ── Toggle bold / italic / underline ────────────────────

        private void ToggleStyle(FontStyle style)
        {
            if (_target == null) return;
            Font current = _target.SelectionFont ?? _target.Font;
            FontStyle newStyle = current.Style ^ style;
            _target.SelectionFont = new Font(current.FontFamily, current.Size, newStyle);
        }

        // ── Paragraph alignment ──────────────────────────────────

        private void SetAlignment(HorizontalAlignment align)
        {
            if (_target == null) return;
            _target.SelectionAlignment = align;
        }

        // ── Bullet list (simple prefix) ──────────────────────────

        private void InsertBullet()
        {
            if (_target == null) return;
            _target.SelectionBullet = !_target.SelectionBullet;
        }

        // ── Font color picker ────────────────────────────────────

        private void PickColor()
        {
            if (_target == null) return;
            using (ColorDialog cd = new ColorDialog { Color = _target.SelectionColor })
            {
                if (cd.ShowDialog() == DialogResult.OK)
                    _target.SelectionColor = cd.Color;
            }
        }

        // ── Sync toolbar state with caret position ───────────────

        private void RtbSelectionChanged(object sender, EventArgs e)
        {
            if (_target?.SelectionFont == null) return;
            Font f = _target.SelectionFont;
            btnBold.Checked = f.Bold;
            btnItalic.Checked = f.Italic;
            btnUnderline.Checked = f.Underline;

            if (cmbFontFamily.Items.Contains(f.Name))
                cmbFontFamily.SelectedItem = f.Name;

            string sz = ((int)f.Size).ToString();
            if (cmbFontSize.Items.Contains(sz))
                cmbFontSize.SelectedItem = sz;
        }

        // ── Keyboard shortcuts ───────────────────────────────────

        private void RtbKeyDown(object sender, KeyEventArgs e)
        {
            if (!e.Control) return;
            if (e.KeyCode == Keys.B) { ToggleStyle(FontStyle.Bold); e.SuppressKeyPress = true; }
            if (e.KeyCode == Keys.I) { ToggleStyle(FontStyle.Italic); e.SuppressKeyPress = true; }
            if (e.KeyCode == Keys.U) { ToggleStyle(FontStyle.Underline); e.SuppressKeyPress = true; }
        }
    }

    // Flat color table for the ToolStrip
    internal class FlatColorTable : ProfessionalColorTable
    {
        public override Color ToolStripGradientBegin => Color.FromArgb(235, 238, 245);
        public override Color ToolStripGradientMiddle => Color.FromArgb(235, 238, 245);
        public override Color ToolStripGradientEnd => Color.FromArgb(235, 238, 245);
        public override Color MenuStripGradientBegin => Color.FromArgb(235, 238, 245);
        public override Color MenuStripGradientEnd => Color.FromArgb(235, 238, 245);
        public override Color ButtonSelectedHighlight => Color.FromArgb(200, 215, 235);
        public override Color ButtonCheckedHighlight => Color.FromArgb(180, 200, 230);
    }
}