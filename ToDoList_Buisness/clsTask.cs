using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList_DataAccess;

namespace ToDoList_Buisness
{
    public class clsTask
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int CategoryID { get; set; }
        public int TaskID { get; set; }
        public string TaskText { get; set; }
        public DateTime TaskDate { get; set; }
        public bool IsCompleted { get; set; }

        // Constructor للفارغ (حالة الإضافة)
        public clsTask()
        {
            this.CategoryID = -1;
            this.TaskID = -1;
            this.TaskText = "";
            this.TaskDate = DateTime.Now;
            this.IsCompleted = false;
            Mode = enMode.AddNew;
        }

        // Constructor للـ Parametrized (حالة التعديل أو جلب البيانات)
        public clsTask(int categoryID, int taskID, string taskText, DateTime taskDate, bool isCompleted)
        {
            this.CategoryID = categoryID;
            this.TaskID = taskID;
            this.TaskText = taskText;
            this.TaskDate = taskDate;
            this.IsCompleted = isCompleted;
            Mode = enMode.Update;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTask())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateTask();

                default:
                    return false;
            }
        }
        private bool _AddNewTask()
        {
            //call DataAccess Layer 
            this.TaskID = clsTaskData.AddNewTask(this.CategoryID, this.TaskText, this.TaskDate, this.IsCompleted);
            return (this.TaskID != -1);
                
        }
        public  bool _UpdateTask()
        {
            return clsTaskData.UpdateTask(this.TaskID,this.TaskText,this.TaskDate,this.IsCompleted);
        }

        public  static bool DeleteTask(int TaskID)
        {
            return clsTaskData.DeleteTask(TaskID);
        }

        public static DataTable GetTasksByCategoryID(int categoryID)
        {
            return clsTaskData.GetTasksByCategoryID(categoryID);
        }


        public static DataTable GetAllTasks()
        {
            return clsTaskData.GetAllTasks();
        }

        public static clsTask Find(int taskID)
        {
            int categoryID = -1;
            string taskText = "";
            DateTime taskDate = DateTime.Now;
            bool isCompleted = false;

            if (clsTaskData.GetTaskByID(taskID, ref categoryID, ref taskText, ref taskDate, ref isCompleted))
            {
                return new clsTask(categoryID, taskID, taskText, taskDate, isCompleted);
            }

            return null;
        }
    }
}
