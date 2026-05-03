using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        public static string cnic;
        private void btn_login_Click(object sender, EventArgs e)
        {
        
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btn_login_Click_1(object sender, EventArgs e)
        {
            string name = txt_login_name.Text;
            cnic = txt_login_cnic.Text;
            dl_check_emp Check_Emp = new dl_check_emp();
            if (name != "" && cnic != "")
            {
                if (name == "Arsh" && cnic == "123")
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else if (Check_Emp.check_emp(name, cnic))
                {
                    MessageBox.Show("Logged in Successfully ");
                    Upload_file upload_File = new Upload_file();
                    upload_File.Show();
                }
                else
                {
                    MessageBox.Show("Incorrect !");

                }
            }
            else
            {
                MessageBox.Show("Fill all the requirements !");

            }
        }
    }
}
