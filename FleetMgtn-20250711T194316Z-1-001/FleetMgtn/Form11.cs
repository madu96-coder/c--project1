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
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }
        public SqlConnection con;
        public SqlCommand cmd;
        public SqlDataReader dr;

        public static string LN = "";
        //LN means loginName

        private void Form11_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            //con.ConnectionString = "data source=(local);initial catalog=Library;integrated security=true";
            con.ConnectionString = "Data Source=DESKTOP-5FRJ6JK\\MSSQLSERVER07;Initial Catalog=Fleet;Integrated Security=True;TrustServerCertificate=True";
            con.Open();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LN = textBox1.Text;

            SqlCommand cmd = new SqlCommand("Select * from Users where uname=@UN and upw=@PW", con);
            cmd.Parameters.AddWithValue("@UN", textBox1.Text);
            cmd.Parameters.AddWithValue("@PW", textBox2.Text);
            dr = cmd.ExecuteReader();

            if (dr.HasRows == true)
            {
                while (dr.Read())
                {
                    this.Hide();
                    Form12 f12 = new Form12();
                    f12.Show();
                }

            }
            else
            {
                MessageBox.Show("Invalid Login", "login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Text = "";
                textBox2.Text = "";
            }
            dr.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }
    }
}
