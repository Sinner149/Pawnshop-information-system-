using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LombardApp
{
    public class UserForm : Form
    {
        private int? userId;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtFullName;
        private ComboBox cmbRole;
        private CheckBox chkActive;
        private Button btnSave;
        private Button btnCancel;

        public UserForm(int? id = null)
        {
            userId = id;
            InitializeComponent();
            if (userId.HasValue)
            {
                this.Text = "Редактирование пользователя";
                LoadUser();
            }
            else
            {
                this.Text = "Добавление пользователя";
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(45, 45, 48);

            int yPos = 20;

            // Логин
            Label lblUsername = new Label
            {
                Text = "Логин:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(100, 25)
            };

            txtUsername = new TextBox
            {
                Location = new Point(130, yPos),
                Size = new Size(220, 25),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);

            yPos += 40;

            // Пароль
            Label lblPassword = new Label
            {
                Text = "Пароль:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(100, 25)
            };

            txtPassword = new TextBox
            {
                Location = new Point(130, yPos),
                Size = new Size(220, 25),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White,
                PasswordChar = '*'
            };

            if (userId.HasValue)
            {
                txtPassword.Text = "******";
                txtPassword.Enabled = false;
            }

            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);

            yPos += 40;

            // ФИО
            Label lblFullName = new Label
            {
                Text = "ФИО:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(100, 25)
            };

            txtFullName = new TextBox
            {
                Location = new Point(130, yPos),
                Size = new Size(220, 25),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };

            this.Controls.Add(lblFullName);
            this.Controls.Add(txtFullName);

            yPos += 40;

            // Роль
            Label lblRole = new Label
            {
                Text = "Роль:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(100, 25)
            };

            cmbRole = new ComboBox
            {
                Location = new Point(130, yPos),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White
            };
            cmbRole.Items.AddRange(new[] { "Admin", "Manager", "User" });

            this.Controls.Add(lblRole);
            this.Controls.Add(cmbRole);

            yPos += 40;

            // Активен
            chkActive = new CheckBox
            {
                Text = "Активен",
                ForeColor = Color.White,
                Location = new Point(130, yPos),
                Size = new Size(100, 25),
                Checked = true
            };

            this.Controls.Add(chkActive);

            yPos += 50;

            btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(100, yPos),
                Size = new Size(90, 30),
                BackColor = Color.Gold,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(200, yPos),
                Size = new Size(90, 30),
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

        private void LoadUser()
        {
            string query = "SELECT * FROM Users WHERE UserID = @id";

            using (var connection = new SQLiteConnection(DbHelper.ConnectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtUsername.Text = reader["Username"].ToString();
                            txtFullName.Text = reader["FullName"].ToString();
                            cmbRole.Text = reader["Role"].ToString();
                            chkActive.Checked = Convert.ToBoolean(reader["IsActive"]);
                        }
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Введите логин");
                this.DialogResult = DialogResult.None;
                return;
            }

            if (!userId.HasValue && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль");
                this.DialogResult = DialogResult.None;
                return;
            }

            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    if (userId.HasValue)
                    {
                        string query = @"UPDATE Users SET 
                                        Username = @username,
                                        FullName = @fullName,
                                        Role = @role,
                                        IsActive = @isActive
                                        WHERE UserID = @id";

                        using (var command = new SQLiteCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@username", txtUsername.Text);
                            command.Parameters.AddWithValue("@fullName", txtFullName.Text);
                            command.Parameters.AddWithValue("@role", cmbRole.Text);
                            command.Parameters.AddWithValue("@isActive", chkActive.Checked ? 1 : 0);
                            command.Parameters.AddWithValue("@id", userId);
                            command.ExecuteNonQuery();
                        }

                        if (txtPassword.Text != "******" && !string.IsNullOrWhiteSpace(txtPassword.Text))
                        {
                            string updatePass = "UPDATE Users SET Password = @password WHERE UserID = @id";
                            using (var command = new SQLiteCommand(updatePass, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@password", txtPassword.Text);
                                command.Parameters.AddWithValue("@id", userId);
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                    else
                    {
                        string query = @"INSERT INTO Users 
                                        (Username, Password, FullName, Role, IsActive)
                                        VALUES (@username, @password, @fullName, @role, @isActive)";

                        using (var command = new SQLiteCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@username", txtUsername.Text);
                            command.Parameters.AddWithValue("@password", txtPassword.Text);
                            command.Parameters.AddWithValue("@fullName", txtFullName.Text);
                            command.Parameters.AddWithValue("@role", cmbRole.Text);
                            command.Parameters.AddWithValue("@isActive", chkActive.Checked ? 1 : 0);
                            command.ExecuteNonQuery();
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                this.DialogResult = DialogResult.None;
            }
        }
    }
}