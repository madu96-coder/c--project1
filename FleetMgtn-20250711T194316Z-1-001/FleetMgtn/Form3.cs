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
    public partial class Form3: Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        public SqlConnection con;
        public SqlCommand cmd;
        string Mid;
        String Mtype;
        String Vno;
        DateTime date;
        TimeSpan startTime;
        TimeSpan endTime;
        string location;


        private void Form3_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            //con.ConnectionString = "data source=(local);initial catalog=Library;integrated security=true";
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

        private void button1_Click(object sender, EventArgs e)
        {
            Mid = textBox1.Text;
            Mtype = textBox2.Text;
            Vno = comboBox1.Text;
            startTime = TimeSpan.Parse(textBox3.Text);
            endTime = TimeSpan.Parse(textBox4.Text);
            date = dateTimePicker1.Value;
            location = textBox5.Text;

            try
            {



                //con.Open();
                // cmd = new SqlCommand("Insert into movements values (@pmid,@pmtype)", con);
                //cmd = new SqlCommand("insert into travels values (@pstime,@petime,@pdate,@ptype,@plocation)", con);

                //cmd.Parameters.AddWithValue("pmid", Mid);
                //cmd.Parameters.AddWithValue("pmtype", Mtype);
                //cmd.Parameters.AddWithValue("pstime", startTime);
                //cmd.Parameters.AddWithValue("petime", endTime);
                //cmd.Parameters.AddWithValue("pdate", date);
                //cmd.Parameters.AddWithValue("plocation",location);


                //cmd.ExecuteNonQuery();
                //MessageBox.Show("record inserted sucessfully!!!");
                //cmd.Dispose();
                //con.Close();
                // First command: insert into Movements
                SqlCommand cmd1 = new SqlCommand("INSERT INTO Movements VALUES (@Mid, @Mtype)", con);
                cmd1.Parameters.AddWithValue("@Mid", Mid);
                cmd1.Parameters.AddWithValue("@Mtype", Mtype);
                cmd1.ExecuteNonQuery();

                // Second command: insert into Travels
                SqlCommand cmd2 = new SqlCommand("INSERT INTO Travels VALUES (@StartTime, @EndTime, @TDate, @Location, @Mid, @Vehicleno)", con);
                cmd2.Parameters.AddWithValue("@StartTime", startTime);
                cmd2.Parameters.AddWithValue("@EndTime", endTime);
                cmd2.Parameters.AddWithValue("@TDate", date);
                cmd2.Parameters.AddWithValue("@Location", location);
                cmd2.Parameters.AddWithValue("@Mid", Mid);
                cmd2.Parameters.AddWithValue("@Vehicleno", Vno);
                cmd2.ExecuteNonQuery();

                MessageBox.Show("Record inserted successfully into both tables!");
            
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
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
            textBox1.Clear();           
            textBox2.Clear();           
            comboBox1.SelectedIndex = -1; 
            textBox3.Clear();          
            textBox4.Clear();           
            dateTimePicker1.Value = DateTime.Now; 
            textBox5.Clear();
        }
    }
}
