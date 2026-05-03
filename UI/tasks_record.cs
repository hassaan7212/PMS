using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using PMS.DL;


namespace PMS.UI
{
    public partial class tasks_record : Form
    {
        dl_Task_record dl_Task_Record = new dl_Task_record();

        public tasks_record()
        {
            InitializeComponent();
        }

        private void dt_end_time_ValueChanged(object sender, EventArgs e)
        {

            //dt_end_time.Value = DateTime.Now;
        }

        private void tasks_record_Load(object sender, EventArgs e)
        {

            dt_start_time.MinDate = DateTime.Now;
            dt_end_time.MinDate = dt_start_time.Value;
            dt_start_time.CustomFormat = "dd/MM/yyyy hh:mm tt";
            dt_end_time.CustomFormat = "dd/MM/yyyy hh:mm tt";
            List<string> list = dl_Task_Record.Get_emp_name();
            foreach(string i in list)
            {
                cmbx_emp_name.Items.Add(i);
            }
         



        }

        private void dt_start_time_ValueChanged(object sender, EventArgs e)
        {
            dt_end_time.MinDate = dt_start_time.Value;
            dt_end_time.Value = dt_start_time.Value.AddHours(1);
            //string name = cmbx_emp_name.Text;
            //List<string> list = dl_Task_Record.Get_emp_cnic(name);
            //foreach (string i in list)
            //{
            //    cmbx_emp_cnic.Items.Add(i);
            //}

        }

        private void cmbx_emp_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            string name = cmbx_emp_name.SelectedItem.ToString();
            List<string> list2 = dl_Task_Record.Get_emp_cnic(name);
            cmbx_emp_cnic.Items.Clear();
            foreach (string i in list2)
            {
                cmbx_emp_cnic.Items.Add(i);
            }
        }

        private void btn_add_task_Click(object sender, EventArgs e)
        {
            string name = cmbx_emp_name.SelectedItem.ToString();
            string cnic = cmbx_emp_cnic.SelectedItem.ToString(); 
            string task_name = txt_task_name.Text;
            DateTime start_time = dt_start_time.Value;
            DateTime end_time = dt_end_time.Value;
            string status = cmbx_status.SelectedItem.ToString(); 

           // dl_Task_record dl_Task_Record = new dl_Task_record();
           dl Dl = new dl();
            Dl.Add_Task(cnic,task_name,start_time, end_time,status);
            //MessageBox.Show("Successfully Added ");
        }

        private void cmbx_emp_cnic_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
