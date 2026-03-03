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

namespace FleetMgtn
{
    public partial class Form10: Form
    {
        public Form10()
        {
            InitializeComponent();
        }
        public SqlConnection con;
        public SqlDataAdapter da;
        private void Form10_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            //con.ConnectionString = "data source=(local);initial catalog=Library;integrated security=true";
            con.ConnectionString = "Data Source=DESKTOP-5FRJ6JK\\MSSQLSERVER07;Initial Catalog=Fleet;Integrated Security=True;TrustServerCertificate=True";
            con.Open();
            DataSet ds = new DataSet();
            da = new SqlDataAdapter("Select * from movements", con);
            da.Fill(ds, "movements");
            dataGridView1.DataSource = ds.Tables[0];

            DataSet ds1 = new DataSet();
            da = new SqlDataAdapter("Select * from travels", con);
            da.Fill(ds, "travels");
            dataGridView2.DataSource = ds.Tables[1];


        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form10_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Form12 f12 = new Form12();
            f12.Show();
        }
    }
}
