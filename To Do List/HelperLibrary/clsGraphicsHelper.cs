using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace To_Do_List.HelperLibrary
{
    public static class clsGraphicsHelper
    {
        public static void RoundPanel(Panel panel, PaintEventArgs e, int borderRadius)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Rectangle rect = panel.ClientRectangle;

                path.AddArc(rect.X, rect.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(rect.Width - borderRadius, rect.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(rect.Width - borderRadius, rect.Height - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(rect.X, rect.Height - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseFigure();

                panel.Region = new Region(path);
            }
        }
           

    }
}
