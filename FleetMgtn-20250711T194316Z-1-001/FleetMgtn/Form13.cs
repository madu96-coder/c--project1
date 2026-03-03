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
using CrystalDecisions.CrystalReports.Engine;

namespace FleetMgtn
{
    public partial class Form13: Form
    {
        public Form13()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ReportDocument cryRpt = new ReportDocument();

            cryRpt.Load(@"C:\Users\MyAcer\source\repos\FleetMgtn\FleetMgtn\CrystalReport3.rpt");

            crystalReportViewer1.ReportSource = cryRpt;
            crystalReportViewer1.Refresh();


        }

        private void Form13_FormClosing(object sender, FormClosingEventArgs e)
        {

            this.Hide();
            Form12 f12 = new Form12();
            f12.Show();
        }
    }
}
