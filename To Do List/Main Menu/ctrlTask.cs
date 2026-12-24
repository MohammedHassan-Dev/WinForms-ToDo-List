using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace To_Do_List.Main_Menu
{
    public partial class ctrlTask : UserControl
    {
       // Define a custom event handler delegate with parameters

        public event Action<int> OnTaskDeleted;
        public event Action<int, string> OnTaskUpdated;

        // Create a protected method to raise the event with a parameter
        protected virtual void TaskDeleted(int taskID)
        {
            Action<int> handler = OnTaskDeleted;
            if (handler != null)
            {
                handler(taskID);// Raise the event with the parameter
            }
        }


        protected virtual void TaskUpdated(int TaskID, string NewTitle)
        {
            Action<int,string> handler = OnTaskUpdated;
            if (handler != null)
            {
                handler(TaskID, NewTitle);// Raise the event with the parameter
            }

        }




        private int _TaskID = -1;

        public int TaskID
        {
            get { return _TaskID; }
           private set { _TaskID = value; } 
        }
       
       public string TaskTitle
        {
            get { return txtTitelTask.Text; }
            set {  txtTitelTask.Text = value;}
        }



        public void LoadTaskData(int taskID, string title)
        {
            _TaskID = taskID;
            TaskTitle = title;

            bool isNewTask = (taskID == -1);
            txtTitelTask.ReadOnly = !isNewTask;

            if (isNewTask)
            {
                txtTitelTask.Focus();
                txtTitelTask.SelectionStart = txtTitelTask.Text.Length;
            }
        }




        public ctrlTask()

        {
            InitializeComponent();
        }

        
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if(txtTitelTask.ReadOnly)
            {
                txtTitelTask.ReadOnly = false;
                txtTitelTask.Focus();
            }
            else
            {
                txtTitelTask.ReadOnly =true;
                string newTitle = txtTitelTask.Text.Trim();

                if(!string.IsNullOrWhiteSpace(newTitle) && _TaskID != -1 )
                {
                    TaskUpdated(_TaskID, newTitle);
                }
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(_TaskID != -1)
                TaskDeleted(_TaskID);

        }



        public void SetEditMode(bool enableEdit)
        {
            // غيّر اسم txtTaskTitle إلى اسم مربع النص الفعلي داخل ctrlTask
            txtTitelTask.ReadOnly = !enableEdit;
            if (enableEdit)
            {
                txtTitelTask.Focus();
            }
        }




        public void LoadTaskData(int taskID, string title, DateTime? taskDate = null)
        {
            _TaskID = taskID;
            TaskTitle = title;

            lblTaskDate.Text = taskDate.HasValue
                ? taskDate.Value.ToString("ddd, dd MMM yyyy")
                : string.Empty;

            bool isNewTask = (taskID == -1);
            txtTitelTask.ReadOnly = !isNewTask;

            if (isNewTask)
            {
                txtTitelTask.Focus();
                txtTitelTask.SelectionStart = txtTitelTask.Text.Length;
            }
        }




       



        private void ctrlTask_Load(object sender, EventArgs e)
        {

        }
    }
}
