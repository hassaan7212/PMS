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
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
        }

        private void grid_report_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Reports_Load(object sender, EventArgs e)
        {
            // dl_Report report = new dl_Report();
            //dl_Report.LoadReportData();
            dl_Report.LoadReportData(this.grid_report);

        }
    }
}
