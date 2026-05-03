using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using PMS.BL;
using PMS.UI;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PMS.DL
{
    internal class dl_Task_record
    {
   
        string connectionString = "Data Source=DESKTOP-FSUIH04;Initial Catalog=pms;Integrated Security=True;TrustServerCertificate=True";
  

        public List<string> Get_emp_name()
        {
            List<String> list = new List<String>();
            try
            {
                SqlConnection con = new SqlConnection(connectionString);

                con.Open();
                string query = "select name from emp";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                tasks_record tasks_Record = new tasks_record();
                while (reader.Read())
                {
                    list.Add(reader["name"].ToString());

                }
                con.Close();

                return list;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        } 
        public List<string> Get_emp_cnic(string emp_name)
        {
            List<String> list = new List<String>();

            try
            {
                SqlConnection con = new SqlConnection(connectionString);

                con.Open();
                string query = "select cnic from emp where name = '"+emp_name+"'";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                tasks_record tasks_Record = new tasks_record();
                while (reader.Read())
                {
                    list.Add(reader["cnic"].ToString());

                }
                con.Close();

                return list;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }


        public bool save_pdf(string name, byte[] Bytes,DateTime submit_date)
        {
            try
            {
                string path = "Data Source=DESKTOP-FSUIH04;Initial Catalog=pms;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
                SqlConnection con = new SqlConnection(path);
                string cnic_no = Login.cnic;
                string query = "INSERT INTO Documents(cnic, FileName,submit_date, FileData) VALUES ('" + cnic_no + "','" + name + "','"+submit_date+"', CONVERT(VARBINARY(MAX), '" + Bytes + "'));";
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return false;
        }
    }
}
