using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS.UI;

namespace PMS.BL
{
    internal class dl_check_emp : bl
    {

        public bool check_emp(string n, string c)
        {
            try
            {
                string connectionString = "Data Source=DESKTOP-FSUIH04;Initial Catalog=pms;Integrated Security=True;TrustServerCertificate=True";
                SqlConnection con = new SqlConnection(connectionString);

                string query = "SELECT * FROM emp WHERE name = '" + n + "' AND cnic = '" + c + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    con.Close();

                    return true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            return false;
        }
        public bool check_emp(string c)
        {

            string connectionString = "Data Source=DESKTOP-FSUIH04;Initial Catalog=pms;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection con = new SqlConnection(connectionString);
            string query = @" EXEC EmployeeBio '" + c + "'";

            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataReader reader = cmd.ExecuteReader();

            try
            {
                if (reader.Read())
                {
                    if (reader.IsDBNull(0))
                        name = "N/A";
                    else
                        name = reader.GetString(0);

                    if (reader.IsDBNull(1))
                        cnic = "N/A";
                    else
                        cnic = reader.GetString(1);

                    if (reader.IsDBNull(2))
                        phone = "N/A";
                    else
                        phone = reader.GetString(2);

                    if (reader.IsDBNull(3))
                        email = "N/A";
                    else
                        email = reader.GetString(3);

                    if (reader.IsDBNull(4))
                        quali = "N/A";
                    else
                        quali = reader.GetString(4);

                    if (reader.IsDBNull(5))
                        salary = 0;
                    else
                        salary = reader.GetInt32(5);

                    if (reader.IsDBNull(6))
                        rank = "N/A";
                    else
                        rank = reader.GetString(6);

                    if (reader.IsDBNull(7))
                        serv_dur = "N/A";
                    else
                        serv_dur = reader.GetString(7);

                    if (reader.IsDBNull(8))
                        task = "N/A";
                    else
                        task = reader.GetString(8);

                    if (reader.IsDBNull(9))
                        start_time = DateTime.MinValue;
                    else
                        start_time = reader.GetDateTime(9);

                    if (reader.IsDBNull(10))
                        end_time = DateTime.MinValue;
                    else
                        end_time = reader.GetDateTime(10);


                    emp_bio_data obj = new emp_bio_data();
                    con.Close();


                    return true;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return false;
        }

    }
}


