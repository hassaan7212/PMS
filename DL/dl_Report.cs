using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS.UI;

namespace PMS.DL
{
    internal class dl_Report : Reports
    {
        //private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        //private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        //private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        //private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        //private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        //private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        //private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        //private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;

        //public static void LoadReportData()
        public static void LoadReportData(DataGridView grid_report)

        {
            string path = "Data Source=DESKTOP-FSUIH04;Initial Catalog=pms;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";


            SqlConnection con = new SqlConnection(path);
            try
            {
                con.Open();
                string query = "EXEC Reports_data;";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                grid_report.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    grid_report.Columns["empname"].HeaderText = "Employee Name";
                    grid_report.Columns["taskname"].HeaderText = "Task Name";
                    grid_report.Columns["status"].HeaderText = "Status";
                    grid_report.Columns["reward_punishment"].HeaderText = "Reward/Punishment";
                    grid_report.Columns["reward_salary"].HeaderText = "Reward Amount";
                    grid_report.Columns["punish_salary"].HeaderText = "Punishment Amount";
                    grid_report.Columns["salary"].HeaderText = "Final Salary";
                    grid_report.Columns["rank"].HeaderText = "Rank";

                }

               grid_report.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
               grid_report.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            
        }

        //private void InitializeComponent()
        //{
        //    this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        //    this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        //    this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        //    this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        //    this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        //    this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        //    this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        //    this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        //    this.SuspendLayout();
        //    // 
        //    // dataGridViewTextBoxColumn1
        //    // 
        //    this.dataGridViewTextBoxColumn1.DataPropertyName = "empname";
        //    this.dataGridViewTextBoxColumn1.HeaderText = "empname";
        //    this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
        //    // 
        //    // dataGridViewTextBoxColumn2
        //    // 
        //    this.dataGridViewTextBoxColumn2.DataPropertyName = "taskname";
        //    this.dataGridViewTextBoxColumn2.HeaderText = "taskname";
        //    this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
        //    // 
        //    // dataGridViewTextBoxColumn3
        //    // 
        //    this.dataGridViewTextBoxColumn3.DataPropertyName = "status";
        //    this.dataGridViewTextBoxColumn3.HeaderText = "status";
        //    this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
        //    // 
        //    // dataGridViewTextBoxColumn4
        //    // 
        //    this.dataGridViewTextBoxColumn4.DataPropertyName = "reward_punishment";
        //    this.dataGridViewTextBoxColumn4.HeaderText = "reward_punishment";
        //    this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
        //    // 
        //    // dataGridViewTextBoxColumn5
        //    // 
        //    this.dataGridViewTextBoxColumn5.DataPropertyName = "reward_salary";
        //    this.dataGridViewTextBoxColumn5.HeaderText = "reward_salary";
        //    this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
        //    // 
        //    // dataGridViewTextBoxColumn6
        //    // 
        //    this.dataGridViewTextBoxColumn6.DataPropertyName = "punish_salary";
        //    this.dataGridViewTextBoxColumn6.HeaderText = "punish_salary";
        //    this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
        //    // 
        //    // dataGridViewTextBoxColumn7
        //    // 
        //    this.dataGridViewTextBoxColumn7.DataPropertyName = "salary";
        //    this.dataGridViewTextBoxColumn7.HeaderText = "salary";
        //    this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
        //    // 
        //    // dataGridViewTextBoxColumn8
        //    // 
        //    this.dataGridViewTextBoxColumn8.DataPropertyName = "rank";
        //    this.dataGridViewTextBoxColumn8.HeaderText = "rank";
        //    this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
        //    // 
        //    // dl_Report
        //    // 
        //    this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        //    this.ClientSize = new System.Drawing.Size(1154, 632);
        //    this.Name = "dl_Report";
        //    this.Load += new System.EventHandler(this.dl_Report_Load);
        //    this.ResumeLayout(false);

        //}

        private void dl_Report_Load(object sender, EventArgs e)
        {

        }
    }
}
