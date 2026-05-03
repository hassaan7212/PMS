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

namespace PMS.UI
{
    public partial class reward_table_data : Form
    {
        public reward_table_data()
        {
            InitializeComponent();
        }
        //string cnic;
        //public void getcnic(string cnic)
        //{
        //    this.cnic = cnic;
        //}
        private void reward_table_data_Load(object sender, EventArgs e)
        {

        }

        private void btn_save_reward_table_Click(object sender, EventArgs e)
        {
            string cnic = txt_cnic.Text;
            int salary = Convert.ToInt32(txt_salary.Text);
            string rank = txt_rank.Text;
            string serv_duration = txt_serv_duration.Text;
            dl DL = new dl();
            DL.add_salary_data(cnic,salary, rank, serv_duration);
        }
    }
}
