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
    public partial class Form9: Form
    {
        public Form9()
        {
            InitializeComponent();
        }
        public SqlConnection con;
        public SqlDataAdapter da;
        private void Form9_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            //con.ConnectionString = "data source=(local);initial catalog=Library;integrated security=true";
            con.ConnectionString = "Data Source=DESKTOP-5FRJ6JK\\MSSQLSERVER07;Initial Catalog=Fleet;Integrated Security=True;TrustServerCertificate=True";
            con.Open();
            DataSet ds = new DataSet();
            da = new SqlDataAdapter("Select * from vehicles", con);
            da.Fill(ds, "vehicles");
            dataGridView1.DataSource = ds.Tables[0];
        }

        private void Form9_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Form12 f12 = new Form12();
            f12.Show();
        }
    }
    
}
