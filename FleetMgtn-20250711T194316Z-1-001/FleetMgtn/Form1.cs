using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Net;
using System.Security.Cryptography;
using System.Xml.Linq;

namespace FleetMgtn
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public SqlConnection con;
        public SqlCommand cmd;
        string Did;
        string Dname;
        int DAge;
        int  Dphone;
        


        private void Form1_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            //con.ConnectionString = "data source=(local);initial catalog=Library;integrated security=true";
            con.ConnectionString = "Data Source=DESKTOP-5FRJ6JK\\MSSQLSERVER07;Initial Catalog=Fleet;Integrated Security=True;TrustServerCertificate=True";
            //con.Open();
            //MessageBox.Show("Connection OK");

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Did = DidtextBox1.Text;
                Dname = DntextBox2.Text;
                DAge = Convert.ToInt32(DagetextBox3.Text);
                Dphone = Convert.ToInt32(DphonetextBox4.Text);

                //con.Open();
                cmd = new SqlCommand("Insert into Drivers values (@pid,@pname,@page,@pphone)", con);
                con.Open();
                cmd.Parameters.AddWithValue("pid", Did);
                cmd.Parameters.AddWithValue("pname", Dname);
                cmd.Parameters.AddWithValue("page", DAge);
                cmd.Parameters.AddWithValue("pphone", Dphone);


                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Inserted Sucessfully!!!");
                cmd.Dispose();
                con.Close();

                
                
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Form12 f12 = new Form12();
            f12.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DidtextBox1.Text = "";
            DntextBox2.Text = "";
            DagetextBox3.Text = "";
            DphonetextBox4.Text = "";

        }
    }
}
