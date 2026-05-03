using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS.DL;
using PMS.BL;

namespace PMS.UI
{
    public partial class Upload_file : Form
    {
        public Upload_file()
        {
            InitializeComponent();
        }
        string file_name;

        private void btn_upload_file_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "PDF and Word Files|*.pdf;*.docx",
                Title = "Select a PDF or DOCX File"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                file_name = Path.GetFileName(filePath);
                byte[] file_bytes = File.ReadAllBytes(filePath);


                txt_file_name.Text = file_name;
                dl_Task_record Record = new dl_Task_record();
                DateTime submit_date = dt_submit_task.Value;
                Record.save_pdf(file_name, file_bytes,submit_date);


            }
        }
        private void btn_save_file_Click(object sender, EventArgs e)
        {
            dl_promotion_record record = new dl_promotion_record();
           // string status = "Submitted";
            //reward reward = new reward();
            //Bonus bonus = new Bonus();
            //bonus.check_date(file_name);
            dl_calculate_reward reward = new dl_calculate_reward();
            reward.compare_dates(file_name);
           // record.update_status_admin(file_name);
            MessageBox.Show("Successfully Added");

        }

        private void Upload_file_Load(object sender, EventArgs e)
        {
            dt_submit_task.Value = DateTime.Now;
            dt_submit_task.Enabled = false;
            dt_submit_task.CustomFormat = "dd/MM/yyyy HH:mm:ss";
        }

        private void dt_submit_task_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
