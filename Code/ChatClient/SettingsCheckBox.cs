using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace ChatClient
{
    internal sealed class SettingsCheckBox : CheckBox
    {
        internal bool DarkMode { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Enabled || !DarkMode || SystemInformation.HighContrast)
            {
                base.OnPaint(e);
                return;
            }

            // This paint path owns the background as well as the disabled caption.
            using (var background = new SolidBrush(Parent?.BackColor ?? BackColor))
                e.Graphics.FillRectangle(background, e.ClipRectangle);

            var state = Checked ? CheckBoxState.CheckedDisabled : CheckBoxState.UncheckedDisabled;
            Size glyph = CheckBoxRenderer.GetGlyphSize(e.Graphics, state);
            var origin = new Point(Padding.Left, (ClientSize.Height - glyph.Height) / 2);
            CheckBoxRenderer.DrawCheckBox(e.Graphics, origin, state);
            int left = origin.X + glyph.Width + LogicalToDeviceUnits(4);
            var caption = Rectangle.FromLTRB(left, Padding.Top, ClientSize.Width - Padding.Right,
                ClientSize.Height - Padding.Bottom);
            TextRenderer.DrawText(e.Graphics, Text, Font, caption, ForeColor,
                TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                TextFormatFlags.NoPrefix);
        }
    }
}
