using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS.UI;

namespace PMS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

            bool check = false;
        private void btn_admin_tasks_Click(object sender, EventArgs e)
        {

        }
        public Form activeform = null;
        public void inparentpanel(Form ChildForm)
        {
            if (activeform != null)
            {
                activeform.Close();
            }
            parent_panel.Controls.Clear();
            activeform = ChildForm;
            //ChildForm.Dock = DockStyle.Fill;
            ChildForm.TopLevel = false;
            ChildForm.FormBorderStyle = FormBorderStyle.None;
            parent_panel.Controls.Add(ChildForm);
            ChildForm.Tag = ChildForm;
            ChildForm.Show();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            //Login login = new Login();
            //login.Show();
        }

        private void btn_view_emp_Click(object sender, EventArgs e)
        {
            FormEmployeeDisplay formEmployeeDisplay = new FormEmployeeDisplay();
            inparentpanel(formEmployeeDisplay);
           //formEmployeeDisplay.Show();
        }

        private void btn_admin_tasks_Click_1(object sender, EventArgs e)
        {
            if(!check)
            {
                btn_add_emp.Visible = true;
                btn_delete_emp.Visible = true;
                btn_update_emp.Visible = true;
                btn_emp_bio.Visible = true;
                btn_assign_tasks.Visible = true;
                check = true;
            }
            else
            {
                btn_add_emp.Visible = false;
                btn_delete_emp.Visible = false;
                btn_update_emp.Visible = false;
                btn_emp_bio.Visible = false;
                btn_assign_tasks.Visible = false;

                check = false;
            }
        }

        private void btn_add_emp_Click(object sender, EventArgs e)
        {
            //add_emp add_Emp = new add_emp();
            //inparentpanel(add_Emp);
        }

        private void btn_delete_emp_Click(object sender, EventArgs e)
        {
            delete_emp delete_Emp = new delete_emp();
            inparentpanel(delete_Emp);
        }

        private void btn_add_emp_Click_1(object sender, EventArgs e)
        {
            add_emp add_Emp = new add_emp();
            inparentpanel(add_Emp);
        }

        private void btn_update_emp_Click(object sender, EventArgs e)
        {
            update_emp update = new update_emp(); 
            inparentpanel(update);
        }

        private void btn_emp_bio_Click(object sender, EventArgs e)
        {
            emp_bio_data Bio_Data = new emp_bio_data();
            inparentpanel(Bio_Data);
        }

        private void btn_tasks_Click(object sender, EventArgs e)
        {
            reward_form reward_Form = new reward_form();
            inparentpanel(reward_Form);
        }

        private void btn_assign_tasks_Click(object sender, EventArgs e)
        {
            tasks_record tasks_Record = new tasks_record();
            inparentpanel(tasks_Record);

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btn_report_Click(object sender, EventArgs e)
        {
            Reports reports = new Reports();
            inparentpanel(reports);
        }
    }
}
