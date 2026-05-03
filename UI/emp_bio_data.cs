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

namespace PMS.UI
{
    public partial class emp_bio_data : Form
    {
        public emp_bio_data()
        {
            InitializeComponent();
        }
        private void ShowAllControlsOnForm()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Label || control is TextBox || control is DateTimePicker)
                {
                    control.Visible = true;
                    control.Enabled = true;
                }
            }
        }


        private void txt_bio_search_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_search_Click(object sender, EventArgs e)
        {
            string search = txt_bio_search.Text;
            dl_check_emp check_emp = new dl_check_emp();
            if (search != null)
            {
                try
                {
                    if (check_emp.check_emp(search))
                    {
                        ShowAllControlsOnForm();

                        txt_bio_name.Text = check_emp.name;
                        txt_bio_cnic.Text = check_emp.cnic;
                        txt_bio_phone.Text = check_emp.phone;
                        txt_bio_email.Text = check_emp.email;
                        txt_bio_quali.Text = check_emp.quali;
                        txt_bio_salary.Text = check_emp.salary.ToString();
                        txt_bio_rank.Text = check_emp.rank;
                        txt_bio_serv_dur.Text = check_emp.serv_dur;
                        txt_bio_task_name.Text = check_emp.task;
                        if (check_emp.start_time == DateTime.MinValue)
                        {
                            dt_start_task.Visible = false;
                            dt_end_task.Visible = false;
                        }
                        else
                        {
                            dt_start_task.Value = check_emp.start_time;
                            dt_end_task.Value = check_emp.end_time;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Some thing is missing in rercord!");

                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Fill the requirement !");

            }
        }

        private void emp_bio_data_Load(object sender, EventArgs e)
        {

        }
    }
}
