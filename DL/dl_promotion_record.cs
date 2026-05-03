using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PMS.UI;
using PMS.BL;
using System.Windows.Forms;
using System.IO;



namespace PMS.DL
{
    internal class dl_promotion_record : bl
    {
        private byte[] fileData;
        string connectionString = "Data Source=DESKTOP-FSUIH04;Initial Catalog=pms;Integrated Security=True;TrustServerCertificate=True";
        public bool task_record(string task_name)
        {
            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();
                string query = "EXEC task_record '"+task_name+"';";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    status = reader["status"].ToString();
                    Submit_date = reader.GetDateTime(1);
                    File_name = reader["FileName"].ToString();
                    fileData = (byte[])reader["FileData"];
                    name = reader["name"].ToString(); 
                    con.Close();
                    return true;
                }
                else
                {
                    return false;
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return false;
        }
        public void download()
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.FileName = File_name;
            saveDialog.Filter = "All Files|*.*";
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllBytes(saveDialog.FileName, fileData);
                MessageBox.Show("File downloaded successfully!");
            }
        }

        public List<string> task_name()
        {
            List<string> list = new List<string>();
            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();
                string query = "select tasks from tasks;";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(reader.GetString(0));
                }
                con.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return list;
        }

        public void update(string query)
        {
            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void update_status_admin(string status, string task_name)
        {
            string query = "update tasks set status = '"+status+"' where tasks = '"+task_name+"';";
            update(query);
        }
    }
}
