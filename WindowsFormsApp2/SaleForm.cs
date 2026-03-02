using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LombardApp
{
    public class SaleForm : Form
    {
        private ComboBox cmbProduct;
        private NumericUpDown nudQuantity;
        private TextBox txtCustomerName;
        private Label lblTotalPrice;
        private Button btnSell;
        private Button btnCancel;

        public SaleForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Продажа товара";
            this.Size = new Size(500, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(45, 45, 48);

            int yPos = 20;

            // Товар
            Label lblProduct = new Label
            {
                Text = "Товар:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(120, 25)
            };

            cmbProduct = new ComboBox
            {
                Location = new Point(150, yPos),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };
            cmbProduct.SelectedIndexChanged += CmbProduct_SelectedIndexChanged;

            this.Controls.Add(lblProduct);
            this.Controls.Add(cmbProduct);

            yPos += 40;

            // Количество
            Label lblQuantity = new Label
            {
                Text = "Количество:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(120, 25)
            };

            nudQuantity = new NumericUpDown
            {
                Location = new Point(150, yPos),
                Size = new Size(100, 25),
                Minimum = 1,
                Maximum = 999,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };
            nudQuantity.ValueChanged += NudQuantity_ValueChanged;

            this.Controls.Add(lblQuantity);
            this.Controls.Add(nudQuantity);

            yPos += 40;

            // Имя клиента
            Label lblCustomer = new Label
            {
                Text = "Имя клиента:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(120, 25)
            };

            txtCustomerName = new TextBox
            {
                Location = new Point(150, yPos),
                Size = new Size(300, 25),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblCustomer);
            this.Controls.Add(txtCustomerName);

            yPos += 40;

            // Общая сумма
            Label lblTotal = new Label
            {
                Text = "Итого:",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, yPos),
                Size = new Size(120, 25)
            };

            lblTotalPrice = new Label
            {
                Text = "0.00 ₽",
                ForeColor = Color.Gold,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(150, yPos),
                Size = new Size(150, 25)
            };

            this.Controls.Add(lblTotal);
            this.Controls.Add(lblTotalPrice);

            yPos += 50;

            btnSell = new Button
            {
                Text = "Продать",
                Location = new Point(150, yPos),
                Size = new Size(100, 35),
                BackColor = Color.Gold,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            btnSell.Click += BtnSell_Click;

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

            this.Controls.Add(btnSell);
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadProducts()
        {
            string query = "SELECT ProductID, ProductName, Quantity, SellingPrice FROM Products WHERE Quantity > 0";
            DataTable dt = DbHelper.GetDataTable(query);

            DataRow emptyRow = dt.NewRow();
            emptyRow["ProductID"] = 0;
            emptyRow["ProductName"] = "-- Выберите товар --";
            emptyRow["Quantity"] = 0;
            emptyRow["SellingPrice"] = 0;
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
                    int maxQuantity = Convert.ToInt32(row["Quantity"]);
                    nudQuantity.Maximum = maxQuantity;

                    UpdateTotalPrice();
                }
            }
            else
            {
                nudQuantity.Maximum = 999;
                lblTotalPrice.Text = "0.00 ₽";
            }
        }

        private void NudQuantity_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            if (cmbProduct.SelectedIndex > 0)
            {
                DataRowView row = cmbProduct.SelectedItem as DataRowView;
                if (row != null)
                {
                    decimal price = Convert.ToDecimal(row["SellingPrice"]);
                    decimal total = price * nudQuantity.Value;
                    lblTotalPrice.Text = $"{total:C2}";
                }
            }
        }

        private void BtnSell_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex <= 0)
            {
                MessageBox.Show("Выберите товар");
                this.DialogResult = DialogResult.None;
                return;
            }

            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    DataRowView row = cmbProduct.SelectedItem as DataRowView;
                    int productId = Convert.ToInt32(row["ProductID"]);
                    decimal price = Convert.ToDecimal(row["SellingPrice"]);
                    int currentQuantity = Convert.ToInt32(row["Quantity"]);

                    if (nudQuantity.Value > currentQuantity)
                    {
                        throw new Exception("Недостаточно товара на складе");
                    }

                    string insertQuery = @"INSERT INTO Sales 
                                          (ProductID, SaleDate, Quantity, SalePrice, CustomerName)
                                          VALUES (@productId, @saleDate, @quantity, @salePrice, @customerName)";

                    using (var command = new SQLiteCommand(insertQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@productId", productId);
                        command.Parameters.AddWithValue("@saleDate", DateTime.Now);
                        command.Parameters.AddWithValue("@quantity", nudQuantity.Value);
                        command.Parameters.AddWithValue("@salePrice", price);
                        command.Parameters.AddWithValue("@customerName", txtCustomerName.Text);
                        command.ExecuteNonQuery();
                    }

                    string updateQuery = "UPDATE Products SET Quantity = Quantity - @quantity WHERE ProductID = @id";
                    using (var command = new SQLiteCommand(updateQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@quantity", nudQuantity.Value);
                        command.Parameters.AddWithValue("@id", productId);
                        command.ExecuteNonQuery();
                    }
                });

                MessageBox.Show("Продажа оформлена успешно");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка оформления продажи: {ex.Message}");
                this.DialogResult = DialogResult.None;
            }
        }
    }
}