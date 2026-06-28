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

namespace BaankSystem
{
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Insert into customers Values(@customer_ID,@customer_name,@phone,@email,@address)",con);
            cnn.Parameters.AddWithValue("@customer_ID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@customer_name", textBox2.Text);
            cnn.Parameters.AddWithValue("@phone", textBox3.Text);
            cnn.Parameters.AddWithValue("@email", textBox4.Text);
            cnn.Parameters.AddWithValue("@address", textBox5.Text);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record save Successfully!");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Select * from customers", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Update customers set customer_name=@customer_name,phone=@phone,email=@email,address=@address where customer_ID=@customer_ID", con);
            cnn.Parameters.AddWithValue("@customer_ID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@customer_name", textBox2.Text);
            cnn.Parameters.AddWithValue("@phone", textBox3.Text);
            cnn.Parameters.AddWithValue("@email", textBox4.Text);
            cnn.Parameters.AddWithValue("@address", textBox5.Text);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record Update Successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Delete customers where customer_ID=@customer_ID", con);
            cnn.Parameters.AddWithValue("@customer_ID", int.Parse(textBox1.Text));
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record delete Successfully!");
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Select * from customers", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
