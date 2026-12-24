using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList_DataAccess
{
    public static class clsTaskData
    {

        public static DataTable GetTasksByCategoryID(int categoryID)
        {
            DataTable dt = new DataTable();

            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Tasks WHERE CategoryID = @CategoryID";
            SqlCommand command = new SqlCommand(query, con);
            command.Parameters.AddWithValue("@CategoryID", categoryID);
            try
            {
                con.Open();
                SqlDataReader reader = command.ExecuteReader();
                {
                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public static DataTable GetAllTasks()
        {
            DataTable dt = new DataTable();

            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Tasks";
            SqlCommand command = new SqlCommand(query, con);

            try
            {
                con.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return dt;
        }

        public static bool GetTaskByID(int taskID, ref int categoryID, ref string taskText, ref DateTime taskDate, ref bool isCompleted)
        {
            bool isFound = false;

            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Tasks WHERE TaskID = @TaskID";
            SqlCommand command = new SqlCommand(query, con);
            command.Parameters.AddWithValue("@TaskID", taskID);

            try
            {
                con.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    categoryID = (int)reader["CategoryID"];
                    taskText = reader["TaskText"].ToString();
                    taskDate = (DateTime)reader["TaskDate"];
                    isCompleted = (bool)reader["IsCompleted"];
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return isFound;
        }








        public static int AddNewTask(int CategoryID, string TaskText, DateTime TaskDate, bool IsCompleted)
        {
            int taskID = -1;

            SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Tasks(CategoryID ,TaskText, TaskDate,IsCompleted) 
             VALUES ( @CategoryID,@TaskText,@TaskDate , @IsCompleted);

            SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, conn);

            command.Parameters.AddWithValue("CategoryID", CategoryID);
            command.Parameters.AddWithValue("@TaskText", TaskText);
            command.Parameters.AddWithValue("@TaskDate", TaskDate);
            command.Parameters.AddWithValue("@IsCompleted", IsCompleted);

            try
            {
                conn.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    taskID = insertedID;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return taskID;
        }

        public static bool UpdateTask(int TaskID, string TaskText, DateTime TaskDate, bool IsCompleted)
        {
            int rowsAffected = 0;

            SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"UPDATE Tasks
                             SET   TaskText = @TaskText,
                                   TaskDate = @TaskDate
                                   IsCompleted = @IsCompleted
                                   WHERE TaskID = @TaskID";


            SqlCommand command = new SqlCommand(query, conn);
            command.Parameters.AddWithValue("@TaskID", TaskID);
            command.Parameters.AddWithValue("@TaskText", TaskText);
            command.Parameters.AddWithValue("@TaskDate", TaskDate);
            command.Parameters.AddWithValue("@IsCompleted", IsCompleted);
            try
            {
                conn.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return (rowsAffected > 0);

        }
        public static bool DeleteTask(int TaskID)
        {
            int rowsAffected = 0;
            SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"DELETE FROM Tasks WHERE TaskID = @TaskID";
            SqlCommand command = new SqlCommand(query, conn);
            command.Parameters.AddWithValue("@TaskID", TaskID);

            try
            {
                conn.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return (rowsAffected > 0);
        }


       




    }
}
