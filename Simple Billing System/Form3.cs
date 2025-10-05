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

using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Simple_Billing_System
{
    public partial class Form3 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=MSI\SQLEXPRESS;Initial Catalog=BillingDB;Integrated Security=True");
        DataTable linesTable = new DataTable();
        private decimal EnvironmentVariableTargettax;
        private decimal tax;
        private int EnvironmentVariableTargetcid;
        private int EnvironmentVariableTargetpid;
        private object pid;
        private decimal EnvironmentVariableTargetprice;
        private int price;
        private int EnvironmentVariableTargetqty;
        private int qty;
        private object cid;

        public Form3()
        {
            InitializeComponent();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'billingDBDataSet.SalesInvoiceItems' table. You can move, or remove it, as needed.
            //this.salesInvoiceItemsTableAdapter.Fill(this.billingDBDataSet.SalesInvoiceItems);
            // TODO: This line of code loads data into the 'billingDBDataSet.SalesInvoices' table. You can move, or remove it, as needed.
            //this.salesInvoicesTableAdapter.Fill(this.billingDBDataSet.SalesInvoices);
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
        }

        void BuildLinesTable()
        {
            // Always rebuild from scratch to avoid half-initialized states 
            linesTable = new DataTable("InvoiceLines");

            linesTable.Columns.Add("ProductId", typeof(int));
            linesTable.Columns.Add("Description", typeof(string));
            linesTable.Columns.Add("UnitPrice", typeof(decimal));
            linesTable.Columns.Add("Quantity", typeof(int));
            linesTable.Columns.Add("LineTotal", typeof(decimal));

            invoiceLinesDataGridView.AutoGenerateColumns = true;
            invoiceLinesDataGridView.DataSource = linesTable;
            invoiceLinesDataGridView.ReadOnly = true;
            invoiceLinesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        void ResetTotals()
        {
            subtotalTextbox.Text = "0.00";
            taxTextbox.Text = "0.00";
            grandTotalTextbox.Text = "0.00";
        }
        void RecalcTotals()
        {
            decimal subtotal = 0m;
            foreach (DataRow r in linesTable.Rows)
            {
                if (r.RowState == DataRowState.Deleted) continue;
                subtotal += Convert.ToDecimal(r["LineTotal"]);
            }
            subtotalTextbox.Text = subtotal.ToString("0.00");

            if (!decimal.TryParse(taxTextbox.Text, out EnvironmentVariableTargettax)) tax = 0m;
            grandTotalTextbox.Text = (subtotal + tax).ToString("0.00");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int pid;
            decimal price;
            int qty;

            if (!int.TryParse(productIDTextbox.Text, out pid))
            {
                MessageBox.Show("Enter a valid Product ID.");
                return;
            }

            if (!decimal.TryParse(unitPriceTextbox.Text, out price) || price < 0)
            {
                MessageBox.Show("Invalid price.");
                return;
            }

            if (!int.TryParse(quantityTextbox.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Invalid quantity.");
                return;
            }

            // Ensure the lines table exists
            if (linesTable == null || !linesTable.Columns.Contains("ProductId"))
            {
                BuildLinesTable();
            }

            // Add new line to table
            DataRow row = linesTable.NewRow();
            row["ProductId"] = pid;
            row["Description"] = productDescriptionTextbox.Text;
            row["UnitPrice"] = price;
            row["Quantity"] = qty;
            row["LineTotal"] = price * qty;
            linesTable.Rows.Add(row);

            RecalcTotals();

            // Clear input fields
            productIDTextbox.Clear();
            productDescriptionTextbox.Clear();
            unitPriceTextbox.Clear();
            quantityTextbox.Clear();
            productIDTextbox.Focus();
        }

        private void customerIDTextbox_Leave(object sender, EventArgs e)
        {
            customerNameTextbox.Clear();
            customerPhoneTextbox.Clear();

            int cid;
            if (!int.TryParse(customerIDTextbox.Text, out cid))
                return;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT FirstName, LastName, Phone FROM dbo.Customers WHERE CustomerId = @id";
            cmd.Parameters.AddWithValue("@id", cid);
            cmd.Connection = con;

            DataTable dt = new DataTable();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            if (dt.Rows.Count == 1)
            {
                DataRow row = dt.Rows[0];
                string first = row.Field<string>("FirstName");
                string last = row.Field<string>("LastName");
                customerNameTextbox.Text = $"{first} {last}";
                customerPhoneTextbox.Text = row.IsNull("Phone") ? "" : row.Field<string>("Phone");
            }
            else
            {
                MessageBox.Show("Customer not found.");
            }
        }


        private void productIDTextbox_Leave(object sender, EventArgs e)
        {
            productDescriptionTextbox.Clear();
            unitPriceTextbox.Clear();

            int pid;
            if (!int.TryParse(productIDTextbox.Text, out pid))
                return;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT Description, UnitPrice, UnitsInStock FROM dbo.Products WHERE ProductId = @id";
            cmd.Parameters.AddWithValue("@id", pid);
            cmd.Connection = con;

            DataTable dt = new DataTable();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            if (dt.Rows.Count == 1)
            {
                DataRow row = dt.Rows[0];
                productDescriptionTextbox.Text = row.Field<string>("Description");
                unitPriceTextbox.Text = row.Field<decimal>("UnitPrice").ToString("0.00");
                // Optional: int stock = row.Field<int>("UnitsInStock");
            }
            else
            {
                MessageBox.Show("Product not found.");
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(customerIDTextbox.Text, out EnvironmentVariableTargetcid))
            { MessageBox.Show("Enter a valid Customer ID."); return; }

            if (linesTable.Rows.Count == 0)
            { MessageBox.Show("No items to save."); return; }
            decimal subtotal = decimal.Parse(subtotalTextbox.Text);
            decimal tax = 0m; decimal.TryParse(taxTextbox.Text, out tax);
            decimal grand = subtotal + tax;

            SqlTransaction tx = con.BeginTransaction();

            try
            {
                // 1) Insert invoice header 
                SqlCommand cmdHeader = new SqlCommand();
                cmdHeader.CommandType = CommandType.Text;
                cmdHeader.CommandText =
                    "INSERT INTO dbo.SalesInvoices(CustomerId, InvoiceDate, Subtotal, TaxAmount, GrandTotal) " + 
                    "VALUES(@c, SYSUTCDATETIME(), @sub, @tax, @grand); SELECT SCOPE_IDENTITY(); "; 
                cmdHeader.Parameters.AddWithValue("@c", cid);
                cmdHeader.Parameters.AddWithValue("@sub", subtotal);
                cmdHeader.Parameters.AddWithValue("@tax", tax);
                cmdHeader.Parameters.AddWithValue("@grand", grand);
                cmdHeader.Connection = con;
                cmdHeader.Transaction = tx;
                int newInvoiceId = Convert.ToInt32(cmdHeader.ExecuteScalar());

                // 2) Insert items & 3) Decrement stock 
                foreach (DataRow r in linesTable.Rows)
                {
                    if (r.RowState == DataRowState.Deleted) continue;

                    int pid = Convert.ToInt32(r["ProductId"]);
                    int qty = Convert.ToInt32(r["Quantity"]);
                    decimal unit = Convert.ToDecimal(r["UnitPrice"]);
                    decimal line = Convert.ToDecimal(r["LineTotal"]);

                    // item 
                    SqlCommand cmdItem = new SqlCommand();
                    cmdItem.CommandType = CommandType.Text;
                    cmdItem.CommandText =
                        "INSERT INTO dbo.SalesInvoiceItems(InvoiceId, ProductId, Quantity, UnitPrice, LineTotal) " + 
                        "VALUES(@i, @p, @q, @u, @l)";
                    cmdItem.Parameters.AddWithValue("@i", newInvoiceId);
                    cmdItem.Parameters.AddWithValue("@p", pid);
                    cmdItem.Parameters.AddWithValue("@q", qty);
                    cmdItem.Parameters.AddWithValue("@u", unit);
                    cmdItem.Parameters.AddWithValue("@l", line);
                    cmdItem.Connection = con;
                    cmdItem.Transaction = tx;
                    cmdItem.ExecuteNonQuery();

                    // stock 
                    SqlCommand cmdStock = new SqlCommand();
                    cmdStock.CommandType = CommandType.Text;
                    cmdStock.CommandText =
                        "UPDATE dbo.Products SET UnitsInStock = UnitsInStock - @q WHERE ProductId = @p"; 
                    cmdStock.Parameters.AddWithValue("@q", qty);
                    cmdStock.Parameters.AddWithValue("@p", pid);
                    cmdStock.Connection = con;
                    cmdStock.Transaction = tx;
                    cmdStock.ExecuteNonQuery();
                }
                tx.Commit();
                MessageBox.Show("Invoice #" + newInvoiceId + " saved.", "SaNa Traders",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                NewInvoice();
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show("Failed to save invoice: " + ex.Message);
            }
        }
        void NewInvoice()
        {
            customerIDTextbox.Clear();
            customerNameTextbox.Clear();
            customerPhoneTextbox.Clear();
            linesTable.Rows.Clear();
            ResetTotals();
            customerIDTextbox.Focus();
        }

        private void customerIDTextbox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Prevents the default "ding" sound on Enter 
                productIDTextbox.Focus(); // Moves focus to the next textbox 
            }
        }

        private void productIDTextbox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Prevents the default "ding" sound on Enter 
                quantityTextbox.Focus(); // Moves focus to the next textbox 
            }
        }

        private void quantityTextbox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Prevents the default "ding" sound on Enter 
                button1.Focus(); // Moves focus to the next textbox 
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
