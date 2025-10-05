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
            cmd.CommandText = "SELECT * FROM dbo.Customers ORDER BY CustomerId"; 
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

        private void button2_Click(object sender, EventArgs e)
        {
            if (customersDataGridView.CurrentRow == null) return;
            customerIDTextbox.Text = customersDataGridView.CurrentRow.Cells["CustomerId"].Value.ToString();
            firstNameTextbox.Text = customersDataGridView.CurrentRow.Cells["FirstName"].Value.ToString();
            lastNameTextbox.Text = customersDataGridView.CurrentRow.Cells["LastName"].Value.ToString();
            streetAddressTextbox.Text = customersDataGridView.CurrentRow.Cells["StreetAddress"].Value.ToString();
            cityTextbox.Text = customersDataGridView.CurrentRow.Cells["City"].Value.ToString();
            textBox6.Text = customersDataGridView.CurrentRow.Cells["Phone"].Value.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Update edited record by ID 
            if (string.IsNullOrWhiteSpace(customerIDTextbox.Text))
            { MessageBox.Show("Select a record (Edit) first."); return; }

            SqlCommand cmdUpdate = new SqlCommand();
            cmdUpdate.CommandType = CommandType.Text;
            cmdUpdate.CommandText =
                "UPDATE dbo.Customers SET FirstName=@fn, LastName=@ln, StreetAddress=@sa, City = @city, Phone = @ph " + 
                "WHERE CustomerId=@id";
            cmdUpdate.Parameters.AddWithValue("@fn", firstNameTextbox.Text.Trim());
            cmdUpdate.Parameters.AddWithValue("@ln", lastNameTextbox.Text.Trim());
            cmdUpdate.Parameters.AddWithValue("@sa", (object)streetAddressTextbox.Text ??
DBNull.Value);
            cmdUpdate.Parameters.AddWithValue("@city", (object)cityTextbox.Text ??
DBNull.Value);
            cmdUpdate.Parameters.AddWithValue("@ph", (object)textBox6.Text ??
         DBNull.Value);
            cmdUpdate.Parameters.AddWithValue("@id", int.Parse(customerIDTextbox.Text));
            cmdUpdate.Connection = con;
            cmdUpdate.ExecuteNonQuery();
            PopulateData();
            ClearDetails();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (customersDataGridView.SelectedCells.Count == 0) return;
            int id =int.Parse(customersDataGridView.SelectedCells[0].OwningRow.Cells["CustomerId"].Value.ToString());

            SqlCommand cmdDelete = new SqlCommand();
            cmdDelete.CommandType = CommandType.Text;
            cmdDelete.CommandText = "DELETE FROM dbo.Customers WHERE CustomerId=@id";
            cmdDelete.Parameters.AddWithValue("@id", id);
            cmdDelete.Connection = con;
            cmdDelete.ExecuteNonQuery();

            PopulateData();
            ClearDetails();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            PopulateData();
        }

    }

}
