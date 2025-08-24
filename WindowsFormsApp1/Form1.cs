using ClassLibrary2; // We only need to reference Library 2 here
using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private CurrencyConverter converter; // Object for conversion

        public Form1()
        {
            InitializeComponent();
            converter = new CurrencyConverter();

            // Add currency options to combo boxes
            comboFrom.Items.Add("AUD");
            comboFrom.Items.Add("MYR");
            comboFrom.Items.Add("CNY");

            comboTo.Items.Add("AUD");
            comboTo.Items.Add("MYR");
            comboTo.Items.Add("CNY");

            // Set default selections
            comboFrom.SelectedIndex = 0;
            comboTo.SelectedIndex = 1;
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                // Get amount from textbox
                decimal amount = Convert.ToDecimal(txtAmount.Text);

                // Get selected currencies
                string fromCurrency = comboFrom.SelectedItem.ToString();
                string toCurrency = comboTo.SelectedItem.ToString();

                // Prevent converting to same currency
                if (fromCurrency == toCurrency)
                {
                    MessageBox.Show("Please select two different currencies.");
                    return;
                }

                // Do the conversion
                decimal result = converter.ConvertCurrency(fromCurrency, toCurrency, amount);

                // Show the result
                lblResult.Text = $"{amount} {fromCurrency} = {result} {toCurrency}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid number for the amount.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private ComboBox comboFrom;
        private ComboBox comboTo;
        private TextBox txtAmount;
        private Button btnConvert;

        private void InitializeComponent()
        {
            comboFrom = new ComboBox();
            comboTo = new ComboBox();
            txtAmount = new TextBox();
            btnConvert = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // comboFrom
            // 
            comboFrom.FormattingEnabled = true;
            comboFrom.Location = new System.Drawing.Point(250, 50);
            comboFrom.Name = "comboFrom";
            comboFrom.Size = new System.Drawing.Size(200, 40);
            comboFrom.TabIndex = 4;
            // 
            // comboTo
            // 
            comboTo.FormattingEnabled = true;
            comboTo.Location = new System.Drawing.Point(250, 120);
            comboTo.Name = "comboTo";
            comboTo.Size = new System.Drawing.Size(200, 40);
            comboTo.TabIndex = 3;
            // 
            // txtAmount
            // 
            txtAmount.Location = new System.Drawing.Point(250, 190);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new System.Drawing.Size(200, 39);
            txtAmount.TabIndex = 2;
            // 
            // btnConvert
            // 
            btnConvert.Location = new System.Drawing.Point(250, 260);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new System.Drawing.Size(200, 50);
            btnConvert.TabIndex = 1;
            btnConvert.Text = "Convert";
            btnConvert.Click += btnConvert_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new System.Drawing.Point(250, 330);
            lblResult.Name = "lblResult";
            lblResult.Size = new System.Drawing.Size(0, 32);
            lblResult.TabIndex = 0;
            // 
            // Form1
            // 
            ClientSize = new System.Drawing.Size(709, 458);
            Controls.Add(lblResult);
            Controls.Add(btnConvert);
            Controls.Add(txtAmount);
            Controls.Add(comboTo);
            Controls.Add(comboFrom);
            Name = "Form1";
            Text = "Currency Converter";
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblResult;
    }
}
