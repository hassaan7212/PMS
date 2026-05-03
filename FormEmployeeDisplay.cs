using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS.DL;
using PMS.BL;

namespace PMS
{
    public partial class FormEmployeeDisplay : Form
    {
    
        public FormEmployeeDisplay()
        {
            InitializeComponent();
        }

        private void FormEmployeeDisplay_Load(object sender, EventArgs e)
        {
            this.AutoScroll = true;
            dl Dl = new dl();
            List<bl> list = Dl.LoadEmployeeData();
            int y = 65;
            for(int i = 0; i<list.Count; i++)
            {
                CreateTextBox(list[i].name, 100, y);
                CreateTextBox(list[i].cnic, 400, y);
                CreateTextBox(list[i].phone, 740, y);
                y += 40; 
            }

        }
      

        private void CreateTextBox(string text, int x, int y)
        {
            TextBox txt = new TextBox();
            txt.Text = text;
            txt.Location = new Point(x, y);
            txt.Size = new Size(180, 20);
            txt.Font = new Font("Palatino Linotype", 15.75f, FontStyle.Bold);
            txt.ReadOnly = true;
            txt.BorderStyle = BorderStyle.None;
            txt.BackColor = Color.White;
            this.Controls.Add(txt);
        }

        private void lbl_cnic_emp_Click(object sender, EventArgs e)
        {

        }
    }
}
    

