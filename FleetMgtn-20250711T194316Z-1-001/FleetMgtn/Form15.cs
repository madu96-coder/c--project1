using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FleetMgtn
{
    public partial class Form15: Form
    {
        public Form15()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ReportDocument cryRpt = new ReportDocument();

            cryRpt.Load(@"C:\Users\MyAcer\source\repos\FleetMgtn\FleetMgtn\CrystalReport2.rpt");

            crystalReportViewer1.ReportSource = cryRpt;
            crystalReportViewer1.Refresh();

        }

        private void Form15_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Form12 f12 = new Form12();
            f12.Show();

        }
    }
}
