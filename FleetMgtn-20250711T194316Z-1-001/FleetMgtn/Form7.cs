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
using System.Security.Policy;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Security.Cryptography;
using System.Xml.Linq;

namespace FleetMgtn
{
    public partial class Form7: Form
    {
        public Form7()
        {
            InitializeComponent();
        }
        public SqlConnection con;
        public SqlCommand cmd;
        string Mid;
        String Mtype;

        private void Form7_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            //con.ConnectionString = "data source=(local);initial catalog=Library;integrated security=true";
            con.ConnectionString = "Data Source=DESKTOP-5FRJ6JK\\MSSQLSERVER07;Initial Catalog=Fleet;Integrated Security=True;TrustServerCertificate=True";

            con.Open();

            cmd = new SqlCommand("Select mid from movements", con);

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
            Mid = comboBox1.SelectedItem.ToString();
            cmd = new SqlCommand("Select mtype from movements where mid=@pid", con);
            cmd.Parameters.AddWithValue("pid", Mid);
            SqlDataReader myread1 = cmd.ExecuteReader();

            if (myread1.HasRows)
            {
                while (myread1.Read())
                {
                    textBox1.Text = myread1.GetString(0).ToString();
                    
                }

            }

            myread1.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                Mid = comboBox1.Text;
                Mtype = textBox1.Text;

                cmd = new SqlCommand("UPDATE movements SET mtype=@Mtype WHERE mid=@pid", con);
                cmd.Parameters.AddWithValue("@Mtype", Mtype);
                cmd.Parameters.AddWithValue("@pid", Mid);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Record updated successfully!");

                cmd.Dispose();
               // con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void Form7_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Form12 f12 = new Form12();
            f12.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
