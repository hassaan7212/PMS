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
//using PMS.BL;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace PMS
{
    public partial class delete_emp : Form
    {
        public delete_emp()
        {
            InitializeComponent();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            string name = txt_emp_name.Text;
            string cnic = txt_emp_cnic.Text;
            if (name != "" && cnic != "")
            {
                bl obj_bl = new bl(name, cnic);
                dl_check_emp bl_check = new dl_check_emp();
                if (bl_check.check_emp(name, cnic))
                {
                    dl dl_class = new dl();

                    dl_class.delete_emp(obj_bl);
                    MessageBox.Show("Successfully Deleted");

                }
                else
                {
                    MessageBox.Show("Record not found !");
                    MessageBox.Show("Enter correct data ");

                }
            }
            else
            {
                    MessageBox.Show("Enter all recuired data ");

            }
        }
    }
}
