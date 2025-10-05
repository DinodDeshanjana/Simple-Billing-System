namespace Simple_Billing_System
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.customerIDTextbox = new System.Windows.Forms.TextBox();
            this.productIDTextbox = new System.Windows.Forms.TextBox();
            this.customerNameTextbox = new System.Windows.Forms.TextBox();
            this.productDescriptionTextbox = new System.Windows.Forms.TextBox();
            this.subtotalTextbox = new System.Windows.Forms.TextBox();
            this.customerPhoneTextbox = new System.Windows.Forms.TextBox();
            this.unitPriceTextbox = new System.Windows.Forms.TextBox();
            this.quantityTextbox = new System.Windows.Forms.TextBox();
            this.taxTextbox = new System.Windows.Forms.TextBox();
            this.grandTotalTextbox = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.invoiceLinesDataGridView = new System.Windows.Forms.DataGridView();
            this.billingDBDataSet = new Simple_Billing_System.BillingDBDataSet();
            this.billingDBDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.customersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.customersTableAdapter = new Simple_Billing_System.BillingDBDataSetTableAdapters.CustomersTableAdapter();
            this.billingDBDataSetBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.fKSalesInvoicesCustomersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.salesInvoicesTableAdapter = new Simple_Billing_System.BillingDBDataSetTableAdapters.SalesInvoicesTableAdapter();
            this.fKSalesInvoicesCustomersBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.salesInvoicesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.salesInvoiceItemsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.salesInvoiceItemsTableAdapter = new Simple_Billing_System.BillingDBDataSetTableAdapters.SalesInvoiceItemsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.invoiceLinesDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.billingDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.billingDBDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.customersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.billingDBDataSetBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKSalesInvoicesCustomersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKSalesInvoicesCustomersBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesInvoicesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesInvoiceItemsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DodgerBlue;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(-9, -2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(963, 67);
            this.label1.TabIndex = 21;
            this.label1.Text = "Desha Traders - Invoice";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(43, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 23);
            this.label2.TabIndex = 22;
            this.label2.Text = "Customer ID:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(212, 90);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 23);
            this.label3.TabIndex = 23;
            this.label3.Text = "First Name:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(454, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 23);
            this.label4.TabIndex = 24;
            this.label4.Text = "Phone:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(43, 177);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(141, 23);
            this.label5.TabIndex = 25;
            this.label5.Text = "Enter Product ID:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(212, 177);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 23);
            this.label6.TabIndex = 26;
            this.label6.Text = "Description:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(454, 177);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(51, 23);
            this.label7.TabIndex = 27;
            this.label7.Text = "Price:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(632, 177);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(81, 23);
            this.label8.TabIndex = 28;
            this.label8.Text = "Quantity:";
            // 
            // customerIDTextbox
            // 
            this.customerIDTextbox.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerIDTextbox.Location = new System.Drawing.Point(47, 116);
            this.customerIDTextbox.Name = "customerIDTextbox";
            this.customerIDTextbox.Size = new System.Drawing.Size(139, 30);
            this.customerIDTextbox.TabIndex = 29;
            this.customerIDTextbox.Leave += new System.EventHandler(this.customerIDTextbox_Leave);
            // 
            // productIDTextbox
            // 
            this.productIDTextbox.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productIDTextbox.Location = new System.Drawing.Point(47, 212);
            this.productIDTextbox.Name = "productIDTextbox";
            this.productIDTextbox.Size = new System.Drawing.Size(139, 30);
            this.productIDTextbox.TabIndex = 30;
            this.productIDTextbox.Leave += new System.EventHandler(this.productIDTextbox_Leave);
            // 
            // customerNameTextbox
            // 
            this.customerNameTextbox.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerNameTextbox.Location = new System.Drawing.Point(216, 116);
            this.customerNameTextbox.Name = "customerNameTextbox";
            this.customerNameTextbox.Size = new System.Drawing.Size(211, 30);
            this.customerNameTextbox.TabIndex = 31;
            // 
            // productDescriptionTextbox
            // 
            this.productDescriptionTextbox.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productDescriptionTextbox.Location = new System.Drawing.Point(216, 212);
            this.productDescriptionTextbox.Name = "productDescriptionTextbox";
            this.productDescriptionTextbox.Size = new System.Drawing.Size(211, 30);
            this.productDescriptionTextbox.TabIndex = 32;
            // 
            // subtotalTextbox
            // 
            this.subtotalTextbox.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subtotalTextbox.Location = new System.Drawing.Point(257, 451);
            this.subtotalTextbox.Name = "subtotalTextbox";
            this.subtotalTextbox.Size = new System.Drawing.Size(150, 30);
            this.subtotalTextbox.TabIndex = 33;
            // 
            // customerPhoneTextbox
            // 
            this.customerPhoneTextbox.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerPhoneTextbox.Location = new System.Drawing.Point(458, 116);
            this.customerPhoneTextbox.Name = "customerPhoneTextbox";
            this.customerPhoneTextbox.Size = new System.Drawing.Size(255, 30);
            this.customerPhoneTextbox.TabIndex = 33;
            // 
            // unitPriceTextbox
            // 
            this.unitPriceTextbox.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.unitPriceTextbox.Location = new System.Drawing.Point(458, 212);
            this.unitPriceTextbox.Name = "unitPriceTextbox";
            this.unitPriceTextbox.Size = new System.Drawing.Size(135, 30);
            this.unitPriceTextbox.TabIndex = 34;
            // 
            // quantityTextbox
            // 
            this.quantityTextbox.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quantityTextbox.Location = new System.Drawing.Point(636, 212);
            this.quantityTextbox.Name = "quantityTextbox";
            this.quantityTextbox.Size = new System.Drawing.Size(100, 30);
            this.quantityTextbox.TabIndex = 35;
            // 
            // taxTextbox
            // 
            this.taxTextbox.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taxTextbox.Location = new System.Drawing.Point(493, 451);
            this.taxTextbox.Name = "taxTextbox";
            this.taxTextbox.Size = new System.Drawing.Size(100, 30);
            this.taxTextbox.TabIndex = 36;
            // 
            // grandTotalTextbox
            // 
            this.grandTotalTextbox.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grandTotalTextbox.Location = new System.Drawing.Point(493, 515);
            this.grandTotalTextbox.Name = "grandTotalTextbox";
            this.grandTotalTextbox.Size = new System.Drawing.Size(100, 30);
            this.grandTotalTextbox.TabIndex = 37;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(167, 454);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(84, 23);
            this.label9.TabIndex = 38;
            this.label9.Text = "Sub Total:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(436, 454);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(39, 23);
            this.label10.TabIndex = 39;
            this.label10.Text = "Tax:";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(359, 518);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(102, 23);
            this.label11.TabIndex = 40;
            this.label11.Text = "Grand Total:";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(761, 160);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 56);
            this.button1.TabIndex = 41;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(623, 448);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(139, 43);
            this.button2.TabIndex = 42;
            this.button2.Text = "Confirm Order";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(623, 509);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(139, 43);
            this.button3.TabIndex = 43;
            this.button3.Text = "New Invoice";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // invoiceLinesDataGridView
            // 
            this.invoiceLinesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.invoiceLinesDataGridView.Location = new System.Drawing.Point(47, 271);
            this.invoiceLinesDataGridView.Name = "invoiceLinesDataGridView";
            this.invoiceLinesDataGridView.RowTemplate.Height = 24;
            this.invoiceLinesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.invoiceLinesDataGridView.Size = new System.Drawing.Size(715, 150);
            this.invoiceLinesDataGridView.TabIndex = 44;
            // 
            // billingDBDataSet
            // 
            this.billingDBDataSet.DataSetName = "BillingDBDataSet";
            this.billingDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // billingDBDataSetBindingSource
            // 
            this.billingDBDataSetBindingSource.DataSource = this.billingDBDataSet;
            this.billingDBDataSetBindingSource.Position = 0;
            // 
            // customersBindingSource
            // 
            this.customersBindingSource.DataMember = "Customers";
            this.customersBindingSource.DataSource = this.billingDBDataSet;
            // 
            // customersTableAdapter
            // 
            this.customersTableAdapter.ClearBeforeFill = true;
            // 
            // billingDBDataSetBindingSource1
            // 
            this.billingDBDataSetBindingSource1.DataSource = this.billingDBDataSet;
            this.billingDBDataSetBindingSource1.Position = 0;
            // 
            // fKSalesInvoicesCustomersBindingSource
            // 
            this.fKSalesInvoicesCustomersBindingSource.DataMember = "FK_SalesInvoices_Customers";
            this.fKSalesInvoicesCustomersBindingSource.DataSource = this.customersBindingSource;
            // 
            // salesInvoicesTableAdapter
            // 
            this.salesInvoicesTableAdapter.ClearBeforeFill = true;
            // 
            // fKSalesInvoicesCustomersBindingSource1
            // 
            this.fKSalesInvoicesCustomersBindingSource1.DataMember = "FK_SalesInvoices_Customers";
            this.fKSalesInvoicesCustomersBindingSource1.DataSource = this.customersBindingSource;
            // 
            // salesInvoicesBindingSource
            // 
            this.salesInvoicesBindingSource.DataMember = "SalesInvoices";
            this.salesInvoicesBindingSource.DataSource = this.billingDBDataSetBindingSource;
            // 
            // salesInvoiceItemsBindingSource
            // 
            this.salesInvoiceItemsBindingSource.DataMember = "SalesInvoiceItems";
            this.salesInvoiceItemsBindingSource.DataSource = this.billingDBDataSet;
            // 
            // salesInvoiceItemsTableAdapter
            // 
            this.salesInvoiceItemsTableAdapter.ClearBeforeFill = true;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(953, 581);
            this.Controls.Add(this.invoiceLinesDataGridView);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.grandTotalTextbox);
            this.Controls.Add(this.taxTextbox);
            this.Controls.Add(this.quantityTextbox);
            this.Controls.Add(this.unitPriceTextbox);
            this.Controls.Add(this.customerPhoneTextbox);
            this.Controls.Add(this.subtotalTextbox);
            this.Controls.Add(this.productDescriptionTextbox);
            this.Controls.Add(this.customerNameTextbox);
            this.Controls.Add(this.productIDTextbox);
            this.Controls.Add(this.customerIDTextbox);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.invoiceLinesDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.billingDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.billingDBDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.customersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.billingDBDataSetBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKSalesInvoicesCustomersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKSalesInvoicesCustomersBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesInvoicesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesInvoiceItemsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox customerIDTextbox;
        private System.Windows.Forms.TextBox productIDTextbox;
        private System.Windows.Forms.TextBox customerNameTextbox;
        private System.Windows.Forms.TextBox productDescriptionTextbox;
        private System.Windows.Forms.TextBox subtotalTextbox;
        private System.Windows.Forms.TextBox customerPhoneTextbox;
        private System.Windows.Forms.TextBox unitPriceTextbox;
        private System.Windows.Forms.TextBox quantityTextbox;
        private System.Windows.Forms.TextBox taxTextbox;
        private System.Windows.Forms.TextBox grandTotalTextbox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridView invoiceLinesDataGridView;
        private System.Windows.Forms.BindingSource billingDBDataSetBindingSource;
        private BillingDBDataSet billingDBDataSet;
        private System.Windows.Forms.BindingSource customersBindingSource;
        private BillingDBDataSetTableAdapters.CustomersTableAdapter customersTableAdapter;
        private System.Windows.Forms.BindingSource billingDBDataSetBindingSource1;
        private System.Windows.Forms.BindingSource fKSalesInvoicesCustomersBindingSource;
        private BillingDBDataSetTableAdapters.SalesInvoicesTableAdapter salesInvoicesTableAdapter;
        private System.Windows.Forms.BindingSource salesInvoicesBindingSource;
        private System.Windows.Forms.BindingSource fKSalesInvoicesCustomersBindingSource1;
        private System.Windows.Forms.BindingSource salesInvoiceItemsBindingSource;
        private BillingDBDataSetTableAdapters.SalesInvoiceItemsTableAdapter salesInvoiceItemsTableAdapter;
    }
}