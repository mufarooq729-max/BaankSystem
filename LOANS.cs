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
using System.Data.SqlClient;

namespace BaankSystem
{
    public partial class LOANS : Form
    {
        public LOANS()
        {
            InitializeComponent();
        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker3.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker3.CustomFormat = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Insert into loans Values(@loan_ID,@loan_type,@amount,@interest_rate,@loan_date,@customer_name)", con);
            cnn.Parameters.AddWithValue("@loan_ID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@loan_type", textBox2.Text);
            cnn.Parameters.AddWithValue("@amount", int.Parse(textBox3.Text));
            cnn.Parameters.AddWithValue("@interest_rate", textBox4.Text);
            cnn.Parameters.AddWithValue("@loan_date", dateTimePicker3.Value);
            cnn.Parameters.AddWithValue("@customer_name", textBox5.Text);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record save Successfully!");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Select * from loans", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("update loans set loan_type=@loan_type,amount=@amount,interest_rate=@interest_rate,loan_date=@loan_date,customer_name=@customer_name where loan_ID=@loan_ID", con);
            cnn.Parameters.AddWithValue("@loan_ID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@loan_type", textBox2.Text);
            cnn.Parameters.AddWithValue("@amount", int.Parse(textBox3.Text));
            cnn.Parameters.AddWithValue("@interest_rate", textBox4.Text);
            cnn.Parameters.AddWithValue("@loan_date", dateTimePicker3.Value);
            cnn.Parameters.AddWithValue("@customer_name", textBox5.Text);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record update Successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("delete loans where loan_ID=@loan_ID ", con);
            cnn.Parameters.AddWithValue("@loan_ID", int.Parse(textBox1.Text));
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record delete Successfully!");
        }

        private void LOANS_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Select * from loans", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;
        }
    }
}
