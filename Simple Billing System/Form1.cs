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

namespace Simple_Billing_System
{
    public partial class addBtn : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=MSI\SQLEXPRESS;Initial Catalog=BillingDB;Integrated Security=True");
        public addBtn()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'billingDBDataSet.Customers' table. You can move, or remove it, as needed.
            //this.customersTableAdapter.Fill(this.billingDBDataSet.Customers);
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            else
            {
                con.Open();
            }
            PopulateData();
        }

        void PopulateData()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT CustomerId, FirstName, LastName, StreetAddress, City, Phone FROM dbo.Customers ORDER BY CustomerId"; 
             cmd.Connection = con;
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            customersDataGridView.DataSource = dt;

        }
        void ClearDetails()
        {
            customerIDTextbox.Clear();
            firstNameTextbox.Clear();
            lastNameTextbox.Clear();
            streetAddressTextbox.Clear();
            cityTextbox.Clear();
            textBox6.Clear();
            firstNameTextbox.Focus();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Basic field checks (optional) 
            if (string.IsNullOrWhiteSpace(firstNameTextbox.Text) ||
                string.IsNullOrWhiteSpace(lastNameTextbox.Text))
            {
                MessageBox.Show("First and Last name are required."); return;
            }

            // Use parameters to avoid SQL injection (still same ADO.NET objects/pattern) 
            SqlCommand cmdAdd = new SqlCommand();
            cmdAdd.CommandType = CommandType.Text;
            cmdAdd.CommandText =
                "INSERT INTO dbo.Customers(FirstName, LastName, StreetAddress, City, Phone) " + " VALUES(@fn, @ln, @sa, @city, @ph)";
            cmdAdd.Parameters.AddWithValue("@fn", firstNameTextbox.Text.Trim());
            cmdAdd.Parameters.AddWithValue("@ln", lastNameTextbox.Text.Trim());
            cmdAdd.Parameters.AddWithValue("@sa", streetAddressTextbox.Text);
            cmdAdd.Parameters.AddWithValue("@city", cityTextbox.Text);
            cmdAdd.Parameters.AddWithValue("@ph", textBox6.Text);
            cmdAdd.Connection = con;
            cmdAdd.ExecuteNonQuery();

            PopulateData();
            ClearDetails();
        }
    }
}
