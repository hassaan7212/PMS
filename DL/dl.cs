using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS.BL;
using PMS;

namespace PMS.DL
{
    internal class dl
    {
        private void database_code(string query)
        {

            try
            {
                string connectionString = "Data Source=DESKTOP-FSUIH04;Initial Catalog=pms;Integrated Security=True;TrustServerCertificate=True";
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Successfully Done");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Your CNIC also exists, change your cnic \n " + ex.Message);

                //MessageBox.Show(ex.Message);
            }
        }
        public void add_emp(bl obj_emp)
        {
            string query = "insert into emp(name,cnic,phone,email,qualification) values('" + obj_emp.name + "','" + obj_emp.cnic + "','" + obj_emp.phone + "','" + obj_emp.email + "','" + obj_emp.quali + "')";
            database_code(query);


        }
        public void delete_emp(bl obj_emp)
        {
            string query = "DELETE FROM emp WHERE name = '" + obj_emp.name + "' and cnic = " + obj_emp.cnic + "";
            database_code(query);



        }
        public void update_emp(bl obj_emp,string name,string cnic)
        {
            string query = "update emp set name = '"+obj_emp.name+ "',cnic = '"+obj_emp.cnic+ "',phone = '"+obj_emp.phone+ "',email = '"+obj_emp.email+ "',qualification = '"+obj_emp.quali+"' where name = '"+name+"' and cnic = '"+cnic+"' ";
            database_code(query);


        }
        public void Add_Task(string cnic, string task_name, DateTime start_time, DateTime end_time, string status)
        {
            string query = "insert into tasks (cnic,tasks,start_time,end_time,status) values ('"+cnic+"','"+task_name+"','"+start_time+"','"+end_time+"','"+status+"' )";
            database_code(query);

        }
        public void add_salary_data(string cnic, int salary, string rank, string serv_duration)
        {
            string query = "insert into reward (cnic,salary,rank,serv_duration) values ('"+cnic+"',"+salary+",'"+rank+"','"+serv_duration+"');";
            database_code(query);

        }
        public List<bl> LoadEmployeeData()
        {
            List< bl > list_show = new List< bl >();
            string connectionString = "Data Source=DESKTOP-FSUIH04;Initial Catalog=pms;Integrated Security=True;TrustServerCertificate=True";
            string query = "SELECT name, phone, cnic FROM emp";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                int y = 65; // starting vertical position
                while (reader.Read())
                {
                    string name = reader["name"].ToString();
                    string cnic = reader["cnic"].ToString();
                    string phone = reader["phone"].ToString();
                    //FormEmployeeDisplay show = new FormEmployeeDisplay(name, cnic, phone);
                    bl BL = new bl(name, cnic, phone);
                    list_show.Add(BL);
                }
 
                return list_show;

            }
        }
    
    }
}
