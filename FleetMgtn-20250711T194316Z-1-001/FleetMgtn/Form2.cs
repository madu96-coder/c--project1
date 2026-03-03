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
    public partial class Form2: Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public SqlConnection con;
        public SqlCommand cmd;
        string VNo;
        string Brand;
        String Type;
        String Did;

        private void Form2_Load(object sender, EventArgs e)
        {

            con = new SqlConnection();
            //con.ConnectionString = "data source=(local);initial catalog=Library;integrated security=true";
            con.ConnectionString = "Data Source=DESKTOP-5FRJ6JK\\MSSQLSERVER07;Initial Catalog=Fleet;Integrated Security=True;TrustServerCertificate=True";
           
           
            con.Open();
           
            cmd = new SqlCommand("Select Driverid from drivers", con);

            SqlDataReader myread = cmd.ExecuteReader();

            if (myread.HasRows)
            {
                while (myread.Read())
                {
                    comboBox1.Items.Add(myread.GetString(0));
                }
            }
            myread.Close();

            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            VNo = textBox1.Text;
            Brand = textBox2.Text;
            Type = textBox3.Text;
            Did = comboBox1.Text;
            try
            {
                
                

                con.Open();
                cmd = new SqlCommand("Insert into Vehicles values (@pvno,@pbrand,@ptype,@pid)", con);
                
                cmd.Parameters.AddWithValue("pvno", VNo);
                cmd.Parameters.AddWithValue("pbrand", Brand);
                cmd.Parameters.AddWithValue("ptype", Type);
                cmd.Parameters.AddWithValue("pid", Did);


                cmd.ExecuteNonQuery();
                MessageBox.Show("record inserted sucessfully!!!");
                cmd.Dispose();
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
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
            textBox1.Clear(); // Clear Vehicle No
            textBox2.Clear(); // Clear Brand
            textBox3.Clear(); // Clear Type
            comboBox1.SelectedIndex = -1;
        }
    }
}
