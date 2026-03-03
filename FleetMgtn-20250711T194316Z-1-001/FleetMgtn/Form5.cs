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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Xml.Linq;

namespace FleetMgtn
{
    public partial class Form5: Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        public SqlCommand cmd;
        public SqlConnection con;
        string VNo;
        string Brand;
        String Type;
        String Did;

        private void Form5_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
           
            con.ConnectionString = "Data Source=DESKTOP-5FRJ6JK\\MSSQLSERVER07;Initial Catalog=Fleet;Integrated Security=True;TrustServerCertificate=True";
            con.Open();
            cmd = new SqlCommand("Select vehicleno from vehicles", con);

            SqlDataReader myread = cmd.ExecuteReader();

            if (myread.HasRows)
            {
                while (myread.Read())
                {
                    comboBox1.Items.Add(myread.GetString(0));
                }
            }
            myread.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            VNo = comboBox1.SelectedItem.ToString();
            // cmd = new SqlCommand("Select vehicleno,Brand,Type from Vehicles where vehicleno=@pvno", con);
            cmd = new SqlCommand("SELECT Brand, Type, Driverid FROM Vehicles WHERE vehicleno = @pvno", con);
            cmd.Parameters.AddWithValue("@pvno", VNo);

           
            
            SqlDataReader myread1 = cmd.ExecuteReader();

            if (myread1.HasRows)
            {
                while (myread1.Read())
                {
                    textBox1.Text = myread1.GetString(0).ToString();
                    textBox2.Text = myread1.GetString(1).ToString();
                   comboBox2.Text=myread1.GetString(2).ToString();

                }

            }

            myread1.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                VNo= comboBox1.Text;
                Brand= textBox1.Text;

                
                Brand = Convert.ToString(textBox1.Text);
                Type = Convert.ToString(textBox2.Text);
                Did = Convert.ToString(comboBox2.Text);


                //con.Open();
                // cmd = new SqlCommand("update Drivers set Dname=@pdname where driverid=@pid", con);
                cmd = new SqlCommand("UPDATE vehicles SET brand=@pbrand, type=@ptype, driverid=@pid WHERE vehicleno = @pvno", con);
                cmd.Parameters.AddWithValue("pvno", VNo);
                cmd.Parameters.AddWithValue("pbrand", Brand);
                cmd.Parameters.AddWithValue("ptype", Type);
                cmd.Parameters.AddWithValue("pid", Did);
                
                cmd.ExecuteNonQuery();
                MessageBox.Show("record Price updated sucessfully!!!");
                cmd.Dispose();
               // con.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }

        private void Form5_FormClosing(object sender, FormClosingEventArgs e)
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
            comboBox1.Text = "";
            comboBox2.Text = "";
            textBox1.Text = "";
            textBox2.Text = "";
        }
    }
}
