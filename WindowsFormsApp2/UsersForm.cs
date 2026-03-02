using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LombardApp
{
    public class UsersForm : Form
    {
        private DataGridView dgvUsers;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;

        public UsersForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Управление пользователями";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(45, 45, 48);

            // Панель с кнопками
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(60, 60, 64)
            };

            btnAdd = CreateButton("Добавить", 10);
            btnAdd.Click += BtnAdd_Click;

            btnEdit = CreateButton("Изменить", 140);
            btnEdit.Click += BtnEdit_Click;

            btnDelete = CreateButton("Удалить", 270);
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = CreateButton("Обновить", 400);
            btnRefresh.Click += (s, e) => LoadUsers();

            buttonPanel.Controls.AddRange(new[] { btnAdd, btnEdit, btnDelete, btnRefresh });

            // Таблица пользователей
            dgvUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.White,
                GridColor = Color.Gray,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false
            };

            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(64, 64, 64);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gold;
            dgvUsers.RowsDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvUsers.RowsDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(55, 55, 58);

            this.Controls.Add(dgvUsers);
            this.Controls.Add(buttonPanel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Button CreateButton(string text, int x)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, 10),
                Size = new Size(120, 30),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.Gold,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
        }

        private void LoadUsers()
        {
            try
            {
                string query = "SELECT UserID, Username AS 'Логин', FullName AS 'ФИО', " +
                              "Role AS 'Роль', CASE WHEN IsActive = 1 THEN 'Да' ELSE 'Нет' END AS 'Активен' " +
                              "FROM Users";

                DataTable dt = DbHelper.GetDataTable(query);
                dgvUsers.DataSource = dt;

                if (dgvUsers.Columns["UserID"] != null)
                    dgvUsers.Columns["UserID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}");
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var form = new UserForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserID"].Value);
                var form = new UserForm(userId);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserID"].Value);
                string username = dgvUsers.SelectedRows[0].Cells["Логин"].Value.ToString();

                if (username == "admin")
                {
                    MessageBox.Show("Нельзя удалить администратора по умолчанию");
                    return;
                }

                var result = MessageBox.Show($"Удалить пользователя {username}?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string query = "DELETE FROM Users WHERE UserID = @id";
                    DbHelper.ExecuteNonQuery(query, cmd => cmd.Parameters.AddWithValue("@id", userId));

                    LoadUsers();
                }
            }
        }
    }
}