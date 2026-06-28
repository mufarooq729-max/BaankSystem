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

namespace BaankSystem
{
    public partial class Account : Form
    {
        public Account()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Insert into accounts Values(@account_ID,@account_type,@balance,@open_date,@customer_name)", con);
            cnn.Parameters.AddWithValue("@account_ID", int.Parse(textBox7.Text));
            cnn.Parameters.AddWithValue("@account_type", textBox2.Text);
            cnn.Parameters.AddWithValue("@balance", textBox3.Text);
            cnn.Parameters.AddWithValue("@open_date", dateTimePicker1.Value);
            cnn.Parameters.AddWithValue("@customer_name", textBox4.Text);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record save Successfully!");
        
    }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker1.CustomFormat = "";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Select * from accounts", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Update accounts set account_type=@account_type,balance=@balance,open_date=@open_date,customer_name=@customer_name where account_ID=@account_ID", con);
            cnn.Parameters.AddWithValue("@account_ID", int.Parse(textBox7.Text));
            cnn.Parameters.AddWithValue("@account_type", textBox2.Text);
            cnn.Parameters.AddWithValue("@balance", textBox3.Text);
            cnn.Parameters.AddWithValue("@open_date",dateTimePicker1.Value);
            cnn.Parameters.AddWithValue("@customer_name", textBox4.Text);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record Update Successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Delete accounts where account_ID=@account_ID", con);
            cnn.Parameters.AddWithValue("@account_ID", int.Parse(textBox7.Text));
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record delete Successfully!");
        }

        private void Account_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog = BankDB; Integrated Security = True; Encrypt = False");
            con.Open();
            SqlCommand cnn = new SqlCommand("Select * from accounts", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Validate input: check if textBox7 contains a valid integer
            if (!int.TryParse(textBox1.Text.Trim(), out int accountId))
            {
                MessageBox.Show("Please enter a valid numeric Account ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Proceed with database operation
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=localhost\sqlexpress; Initial Catalog=BankDB; Integrated Security=True; Encrypt=False"))
                {
                    con.Open();
                    using (SqlCommand cnn = new SqlCommand("SELECT * FROM accounts WHERE account_ID = @account_ID", con))
                    {
                        cnn.Parameters.AddWithValue("@account_ID", accountId);

                        SqlDataAdapter da = new SqlDataAdapter(cnn);
                        DataTable table = new DataTable();
                        da.Fill(table);
                        dataGridView1.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching for the account.\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
