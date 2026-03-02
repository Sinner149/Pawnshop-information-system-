using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LombardApp
{
    public class ProductForm : Form
    {
        private int? productId;
        private TextBox txtName;
        private ComboBox cmbCategory;
        private TextBox txtDescription;
        private NumericUpDown nudQuantity;
        private NumericUpDown nudPurchasePrice;
        private NumericUpDown nudSellingPrice;
        private Button btnSave;
        private Button btnCancel;

        public ProductForm(int? id = null)
        {
            productId = id;
            InitializeComponent();
            if (productId.HasValue)
            {
                this.Text = "Редактирование товара";
                LoadProduct();
            }
            else
            {
                this.Text = "Добавление товара";
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(45, 45, 48);

            int yPos = 20;

            // Название товара
            Label lblName = new Label
            {
                Text = "Название товара:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(120, 25)
            };

            txtName = new TextBox
            {
                Location = new Point(150, yPos),
                Size = new Size(300, 25),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblName);
            this.Controls.Add(txtName);

            yPos += 40;

            // Категория
            Label lblCategory = new Label
            {
                Text = "Категория:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(120, 25)
            };

            cmbCategory = new ComboBox
            {
                Location = new Point(150, yPos),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };
            cmbCategory.Items.AddRange(new[] {
                "Ювелирные изделия",
                "Техника",
                "Часы",
                "Антиквариат",
                "Инструменты",
                "Другое"
            });

            this.Controls.Add(lblCategory);
            this.Controls.Add(cmbCategory);

            yPos += 40;

            // Описание
            Label lblDescription = new Label
            {
                Text = "Описание:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(120, 25)
            };

            txtDescription = new TextBox
            {
                Location = new Point(150, yPos),
                Size = new Size(300, 60),
                Multiline = true,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblDescription);
            this.Controls.Add(txtDescription);

            yPos += 70;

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
                Minimum = 0,
                Maximum = 9999,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblQuantity);
            this.Controls.Add(nudQuantity);

            yPos += 40;

            // Цена закупки
            Label lblPurchasePrice = new Label
            {
                Text = "Цена закупки:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(120, 25)
            };

            nudPurchasePrice = new NumericUpDown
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

            this.Controls.Add(lblPurchasePrice);
            this.Controls.Add(nudPurchasePrice);

            yPos += 40;

            // Цена продажи
            Label lblSellingPrice = new Label
            {
                Text = "Цена продажи:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(120, 25)
            };

            nudSellingPrice = new NumericUpDown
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

            this.Controls.Add(lblSellingPrice);
            this.Controls.Add(nudSellingPrice);

            yPos += 50;

            btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(150, yPos),
                Size = new Size(100, 35),
                BackColor = Color.Gold,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK,
                Cursor = Cursors.Hand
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
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadProduct()
        {
            try
            {
                string query = "SELECT * FROM Products WHERE ProductID = @id";

                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    using (var command = new SQLiteCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@id", productId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtName.Text = reader["ProductName"].ToString();
                                cmbCategory.Text = reader["Category"].ToString();
                                txtDescription.Text = reader["Description"].ToString();
                                nudQuantity.Value = Convert.ToInt32(reader["Quantity"]);
                                nudPurchasePrice.Value = Convert.ToDecimal(reader["PurchasePrice"]);
                                nudSellingPrice.Value = Convert.ToDecimal(reader["SellingPrice"]);
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товара: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название товара", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                btnSave.Enabled = false;

                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    if (productId.HasValue)
                    {
                        string query = @"UPDATE Products SET 
                                        ProductName = @name,
                                        Category = @category,
                                        Description = @description,
                                        Quantity = @quantity,
                                        PurchasePrice = @purchasePrice,
                                        SellingPrice = @sellingPrice
                                        WHERE ProductID = @id";

                        using (var command = new SQLiteCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@name", txtName.Text);
                            command.Parameters.AddWithValue("@category", cmbCategory.Text ?? "");
                            command.Parameters.AddWithValue("@description", txtDescription.Text ?? "");
                            command.Parameters.AddWithValue("@quantity", nudQuantity.Value);
                            command.Parameters.AddWithValue("@purchasePrice", nudPurchasePrice.Value);
                            command.Parameters.AddWithValue("@sellingPrice", nudSellingPrice.Value);
                            command.Parameters.AddWithValue("@id", productId);
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string query = @"INSERT INTO Products 
                                        (ProductName, Category, Description, Quantity, PurchasePrice, SellingPrice)
                                        VALUES (@name, @category, @description, @quantity, @purchasePrice, @sellingPrice)";

                        using (var command = new SQLiteCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@name", txtName.Text);
                            command.Parameters.AddWithValue("@category", cmbCategory.Text ?? "");
                            command.Parameters.AddWithValue("@description", txtDescription.Text ?? "");
                            command.Parameters.AddWithValue("@quantity", nudQuantity.Value);
                            command.Parameters.AddWithValue("@purchasePrice", nudPurchasePrice.Value);
                            command.Parameters.AddWithValue("@sellingPrice", nudSellingPrice.Value);
                            command.ExecuteNonQuery();
                        }
                    }
                });

                Cursor = Cursors.Default;
                btnSave.Enabled = true;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                btnSave.Enabled = true;
                MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\nПовторите попытку.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DbHelper.ForceCleanup();
            base.OnFormClosing(e);
        }
    }
}