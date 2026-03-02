using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LombardApp
{
    public class EmployeeForm : Form
    {
        private int? employeeId;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private ComboBox cmbPosition;
        private NumericUpDown nudExperience;
        private NumericUpDown nudSalary;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private DateTimePicker dtpHireDate;
        private Button btnSave;
        private Button btnCancel;

        public EmployeeForm(int? id = null)
        {
            employeeId = id;
            InitializeComponent();
            if (employeeId.HasValue)
            {
                this.Text = "Редактирование сотрудника";
                LoadEmployee();
            }
            else
            {
                this.Text = "Добавление сотрудника";
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(45, 45, 48);

            int yPos = 20;
            int labelWidth = 120;
            int controlWidth = 300;

            // Имя
            Label lblFirstName = new Label
            {
                Text = "Имя:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            txtFirstName = new TextBox
            {
                Location = new Point(150, yPos),
                Size = new Size(controlWidth, 25),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblFirstName);
            this.Controls.Add(txtFirstName);

            yPos += 40;

            // Фамилия
            Label lblLastName = new Label
            {
                Text = "Фамилия:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            txtLastName = new TextBox
            {
                Location = new Point(150, yPos),
                Size = new Size(controlWidth, 25),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblLastName);
            this.Controls.Add(txtLastName);

            yPos += 40;

            // Должность
            Label lblPosition = new Label
            {
                Text = "Должность:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            cmbPosition = new ComboBox
            {
                Location = new Point(150, yPos),
                Size = new Size(controlWidth, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };
            cmbPosition.Items.AddRange(new[] {
                "Оценщик",
                "Продавец-консультант",
                "Кассир",
                "Управляющий",
                "Охранник",
                "Бухгалтер"
            });

            this.Controls.Add(lblPosition);
            this.Controls.Add(cmbPosition);

            yPos += 40;

            // Опыт
            Label lblExperience = new Label
            {
                Text = "Опыт (лет):",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            nudExperience = new NumericUpDown
            {
                Location = new Point(150, yPos),
                Size = new Size(100, 25),
                Minimum = 0,
                Maximum = 50,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblExperience);
            this.Controls.Add(nudExperience);

            yPos += 40;

            // Зарплата
            Label lblSalary = new Label
            {
                Text = "Зарплата:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            nudSalary = new NumericUpDown
            {
                Location = new Point(150, yPos),
                Size = new Size(150, 25),
                Minimum = 0,
                Maximum = 999999,
                DecimalPlaces = 2,
                ThousandsSeparator = true,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblSalary);
            this.Controls.Add(nudSalary);

            yPos += 40;

            // Телефон
            Label lblPhone = new Label
            {
                Text = "Телефон:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            txtPhone = new TextBox
            {
                Location = new Point(150, yPos),
                Size = new Size(controlWidth, 25),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblPhone);
            this.Controls.Add(txtPhone);

            yPos += 40;

            // Email
            Label lblEmail = new Label
            {
                Text = "Email:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            txtEmail = new TextBox
            {
                Location = new Point(150, yPos),
                Size = new Size(controlWidth, 25),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);

            yPos += 40;

            // Дата найма
            Label lblHireDate = new Label
            {
                Text = "Дата найма:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25)
            };

            dtpHireDate = new DateTimePicker
            {
                Location = new Point(150, yPos),
                Size = new Size(150, 25),
                Value = DateTime.Now,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblHireDate);
            this.Controls.Add(dtpHireDate);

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

        private void LoadEmployee()
        {
            try
            {
                string query = "SELECT * FROM Employees WHERE EmployeeID = @id";

                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    using (var command = new SQLiteCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@id", employeeId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFirstName.Text = reader["FirstName"].ToString();
                                txtLastName.Text = reader["LastName"].ToString();
                                cmbPosition.Text = reader["Position"].ToString();
                                nudExperience.Value = Convert.ToInt32(reader["Experience"]);
                                nudSalary.Value = Convert.ToDecimal(reader["Salary"]);
                                txtPhone.Text = reader["Phone"].ToString();
                                txtEmail.Text = reader["Email"].ToString();
                                dtpHireDate.Value = Convert.ToDateTime(reader["HireDate"]);
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудника: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите имя и фамилию сотрудника", "Проверка",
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
                    if (employeeId.HasValue)
                    {
                        string query = @"UPDATE Employees SET 
                                        FirstName = @firstName,
                                        LastName = @lastName,
                                        Position = @position,
                                        Experience = @experience,
                                        Salary = @salary,
                                        Phone = @phone,
                                        Email = @email,
                                        HireDate = @hireDate
                                        WHERE EmployeeID = @id";

                        using (var command = new SQLiteCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@firstName", txtFirstName.Text);
                            command.Parameters.AddWithValue("@lastName", txtLastName.Text);
                            command.Parameters.AddWithValue("@position", cmbPosition.Text);
                            command.Parameters.AddWithValue("@experience", nudExperience.Value);
                            command.Parameters.AddWithValue("@salary", nudSalary.Value);
                            command.Parameters.AddWithValue("@phone", txtPhone.Text ?? "");
                            command.Parameters.AddWithValue("@email", txtEmail.Text ?? "");
                            command.Parameters.AddWithValue("@hireDate", dtpHireDate.Value);
                            command.Parameters.AddWithValue("@id", employeeId);
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string query = @"INSERT INTO Employees 
                                        (FirstName, LastName, Position, Experience, Salary, Phone, Email, HireDate)
                                        VALUES (@firstName, @lastName, @position, @experience, @salary, @phone, @email, @hireDate)";

                        using (var command = new SQLiteCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@firstName", txtFirstName.Text);
                            command.Parameters.AddWithValue("@lastName", txtLastName.Text);
                            command.Parameters.AddWithValue("@position", cmbPosition.Text);
                            command.Parameters.AddWithValue("@experience", nudExperience.Value);
                            command.Parameters.AddWithValue("@salary", nudSalary.Value);
                            command.Parameters.AddWithValue("@phone", txtPhone.Text ?? "");
                            command.Parameters.AddWithValue("@email", txtEmail.Text ?? "");
                            command.Parameters.AddWithValue("@hireDate", dtpHireDate.Value);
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