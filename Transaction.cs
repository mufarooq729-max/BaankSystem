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
    public partial class Transaction : Form
    {
        public Transaction()
        {
            InitializeComponent();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker2.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker2.CustomFormat = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Insert into transactions Values(@TID,@transaction_type,@amount,@transaction_date,@account_ID)", con);
            cnn.Parameters.AddWithValue("@TID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@transaction_type", textBox2.Text);
            cnn.Parameters.AddWithValue("@amount", int.Parse(textBox3.Text));
            cnn.Parameters.AddWithValue("@transaction_date", dateTimePicker2.Value);
            cnn.Parameters.AddWithValue("@account_ID", int.Parse(textBox4.Text));
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record save Successfully!");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Select * from transactions", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Update transactions set transaction_type=@transaction_type,amount=@amount,transaction_date=@transaction_date,account_ID=@account_ID where TID=@TID", con);
            cnn.Parameters.AddWithValue("@TID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@transaction_type", textBox2.Text);
            cnn.Parameters.AddWithValue("@amount", int.Parse(textBox3.Text));
            cnn.Parameters.AddWithValue("@transaction_date", dateTimePicker2.Value);
            cnn.Parameters.AddWithValue("@account_ID", int.Parse(textBox4.Text));
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record update Successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("delete transactions where TID=@TID ", con);
            cnn.Parameters.AddWithValue("@TID", int.Parse(textBox1.Text));
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record delete Successfully!");
        }

        private void Transaction_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Select * from transactions", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;
        }
    }
}
