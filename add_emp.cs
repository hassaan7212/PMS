using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS.BL;
using PMS.DL;
using PMS.UI;

namespace PMS
{
    public partial class add_emp : Form
    {
        public add_emp()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            //string name = txt_emp_name.Text;  
            //string cnic = txt_emp_cnic.Text;
            //string phone = txt_emp_phone.Text;
            //string email = txt_emp_email.Text;
            //string quali = txt_emp_quali.Text;
            //bl obj_bl = new bl(name, cnic, phone, email, quali);
            //dl.add_emp(obj_bl);
            //MessageBox.Show("Successfully Added");
            //string connectionString = "Data Source=DESKTOP-FSUIH04;Initial Catalog=pms;Integrated Security=True;TrustServerCertificate=True";
            //SqlConnection con = new SqlConnection(connectionString);
            //string query = "insert into emp(name,cnic,phone,email,qualification) values('"+name+"','"+cnic+"','"+phone+"','"+email+"','"+quali+"')";
            //con.Open();
            //SqlCommand cmd = new SqlCommand(query, con);
            //cmd.ExecuteNonQuery();
            //con.Close();
        }
       // string cnic;
        private void btn_add_Click(object sender, EventArgs e)
        {

            string name = txt_emp_name.Text;
            string cnic = txt_emp_cnic.Text;
            string phone = txt_emp_phone.Text;
            string email = txt_emp_email.Text;
            string quali = txt_emp_quali.Text;
            dl_check_emp dl_Check = new dl_check_emp();
            if (name != "" && cnic != "" && phone != "" && email != "" && quali != "" )
            {
                if(!dl_Check.check_emp(name, cnic))
                { 
                    bl obj_bl = new bl(name, cnic, phone, email, quali);
                    dl dl_class = new dl();
                    dl_class.add_emp(obj_bl);
                    btn_reward_table_data.Visible = true;
                    label2.Visible = true;
                    //MessageBox.Show("Successfully Added");
                }
                else
                {
                    MessageBox.Show("This user also exists !");
                }
            }
            else
            {
                MessageBox.Show("Enter all the fields");

            }

        }

        private void txt_emp_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void add_emp_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btn_reward_table_data_Click(object sender, EventArgs e)
        {
            reward_table_data data = new reward_table_data();
            reward_table_data reward_Table_Data = new reward_table_data();
            reward_Table_Data.Show();
           // data.getcnic(cnic);

        }
    }
}
