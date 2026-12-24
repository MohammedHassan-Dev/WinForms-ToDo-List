using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using To_Do_List.HelperLibrary;
using To_Do_List.Properties;
using ToDoList_Buisness;

namespace To_Do_List.Main_Menu
{

    public partial class frmTaskMenue : Form
    {
        private ctrlTask _PendingTaskControl = null;
        private clsTaskPanelLayoutHelper _TaskLayout;

        private int _CategoryID = -1;
        private enCategoryType _CategoryType;
        public enum enCategoryType { Personal = 1, business = 2, Sports = 3, Shopping = 4, Work = 5, All = 6 }

        public frmTaskMenue(enCategoryType categoryType)
        {
            InitializeComponent();
            _TaskLayout = new clsTaskPanelLayoutHelper(panel1);

            _CategoryType = categoryType;
            _CategoryID = (int)_CategoryType;

            _ResetDefaultValues();
            _LoadTasks();
        }

        private void _ResetDefaultValues()
        {
            switch (_CategoryType)
            {
                case enCategoryType.Personal:

                    lblTitle.Text = "Personal List";
                    pbChangePic.Image = Resources.Personaldolist128;
                    break;

                case enCategoryType.business:
                    lblTitle.Text = "Business List";
                    pbChangePic.Image = Resources.Busnissdolist128;
                    break;

                case enCategoryType.Sports:
                    lblTitle.Text = "Sport List";
                    pbChangePic.Image = Resources.Sportdolist128;
                    break;

                case enCategoryType.Shopping:
                    lblTitle.Text = "Shopping List";
                    pbChangePic.Image = Resources.Shoppingdolist128;
                    break;

                case enCategoryType.Work:
                    lblTitle.Text = "Work List";
                    pbChangePic.Image = Resources.Workdolist128;
                    break;

                case enCategoryType.All:
                    lblTitle.Text = "All List";
                    pbChangePic.Image = Resources.Alldolist128;
                    break;

                default:
                    lblTitle.Text = "All List";
                    pbChangePic.Image = Resources.Alldolist128;
                    break;

            }
        }

        private ctrlTask _BuildTaskControl(int taskID, string title, DateTime? taskDate = null)
        {
            ctrlTask taskControl = new ctrlTask();
            taskControl.LoadTaskData(taskID, title, taskDate);
            taskControl.OnTaskDeleted += HandleTaskDeleted;
            taskControl.OnTaskUpdated += HandleTaskUpdated;
            return taskControl;
        }





        private void HandleTaskDeleted(int taskID)
        {
            var confirm = MessageBox.Show(
                "Are you sure you want to delete this task?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            if (clsTask.DeleteTask(taskID))
            {
                MessageBox.Show(
                    "Task deleted successfully.",
                    "Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                _LoadTasks();
            }
        }

        private void HandleTaskUpdated(int taskID, string newTitle)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
                return;

            clsTask task = clsTask.Find(taskID);
            if (task != null)
            {
                task.TaskText = newTitle.Trim();

                if (task.Save())
                {
                    MessageBox.Show(
                        "Task updated successfully.",
                        "Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    _LoadTasks();
                }
            }
        }




        private void _LoadTasks()
        {
            _PendingTaskControl = null;
            _TaskLayout.Reset();

            DataTable dtTasks = (_CategoryType == enCategoryType.All)
                ? clsTask.GetAllTasks()
                : clsTask.GetTasksByCategoryID(_CategoryID);

            foreach (DataRow row in dtTasks.Rows)
            {
                int taskID = Convert.ToInt32(row["TaskID"]);
                string taskText = row["TaskText"].ToString();
                DateTime taskDate = row["TaskDate"] != DBNull.Value
                    ? Convert.ToDateTime(row["TaskDate"])
                    : DateTime.Now;

                _TaskLayout.AddControl(_BuildTaskControl(taskID, taskText, taskDate));
            }
        }

        

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (_PendingTaskControl != null && panel1.Controls.Contains(_PendingTaskControl))
            {
                _PendingTaskControl.Focus();
                return;
            }

            ctrlTask newTaskControl = new ctrlTask();
            newTaskControl.LoadTaskData(-1, string.Empty, DateTime.Now);
            newTaskControl.OnTaskDeleted += (id) =>
            {
                _TaskLayout.RemoveAndReflow(newTaskControl);
                if (_PendingTaskControl == newTaskControl)
                    _PendingTaskControl = null;
            };

            _TaskLayout.AddControl(newTaskControl, scrollIntoView: true);
            _PendingTaskControl = newTaskControl;
            newTaskControl.Focus();

        }

        private void btnSaveTask_Click(object sender, EventArgs e)
        {
            if (_PendingTaskControl == null)
            {
                MessageBox.Show("Click Add Task first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string title = _PendingTaskControl.TaskTitle.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a task first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _PendingTaskControl.Focus();
                return;
            }

            clsTask task = new clsTask();
            task.TaskText = title;
            task.CategoryID = (_CategoryType != enCategoryType.All) ? _CategoryID : 1;
            task.TaskDate = DateTime.Now;
            task.IsCompleted = false;

            if (task.Save())
            {
                MessageBox.Show("Task saved", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                _PendingTaskControl = null;
                _LoadTasks();
            }
            else
            {
                MessageBox.Show("Failed to save task. Check database connection.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmTaskMenue_Load(object sender, EventArgs e)
        {

        }
    }
}
