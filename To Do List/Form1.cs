using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using To_Do_List.Main_Menu;

namespace To_Do_List
{
    public partial class frmMainDoList : Form
    {
        public frmMainDoList()
        {
            InitializeComponent();
        }

        private void btnInter_Click(object sender, EventArgs e)
        {
            int borderRadius = 20;
            Rectangle rect = panel1.ClientRectangle;

            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(rect.Width - borderRadius, rect.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(rect.Width - borderRadius, rect.Height - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(rect.X, rect.Height - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseFigure();

                panel1.Region = new Region(path);
            }

             frmMain_menu frmMain_Menu = new frmMain_menu();
            frmMain_Menu.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            int borderRadius = 20;
            Rectangle rect = panel1.ClientRectangle;

            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(rect.Width - borderRadius, rect.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(rect.Width - borderRadius, rect.Height - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(rect.X, rect.Height - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseFigure();

                panel1.Region = new Region(path);
            }
        }
    }
}
