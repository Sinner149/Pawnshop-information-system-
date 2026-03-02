using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LombardApp
{
    public class PawnForm : Form
    {
        private ComboBox cmbProduct;
        private TextBox txtCustomerName;
        private TextBox txtCustomerPhone;
        private NumericUpDown nudPawnAmount;
        private NumericUpDown nudInterestRate;
        private Button btnSave;
        private Button btnCancel;

        public PawnForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Оформление залога";
            this.Size = new Size(500, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(45, 45, 48);

            int yPos = 20;
            int labelWidth = 120;
            int controlWidth = 300;

            // Товар
            Label lblProduct = new Label
            {
                Text = "Товар:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            cmbProduct = new ComboBox
            {
                Location = new Point(150, yPos),
                Size = new Size(controlWidth, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };
            cmbProduct.SelectedIndexChanged += CmbProduct_SelectedIndexChanged;

            this.Controls.Add(lblProduct);
            this.Controls.Add(cmbProduct);

            yPos += 40;

            // Имя клиента
            Label lblCustomerName = new Label
            {
                Text = "Имя клиента:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            txtCustomerName = new TextBox
            {
                Location = new Point(150, yPos),
                Size = new Size(controlWidth, 25),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblCustomerName);
            this.Controls.Add(txtCustomerName);

            yPos += 40;

            // Телефон клиента
            Label lblCustomerPhone = new Label
            {
                Text = "Телефон:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            txtCustomerPhone = new TextBox
            {
                Location = new Point(150, yPos),
                Size = new Size(controlWidth, 25),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblCustomerPhone);
            this.Controls.Add(txtCustomerPhone);

            yPos += 40;

            // Сумма залога
            Label lblPawnAmount = new Label
            {
                Text = "Сумма залога:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            nudPawnAmount = new NumericUpDown
            {
                Location = new Point(150, yPos),
                Size = new Size(150, 25),
                Minimum = 0,
                Maximum = 9999999,
                DecimalPlaces = 2,
                ThousandsSeparator = true,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblPawnAmount);
            this.Controls.Add(nudPawnAmount);

            yPos += 40;

            // Процентная ставка
            Label lblInterestRate = new Label
            {
                Text = "Ставка %:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            nudInterestRate = new NumericUpDown
            {
                Location = new Point(150, yPos),
                Size = new Size(100, 25),
                Minimum = 0,
                Maximum = 100,
                Value = 20,
                DecimalPlaces = 1,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblInterestRate);
            this.Controls.Add(nudInterestRate);

            yPos += 50;

            btnSave = new Button
            {
                Text = "Оформить",
                Location = new Point(150, yPos),
                Size = new Size(100, 35),
                BackColor = Color.Gold,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(270, yPos),
                Size = new Size(100, 35),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadProducts()
        {
            string query = "SELECT ProductID, ProductName FROM Products WHERE Quantity > 0";
            DataTable dt = DbHelper.GetDataTable(query);

            DataRow emptyRow = dt.NewRow();
            emptyRow["ProductID"] = 0;
            emptyRow["ProductName"] = "-- Выберите товар --";
            dt.Rows.InsertAt(emptyRow, 0);

            cmbProduct.DataSource = dt;
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";
            cmbProduct.SelectedIndex = 0;
        }

        private void CmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex > 0)
            {
                DataRowView row = cmbProduct.SelectedItem as DataRowView;
                if (row != null)
                {
                    int productId = Convert.ToInt32(row["ProductID"]);

                    string query = "SELECT PurchasePrice FROM Products WHERE ProductID = @id";
                    object result = DbHelper.ExecuteScalar(query, cmd => cmd.Parameters.AddWithValue("@id", productId));

                    if (result != null)
                    {
                        decimal price = Convert.ToDecimal(result);
                        nudPawnAmount.Value = price * 0.7m;
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex <= 0)
            {
                MessageBox.Show("Выберите товар");
                this.DialogResult = DialogResult.None;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Введите имя клиента");
                this.DialogResult = DialogResult.None;
                return;
            }

            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    DataRowView row = cmbProduct.SelectedItem as DataRowView;
                    int productId = Convert.ToInt32(row["ProductID"]);

                    string insertQuery = @"INSERT INTO Pawns 
                                          (ProductID, CustomerName, CustomerPhone, PawnDate, 
                                           PawnAmount, InterestRate, IsReturned)
                                          VALUES (@productId, @customerName, @customerPhone, 
                                                  @pawnDate, @pawnAmount, @interestRate, 0)";

                    using (var command = new SQLiteCommand(insertQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@productId", productId);
                        command.Parameters.AddWithValue("@customerName", txtCustomerName.Text);
                        command.Parameters.AddWithValue("@customerPhone", txtCustomerPhone.Text);
                        command.Parameters.AddWithValue("@pawnDate", DateTime.Now);
                        command.Parameters.AddWithValue("@pawnAmount", nudPawnAmount.Value);
                        command.Parameters.AddWithValue("@interestRate", nudInterestRate.Value);
                        command.ExecuteNonQuery();
                    }

                    string updateQuery = "UPDATE Products SET Quantity = Quantity - 1 WHERE ProductID = @id";
                    using (var command = new SQLiteCommand(updateQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@id", productId);
                        command.ExecuteNonQuery();
                    }
                });

                MessageBox.Show("Залог успешно оформлен");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка оформления залога: {ex.Message}");
                this.DialogResult = DialogResult.None;
            }
        }
    }
}