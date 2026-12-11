using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MyProject007
{
    public static class Ui3DStyler
    {
        public static void Apply3DToPanels(Control container, Color? accentColor = null)
        {
            Color borderCol = accentColor ?? Color.FromArgb(245, 197, 24);
            var panelsToConvert = new List<Panel>();

            foreach (Control c in container.Controls)
            {
                if (c is Panel pnl && !(c is Ark3DPanel) && !(c is ArkBank3DCardControl))
                {
                    panelsToConvert.Add(pnl);
                }
            }

            foreach (var oldPnl in panelsToConvert)
            {
                var p3d = new Ark3DPanel
                {
                    Name = oldPnl.Name,
                    Location = oldPnl.Location,
                    Size = oldPnl.Size,
                    Anchor = oldPnl.Anchor,
                    Dock = oldPnl.Dock,
                    Visible = oldPnl.Visible,
                    CardTopColor = Color.FromArgb(22, 40, 66),
                    CardBottomColor = Color.FromArgb(13, 24, 42),
                    AccentBorderColor = borderCol,
                    CornerRadius = 16
                };

                while (oldPnl.Controls.Count > 0)
                {
                    Control child = oldPnl.Controls[0];
                    if (child is Label lbl && lbl.BackColor == oldPnl.BackColor)
                    {
                        lbl.BackColor = Color.Transparent;
                    }
                    p3d.Controls.Add(child);
                }

                int index = container.Controls.GetChildIndex(oldPnl);
                container.Controls.Remove(oldPnl);
                container.Controls.Add(p3d);
                container.Controls.SetChildIndex(p3d, index);
                oldPnl.Dispose();
            }
        }
    }
}