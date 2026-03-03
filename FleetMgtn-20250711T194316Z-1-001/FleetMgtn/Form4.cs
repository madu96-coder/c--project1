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
using System.Security.Cryptography;
namespace FleetMgtn
{
    public partial class Form4: Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        public SqlConnection con;
        public SqlCommand cmd;
        string Did;
        string Dname;
        int DAge;
        int  Dphone;
        private void Form4_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            //con.ConnectionString = "data source=(local);initial catalog=Library;integrated security=true";
            con.ConnectionString = "Data Source=DESKTOP-5FRJ6JK\\MSSQLSERVER07;Initial Catalog=Fleet;Integrated Security=True;TrustServerCertificate=True";

            con.Open();

            cmd = new SqlCommand("Select driverid from drivers", con);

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
            Did = comboBox1.SelectedItem.ToString();
            cmd = new SqlCommand("Select Dname,Age,Phone from Drivers where driverid=@pid", con);
            cmd.Parameters.AddWithValue("pid", Did);
            SqlDataReader myread1 = cmd.ExecuteReader();

            if (myread1.HasRows)
            {
                while (myread1.Read())
                {
                    textBox1.Text = myread1.GetString(0).ToString();
                    //textBox2.Text = myread1.getDecimal(1).ToString();
                    //textBox3.Text = myread1.GetDecimal(2).ToString();
                    textBox2.Text = myread1.GetInt32(1).ToString(); // Age
                    textBox3.Text = myread1.GetValue(2).ToString();
                }

            }

            myread1.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Did = comboBox1.Text;
                Dname = textBox1.Text;

                Dname = Convert.ToString(textBox1.Text);
                //DAge = Convert.ToDecimal(textBox2.Text);
                //Dphone = Convert.ToDecimal(textBox3.Text);
                DAge = int.Parse(textBox2.Text);    // Direct parse (throws exception if invalid)
                Dphone = int.Parse(textBox3.Text);


                //con.Open();
                // cmd = new SqlCommand("update Drivers set Dname=@pdname where driverid=@pid", con);
                cmd = new SqlCommand("UPDATE Drivers SET Dname=@pname, Age=@page, Phone=@pphone WHERE driverid=@pid", con);

                cmd.Parameters.AddWithValue("pid", Did);
                cmd.Parameters.AddWithValue("pname", Dname);
                cmd.Parameters.AddWithValue("page", DAge);
                cmd.Parameters.AddWithValue("pphone", Dphone);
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

        private void Form4_FormClosing(object sender, FormClosingEventArgs e)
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
            textBox1.Text = "";
            textBox2.Text="";
            textBox3.Text="";

        }
    }
    
}
