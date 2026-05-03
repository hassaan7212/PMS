using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS.BL;
using PMS.DL;
//using PMS.BL;

namespace PMS.UI
{
    public partial class update_emp : Form
    {
        public update_emp()
        {
            InitializeComponent();
        }

        private void txt_emp_cnic_TextChanged(object sender, EventArgs e)
        {

        }
        string n;
        string c;
        private void btn_check_update_Click(object sender, EventArgs e)
        {
            n = txt_emp_name.Text;
            c = txt_emp_cnic.Text;
            if (n != "" && c != "")
            {
                bl obj_bl = new bl(n, c);
                dl_check_emp bl_check = new dl_check_emp();
                //if (bl_check.check_emp(n, c))
                //{
                    if (bl_check.check_emp(n, c))
                    {
                        dl dl_class = new dl();
                        txt_updated_name.Visible = true;
                        txt_updated_cnic.Visible = true;
                        txt_updated_phone.Visible = true;
                        txt_updated_email.Visible = true;
                        txt_updated_quali.Visible = true;
                        lbl_name.Visible = true;
                        lbl_cnic.Visible = true;
                        lbl_phone.Visible = true;
                        lbl_email.Visible = true;
                        lbl_quali.Visible = true;
                        btn_updated.Visible = true;

                        //string name = txt_updated_name.Text;
                        //string cnic = txt_updated_cnic.Text;
                        //string phone = txt_updated_phone.Text;
                        //string email = txt_updated_email.Text;
                        //string quali = txt_updated_quali.Text;
                        //if (name != "" && cnic != "" && phone != "" && email != "" && quali != "")
                        //{
                        //    bl bl_class = new bl(name, cnic, phone, email, quali);
                        //    dl class_dl = new dl();
                        //    dl_class.update_emp(obj_bl,n,c);
                        //    MessageBox.Show("Successfully Updated");
                        //}
                        //else
                        //{
                        //    MessageBox.Show("Enter all the fields");

                        //}

                    }
                    else
                    {
                        MessageBox.Show("Record not found ! \n Enter correct data");
                       // MessageBox.Show("Enter correct data ");

                    }
               // }
              


            }
            else
            {
                MessageBox.Show("Enter all recuired data ");

            }
        }

        private void btn_updated_Click(object sender, EventArgs e)
        {
            string name = txt_updated_name.Text;
            string cnic = txt_updated_cnic.Text;
            string phone = txt_updated_phone.Text;
            string email = txt_updated_email.Text;
            string quali = txt_updated_quali.Text;
            if (name != "" && cnic != "" && phone != "" && email != "" && quali != "")
            {
                bl bl_class = new bl(name, cnic, phone, email, quali);
                dl class_dl = new dl();
                class_dl.update_emp(bl_class, n, c);
                //MessageBox.Show("Successfully Updated");
            }
            else
            {
                MessageBox.Show("Enter all the fields");

            }
        }
    }
}
