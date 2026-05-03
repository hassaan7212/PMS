using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS.BL;

namespace PMS.DL
{
    internal class dl_calculate_reward
    {
        string path = "Data Source=DESKTOP-FSUIH04;Initial Catalog=pms;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        private void save_after_check(string query)
        {
            try
            {
                SqlConnection con = new SqlConnection(path);
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
        public void compare_dates(string task_name)
        {
            try
            {
                SqlConnection con = new SqlConnection(path);
                con.Open();
                string query = "EXEC compare_dates '" + task_name + "';";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    DateTime end_time = reader.GetDateTime(0);
                    DateTime submit_time = reader.GetDateTime(1);
                    int salary = reader.GetInt32(2);
                    string rank = reader.GetString(3);
                    string cnic = reader.GetString(4);
                    Punishment bonus = new Punishment();

                    if (bonus.check_date(end_time, submit_time))
                    {
                        I_promotion give_reward = new reward();
                        int new_salary1 = give_reward.get_reward(salary);
                        //string query2 = "update reward set salary = '" + new_salary1 + "' where cnic = '" + cnic + "'";
                        string query_salary = "UPDATE reward SET salary = salary + "+new_salary1+" WHERE cnic = '"+cnic+"';";

                        save_after_check(query_salary);

                        string query_reward_salary = "UPDATE tasks SET reward_salary = "+new_salary1+" WHERE cnic = '"+cnic+"' and tasks = '"+task_name+"';";

                        save_after_check(query_reward_salary);
                        string query3 = "update tasks set status = 'Submitted' where tasks = '" + task_name + "'";
                        save_after_check(query);

                    }
                    else
                    {
                        Punishment get_punishment = new Punishment();
                        int new_salary2 = get_punishment.get_reward(salary);
                        // string query4 = "update reward set salary = '" + new_salary2 + "' where cnic = '" + cnic + "'";
                        //string query4 = "UPDATE reward SET salary = salary + " + new_salary2 + ", reward_salary = " + new_salary2 + " WHERE cnic = '" + cnic + "';";
                        string query_salary = "UPDATE reward SET salary = salary - " + new_salary2 + " WHERE cnic = '" + cnic + "';";

                        save_after_check(query_salary);

                        string query_salary_punish = "UPDATE tasks SET punish_salary = "+new_salary2+" WHERE cnic = '"+cnic+"' and tasks = '"+task_name+"';";

                        save_after_check(query_salary_punish);
                        string query5 = "update tasks set status = 'Failed' where tasks = '" + task_name + "'";
                        save_after_check(query5);


                    }
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
