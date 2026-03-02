using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LombardApp
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblTitle;
        private Label lblError;

        public LoginForm()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Авторизация - Ломбард";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(45, 45, 48);

            // Заголовок
            lblTitle = new Label
            {
                Text = "Вход в систему ломбарда",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.Gold,
                Location = new Point(75, 30),
                Size = new Size(250, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Логин
            Label lblUsername = new Label
            {
                Text = "Имя пользователя:",
                ForeColor = Color.White,
                Location = new Point(50, 80),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10)
            };

            txtUsername = new TextBox
            {
                Location = new Point(180, 80),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Пароль
            Label lblPassword = new Label
            {
                Text = "Пароль:",
                ForeColor = Color.White,
                Location = new Point(50, 120),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10)
            };

            txtPassword = new TextBox
            {
                Location = new Point(180, 120),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10),
                PasswordChar = '*',
                BackColor = Color.FromArgb(64, 64, 64),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Кнопка входа
            btnLogin = new Button
            {
                Text = "Войти",
                Location = new Point(150, 170),
                Size = new Size(100, 35),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.Gold,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // Сообщение об ошибке
            lblError = new Label
            {
                Text = "",
                ForeColor = Color.Red,
                Location = new Point(50, 220),
                Size = new Size(300, 25),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9)
            };

            this.Controls.AddRange(new Control[] {
                lblTitle, lblUsername, txtUsername,
                lblPassword, txtPassword, btnLogin, lblError
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Введите имя пользователя и пароль";
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                btnLogin.Enabled = false;

                string query = "SELECT UserID, FullName, Role FROM Users WHERE Username = @username AND Password = @password AND IsActive = 1";

                var result = DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    using (var command = new SQLiteCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new
                                {
                                    UserId = reader.GetInt32(0),
                                    FullName = reader.GetString(1),
                                    Role = reader.GetString(2)
                                };
                            }
                        }
                    }
                    return null;
                });

                if (result != null)
                {
                    MainForm mainForm = new MainForm(result.UserId, result.FullName, result.Role);
                    this.Hide();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    lblError.Text = "Неверное имя пользователя или пароль";
                    Cursor = Cursors.Default;
                    btnLogin.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Cursor = Cursors.Default;
                btnLogin.Enabled = true;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DbHelper.ForceCleanup();
            base.OnFormClosing(e);
        }
    }
}