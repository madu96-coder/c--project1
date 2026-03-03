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
using System.Collections;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Security.Cryptography;

namespace FleetMgtn
{
    public partial class Form6: Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        public SqlCommand cmd;
        public SqlConnection con;
        string Mid;
        String Mtype;
        String Vno;
        DateTime date;
        TimeSpan startTime;
        TimeSpan endTime;
        string location;

        private void Form6_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            //con.ConnectionString = "data source=(local);initial catalog=Library;integrated security=true";
            con.ConnectionString = "Data Source=DESKTOP-5FRJ6JK\\MSSQLSERVER07;Initial Catalog=Fleet;Integrated Security=True;TrustServerCertificate=True";

           // con.Open();

            

           
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                comboBox1.Items.Clear();
                comboBox1.Text = "";

                SqlCommand cmd = new SqlCommand("Select Mid from Movements", con);
                SqlDataReader reader;

                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    comboBox1.Items.Add(reader["Mid"].ToString());
                }
                con.Close();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                comboBox1.Items.Clear();
                comboBox1.Text = "";

                SqlCommand cmd = new SqlCommand("Select vehicleno from Travels", con);
                SqlDataReader reader;

                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    comboBox1.Items.Add(reader["Vehicleno"].ToString());
                }
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            string query;
            if (radioButton1.Checked)
            {
                query = "SELECT  TDate, Startime, Endtime, Location FROM Travels WHERE Mid = @value";
            }
            else if (radioButton2.Checked)
            {
                query = "SELECT  TDate, Startime, Endtime, Location FROM Travels WHERE Vehicleno = @value";
            }
            else
            {
                MessageBox.Show("Please select a filter (MID or VehicleNo)");
                return;
            }
            cmd.CommandText = query;
            cmd.Parameters.AddWithValue("@value", comboBox1.Text);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    //textBox1.Text = reader["Mtype"].ToString();
                    dateTimePicker1.Value = Convert.ToDateTime(reader["TDate"]);
                    textBox2.Text = reader["Startime"].ToString();
                    textBox3.Text = reader["Endtime"].ToString();
                    textBox4.Text = reader["Location"].ToString();
                }
                else
                {
                    MessageBox.Show("No data found.");
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

            {
                startTime = TimeSpan.Parse(textBox2.Text);
                endTime = TimeSpan.Parse(textBox3.Text);
                date = dateTimePicker1.Value;
                location = textBox4.Text;



                try
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;

                    if (radioButton1.Checked)
                    {
                        cmd.CommandText = @"UPDATE Travels 
                                SET Startime = @StartTime, Endtime = @EndTime, TDate = @TDate, Location = @Location 
                                WHERE Mid = @Value";
                    }
                    else if (radioButton2.Checked)
                    {
                        cmd.CommandText = @"UPDATE Travels 
                                SET Startime = @StartTime, Endtime = @EndTime, TDate = @TDate, Location = @Location 
                                WHERE Vehicleno = @Value";
                    }
                    else
                    {
                        MessageBox.Show("Please select a filter (MID or VehicleNo)");
                        return;
                    }

                    cmd.Parameters.AddWithValue("@StartTime", startTime);
                    cmd.Parameters.AddWithValue("@EndTime", endTime);
                    cmd.Parameters.AddWithValue("@TDate", date);
                    cmd.Parameters.AddWithValue("@Location", location);
                    cmd.Parameters.AddWithValue("@Value", comboBox1.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Record updated successfully!");
                    }
                    else
                    {
                        MessageBox.Show("No matching record found to update.");
                    }

                    cmd.Dispose();
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

            }
    }

        private void Form6_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Form12 f12 = new Form12();
            f12.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";

            dateTimePicker1.Value = DateTime.Now;

        }
    }
}
