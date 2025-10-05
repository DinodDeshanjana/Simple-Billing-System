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
    public partial class Form2 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=MSI\SQLEXPRESS;Initial Catalog=BillingDB;Integrated Security=True");
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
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
            cmd.CommandText = "SELECT ProductId, ProductCode, Description, UnitPrice, UnitsInStock FROM dbo.Products ORDER BY ProductId"; 
            cmd.Connection = con;
            cmd.ExecuteNonQuery();

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            productsDataGridView.DataSource = dt;

        }
        void ClearDetails()
        {
            productIDTextbox.Clear();
            productCodeTextbox.Clear();
            descriptionTextbox.Clear();
            unitPriceTextbox.Clear();
            unitsInStockTextbox.Clear();
            productCodeTextbox.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmdAddProduct = new SqlCommand();
            cmdAddProduct.CommandType = CommandType.Text;
            cmdAddProduct.CommandText = "INSERT INTO dbo.Products " +
                "(ProductCode, Description, UnitPrice, UnitsInStock) " +
                "VALUES(@code, @desc, @price, @stock)";

            cmdAddProduct.Parameters.AddWithValue("@code",
                productCodeTextbox.Text.Trim());
            cmdAddProduct.Parameters.AddWithValue("@desc",
                descriptionTextbox.Text.Trim());

            // Declare variable before TryParse
            decimal price;
            if (!decimal.TryParse(unitPriceTextbox.Text.Trim(), out price))
            {
                MessageBox.Show("Please enter a valid price (numbers only).");
                unitPriceTextbox.Focus();
                return;
            }
            cmdAddProduct.Parameters.AddWithValue("@price", price);

            // Declare variable before TryParse
            int stock;
            if (!int.TryParse(unitsInStockTextbox.Text.Trim(), out stock))
            {
                MessageBox.Show("Please enter a valid number for units in stock.");
                unitsInStockTextbox.Focus();
                return;
            }
            cmdAddProduct.Parameters.AddWithValue("@stock", stock);

            cmdAddProduct.Connection = con;
            cmdAddProduct.ExecuteNonQuery();
            PopulateData();
            ClearDetails();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (productsDataGridView.CurrentRow == null)
            {
                return;
            }
            productIDTextbox.Text =
productsDataGridView.CurrentRow.Cells["ProductId"].Value.ToString();
            productCodeTextbox.Text =
productsDataGridView.CurrentRow.Cells["ProductCode"].Value.ToString();
            descriptionTextbox.Text =
productsDataGridView.CurrentRow.Cells["Description"].Value.ToString();
            unitPriceTextbox.Text =
productsDataGridView.CurrentRow.Cells["UnitPrice"].Value.ToString();
            unitsInStockTextbox.Text =
productsDataGridView.CurrentRow.Cells["UnitsInStock"].Value.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(productIDTextbox.Text))
            { MessageBox.Show("Select a record (Edit) first."); return; }

            if (string.IsNullOrWhiteSpace(productIDTextbox.Text))
            { MessageBox.Show("Select a record (Edit) first."); return; }

            // Declare variables first
            decimal price;
            if (!decimal.TryParse(unitPriceTextbox.Text, out price) || price < 0)
            { MessageBox.Show("Invalid UnitPrice."); return; }

            int stock;
            if (!int.TryParse(unitsInStockTextbox.Text, out stock) || stock < 0)
            { MessageBox.Show("Invalid stock."); return; }

            SqlCommand cmdUpdate = new SqlCommand();
            cmdUpdate.CommandType = CommandType.Text;
            cmdUpdate.CommandText =
                "UPDATE dbo.Products SET ProductCode=@code, Description=@desc, UnitPrice = @price, UnitsInStock = @stock " +
                "WHERE ProductId=@id";
            cmdUpdate.Parameters.AddWithValue("@code", productCodeTextbox.Text.Trim());
            cmdUpdate.Parameters.AddWithValue("@desc", descriptionTextbox.Text.Trim());
            cmdUpdate.Parameters.AddWithValue("@price", price);
            cmdUpdate.Parameters.AddWithValue("@stock", stock);
            cmdUpdate.Parameters.AddWithValue("@id", int.Parse(productIDTextbox.Text));
            cmdUpdate.Connection = con;
            cmdUpdate.ExecuteNonQuery();
            PopulateData();
            ClearDetails();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (productsDataGridView.SelectedCells.Count == 0) return;
            int id =
int.Parse(productsDataGridView.SelectedCells[0].OwningRow.Cells["ProductId"].Value.ToString()); 


            SqlCommand cmdDelete = new SqlCommand();
            cmdDelete.CommandType = CommandType.Text;
            cmdDelete.CommandText = "DELETE FROM dbo.Products WHERE ProductId=@id";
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
