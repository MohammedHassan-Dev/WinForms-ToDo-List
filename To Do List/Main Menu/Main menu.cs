using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using To_Do_List.HelperLibrary;

namespace To_Do_List.Main_Menu
{
    public partial class frmMain_menu : Form
    {

       

       

       
        public frmMain_menu()
        {
            InitializeComponent();
           
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            clsGraphicsHelper.RoundPanel(pnlPersonal, e, 20);
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

            clsGraphicsHelper.RoundPanel(pnlBusiness, e, 20);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            clsGraphicsHelper.RoundPanel(pnlSport, e, 20);
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {
            clsGraphicsHelper.RoundPanel(pnlShopping, e, 20);
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            clsGraphicsHelper.RoundPanel(pnlWork, e, 20);
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {
            clsGraphicsHelper.RoundPanel(pnlAll, e, 20);
        }



        private void pbPersonal_Click(object sender, EventArgs e)
        {
            frmTaskMenue frmTask = new frmTaskMenue(frmTaskMenue.enCategoryType.Personal);
            frmTask.ShowDialog();
        }

        private void frmMain_menu_Load(object sender, EventArgs e)
        {

        }

        private void PbBuisness_Click(object sender, EventArgs e)
        {
            frmTaskMenue frmTask = new frmTaskMenue(frmTaskMenue.enCategoryType.business);
            frmTask.ShowDialog();
        }

        private void PbSportList_Click(object sender, EventArgs e)
        {
            frmTaskMenue frmTask = new frmTaskMenue(frmTaskMenue.enCategoryType.Sports);
            frmTask.ShowDialog();
        }

        private void PbShoppingList_Click(object sender, EventArgs e)
        {
            frmTaskMenue frmTask = new frmTaskMenue(frmTaskMenue.enCategoryType.Shopping);
            frmTask.ShowDialog();
        }

        private void PbWorkList_Click(object sender, EventArgs e)
        {
            frmTaskMenue frmTask = new frmTaskMenue(frmTaskMenue.enCategoryType.Work);
            frmTask.ShowDialog();
        }

        private void PbAllList_Click(object sender, EventArgs e)
        {
            frmTaskMenue frmTask = new frmTaskMenue(frmTaskMenue.enCategoryType.All);
            frmTask.ShowDialog();
        }
    }
}
