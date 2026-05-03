using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS.DL;
using PMS.BL;

namespace PMS.UI
{
    public partial class reward_form : Form
    {
        public reward_form()
        {
            InitializeComponent();
        }

        dl_promotion_record dl_Promotion_Record = new dl_promotion_record();
        private void reward_form_Load(object sender, EventArgs e)
        {
            dt_submit_date.CustomFormat = "dd/MM/yyyy hh:mm tt";
            List<string> list = new List<string>();
            //dt_submit_date.CustomFormat = "dd/MM/yyyy hh:mm tt";
            //string task_name = cmbx_task_name.ValueMember;
            list = dl_Promotion_Record.task_name();
            foreach (string task in list)
            {
                cmbx_task_name.Items.Add(task);
            }
        }

        private void dt_submit_date_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txt_emp_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbx_task_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            string task_name = cmbx_task_name.Text;
            if (dl_Promotion_Record.task_record(task_name))
            {
                txt_emp_name.Text = dl_Promotion_Record.name;
                dt_submit_date.Value = dl_Promotion_Record.Submit_date;
                txt_task_status.Text = dl_Promotion_Record.status;
                txt_file_name.Text = dl_Promotion_Record.File_name;
            }
            else
            {
                MessageBox.Show("Task not submitted");
            }
        }

        private void btn_save_admin_status_Click(object sender, EventArgs e)
        {
            string task_name = cmbx_task_name.Text;

            string status = cmbx_admin_status.Text;
            dl_Promotion_Record.update_status_admin(status, task_name);
            MessageBox.Show("Updated status successfully");
        }

        private void btn_download_Click(object sender, EventArgs e)
        {
            dl_Promotion_Record.download();


        }
    }
}
