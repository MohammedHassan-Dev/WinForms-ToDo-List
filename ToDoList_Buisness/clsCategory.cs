using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList_DataAccess;

namespace ToDoList_Buisness
{
    public class clsCategory
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }

        clsCategory()
        {
            this.CategoryID = -1;
            this.CategoryName = "";
        }
        clsCategory(int categoryID, string categoryName)
        {
            this.CategoryID = categoryID;
            this.CategoryName = categoryName;
        }
        public static DataTable GetAllCategories()
        {
            return clsCategoryData.GetAllCategories();
        }

    }
}
