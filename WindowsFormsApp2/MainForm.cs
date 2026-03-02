using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LombardApp
{
    public class MainForm : Form
    {
        private int currentUserId;
        private string currentUserFullName;
        private string currentUserRole;

        private TabControl tabControl;
        private DataGridView dgvProducts;
        private DataGridView dgvPawns;
        private DataGridView dgvEmployees;
        private DataGridView dgvSales;

        public MainForm(int userId, string fullName, string role)
        {
            currentUserId = userId;
            currentUserFullName = fullName;
            currentUserRole = role;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = $"Ломбард - Учет товаров и сотрудников - {currentUserFullName} ({currentUserRole})";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(45, 45, 48);

            // Создаем меню
            MenuStrip menuStrip = new MenuStrip
            {
                BackColor = Color.FromArgb(60, 60, 64),
                ForeColor = Color.White
            };

            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Файл");
            ToolStripMenuItem exitItem = new ToolStripMenuItem("Выход");
            exitItem.Click += (s, e) => Application.Exit();
            fileMenu.DropDownItems.Add(exitItem);

            ToolStripMenuItem usersMenu = new ToolStripMenuItem("Пользователи");
            if (currentUserRole == "Admin")
            {
                ToolStripMenuItem manageUsersItem = new ToolStripMenuItem("Управление пользователями");
                manageUsersItem.Click += ManageUsers_Click;
                usersMenu.DropDownItems.Add(manageUsersItem);
            }

            ToolStripMenuItem reportsMenu = new ToolStripMenuItem("Отчеты");
            ToolStripMenuItem pawnsReportItem = new ToolStripMenuItem("Отчет по залогам");
            pawnsReportItem.Click += PawnsReport_Click;
            reportsMenu.DropDownItems.Add(pawnsReportItem);

            menuStrip.Items.Add(fileMenu);
            menuStrip.Items.Add(usersMenu);
            menuStrip.Items.Add(reportsMenu);

            // Вкладки
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(45, 45, 48)
            };

            // Вкладка товаров
            TabPage productsTab = new TabPage("Товары");
            productsTab.BackColor = Color.FromArgb(45, 45, 48);
            CreateProductsTab(productsTab);

            // Вкладка залогов
            TabPage pawnsTab = new TabPage("Залоги");
            pawnsTab.BackColor = Color.FromArgb(45, 45, 48);
            CreatePawnsTab(pawnsTab);

            // Вкладка сотрудников
            TabPage employeesTab = new TabPage("Сотрудники");
            employeesTab.BackColor = Color.FromArgb(45, 45, 48);
            CreateEmployeesTab(employeesTab);

            // Вкладка продаж
            TabPage salesTab = new TabPage("Продажи");
            salesTab.BackColor = Color.FromArgb(45, 45, 48);
            CreateSalesTab(salesTab);

            tabControl.TabPages.Add(productsTab);
            tabControl.TabPages.Add(pawnsTab);
            tabControl.TabPages.Add(employeesTab);
            tabControl.TabPages.Add(salesTab);

            this.Controls.Add(tabControl);
            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void CreateProductsTab(TabPage tab)
        {
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(60, 60, 64)
            };

            Button btnAdd = CreateButton("Добавить товар", 10);
            btnAdd.Click += BtnAddProduct_Click;

            Button btnEdit = CreateButton("Изменить", 140);
            btnEdit.Click += BtnEditProduct_Click;

            Button btnDelete = CreateButton("Удалить", 270);
            btnDelete.Click += BtnDeleteProduct_Click;

            Button btnRefresh = CreateButton("Обновить", 400);
            btnRefresh.Click += (s, e) => LoadProducts();

            buttonPanel.Controls.AddRange(new[] { btnAdd, btnEdit, btnDelete, btnRefresh });

            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.White,
                GridColor = Color.Gray,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AllowUserToAddRows = false
            };

            tab.Controls.Add(dgvProducts);
            tab.Controls.Add(buttonPanel);
        }

        private void CreatePawnsTab(TabPage tab)
        {
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(60, 60, 64)
            };

            Button btnAddPawn = CreateButton("Оформить залог", 10);
            btnAddPawn.Click += BtnAddPawn_Click;

            Button btnReturn = CreateButton("Выкуп", 140);
            btnReturn.Click += BtnReturnPawn_Click;

            Button btnCalcInterest = CreateButton("Рассчитать проценты", 270);
            btnCalcInterest.Click += BtnCalcInterest_Click;

            buttonPanel.Controls.AddRange(new[] { btnAddPawn, btnReturn, btnCalcInterest });

            dgvPawns = new DataGridView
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

            tab.Controls.Add(dgvPawns);
            tab.Controls.Add(buttonPanel);
        }

        private void CreateEmployeesTab(TabPage tab)
        {
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(60, 60, 64)
            };

            Button btnAddEmp = CreateButton("Добавить сотрудника", 10);
            btnAddEmp.Click += BtnAddEmployee_Click;

            Button btnEditEmp = CreateButton("Изменить", 140);
            btnEditEmp.Click += BtnEditEmployee_Click;

            Button btnDeleteEmp = CreateButton("Уволить", 270);
            btnDeleteEmp.Click += BtnDeleteEmployee_Click;

            buttonPanel.Controls.AddRange(new[] { btnAddEmp, btnEditEmp, btnDeleteEmp });

            dgvEmployees = new DataGridView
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

            tab.Controls.Add(dgvEmployees);
            tab.Controls.Add(buttonPanel);
        }

        private void CreateSalesTab(TabPage tab)
        {
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(60, 60, 64)
            };

            Button btnSell = CreateButton("Продажа", 10);
            btnSell.Click += BtnSellProduct_Click;

            buttonPanel.Controls.Add(btnSell);

            dgvSales = new DataGridView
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

            tab.Controls.Add(dgvSales);
            tab.Controls.Add(buttonPanel);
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
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        private void LoadData()
        {
            LoadProducts();
            LoadPawns();
            LoadEmployees();
            LoadSales();
        }

        private void LoadProducts()
        {
            try
            {
                string query = "SELECT ProductID, ProductName AS 'Название', Category AS 'Категория', " +
                              "Quantity AS 'Количество', PurchasePrice AS 'Цена закупки', " +
                              "SellingPrice AS 'Цена продажи' FROM Products ORDER BY ProductName";

                DataTable dt = DbHelper.GetDataTable(query);
                dgvProducts.DataSource = dt;

                if (dgvProducts.Columns["ProductID"] != null)
                    dgvProducts.Columns["ProductID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPawns()
        {
            try
            {
                string query = @"SELECT p.PawnID, pr.ProductName AS 'Товар', 
                                p.CustomerName AS 'Клиент', p.PawnDate AS 'Дата залога',
                                p.PawnAmount AS 'Сумма', p.InterestRate AS 'Ставка %',
                                CASE WHEN p.IsReturned = 1 THEN 'Выкуплен' ELSE 'В залоге' END AS 'Статус'
                                FROM Pawns p
                                JOIN Products pr ON p.ProductID = pr.ProductID
                                ORDER BY p.PawnDate DESC";

                DataTable dt = DbHelper.GetDataTable(query);
                dgvPawns.DataSource = dt;

                if (dgvPawns.Columns["PawnID"] != null)
                    dgvPawns.Columns["PawnID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки залогов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEmployees()
        {
            try
            {
                string query = "SELECT EmployeeID, FirstName AS 'Имя', LastName AS 'Фамилия', " +
                              "Position AS 'Должность', Experience AS 'Опыт (лет)', " +
                              "Salary AS 'Зарплата', Phone AS 'Телефон', Email FROM Employees";

                DataTable dt = DbHelper.GetDataTable(query);
                dgvEmployees.DataSource = dt;

                if (dgvEmployees.Columns["EmployeeID"] != null)
                    dgvEmployees.Columns["EmployeeID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSales()
        {
            try
            {
                string query = @"SELECT s.SaleID, p.ProductName AS 'Товар', 
                                s.SaleDate AS 'Дата', s.Quantity AS 'Количество',
                                s.SalePrice AS 'Цена', s.CustomerName AS 'Клиент'
                                FROM Sales s
                                JOIN Products p ON s.ProductID = p.ProductID
                                ORDER BY s.SaleDate DESC";

                DataTable dt = DbHelper.GetDataTable(query);
                dgvSales.DataSource = dt;

                if (dgvSales.Columns["SaleID"] != null)
                    dgvSales.Columns["SaleID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки продаж: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddProduct_Click(object sender, EventArgs e)
        {
            using (var form = new ProductForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void BtnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                int productId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductID"].Value);
                using (var form = new ProductForm(productId))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadProducts();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Удалить выбранный товар?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int productId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductID"].Value);

                    string query = "DELETE FROM Products WHERE ProductID = @id";
                    DbHelper.ExecuteNonQuery(query, cmd => cmd.Parameters.AddWithValue("@id", productId));

                    LoadProducts();
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnAddPawn_Click(object sender, EventArgs e)
        {
            using (var form = new PawnForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadPawns();
                    LoadProducts();
                }
            }
        }

        private void BtnReturnPawn_Click(object sender, EventArgs e)
        {
            if (dgvPawns.SelectedRows.Count > 0)
            {
                int pawnId = Convert.ToInt32(dgvPawns.SelectedRows[0].Cells["PawnID"].Value);

                var pawnInfo = DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    string selectQuery = "SELECT ProductID, PawnAmount, InterestRate, PawnDate FROM Pawns WHERE PawnID = @id AND IsReturned = 0";

                    using (var command = new SQLiteCommand(selectQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@id", pawnId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new
                                {
                                    ProductId = reader.GetInt32(0),
                                    PawnAmount = reader.GetDecimal(1),
                                    InterestRate = reader.GetDecimal(2),
                                    PawnDate = reader.GetDateTime(3)
                                };
                            }
                        }
                    }
                    return null;
                });

                if (pawnInfo == null)
                {
                    MessageBox.Show("Залог уже выкуплен или не найден", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var days = (DateTime.Now - pawnInfo.PawnDate).Days;
                var interest = pawnInfo.PawnAmount * (pawnInfo.InterestRate / 100) * (days / 30.0m);
                var totalAmount = pawnInfo.PawnAmount + interest;

                var result = MessageBox.Show(
                    $"Сумма к выплате: {pawnInfo.PawnAmount:C2}\n" +
                    $"Проценты ({pawnInfo.InterestRate}%): {interest:C2}\n" +
                    $"Дней в залоге: {days}\n" +
                    $"Итого: {totalAmount:C2}\n\n" +
                    "Подтвердить выкуп?",
                    "Выкуп залога",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    DbHelper.ExecuteInTransaction((connection, transaction) =>
                    {
                        string updateQuery = "UPDATE Pawns SET IsReturned = 1, ReturnDate = @date WHERE PawnID = @id";
                        using (var command = new SQLiteCommand(updateQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@date", DateTime.Now);
                            command.Parameters.AddWithValue("@id", pawnId);
                            command.ExecuteNonQuery();
                        }

                        string updateProductQuery = "UPDATE Products SET Quantity = Quantity + 1 WHERE ProductID = @id";
                        using (var command = new SQLiteCommand(updateProductQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@id", pawnInfo.ProductId);
                            command.ExecuteNonQuery();
                        }
                    });

                    MessageBox.Show($"Выкуп оформлен. Получено: {totalAmount:C2}", "Успешно",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPawns();
                    LoadProducts();
                }
            }
            else
            {
                MessageBox.Show("Выберите залог для выкупа", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnCalcInterest_Click(object sender, EventArgs e)
        {
            if (dgvPawns.SelectedRows.Count > 0)
            {
                int pawnId = Convert.ToInt32(dgvPawns.SelectedRows[0].Cells["PawnID"].Value);

                var pawnInfo = DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    string query = "SELECT PawnAmount, InterestRate, PawnDate FROM Pawns WHERE PawnID = @id AND IsReturned = 0";

                    using (var command = new SQLiteCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@id", pawnId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new
                                {
                                    PawnAmount = reader.GetDecimal(0),
                                    InterestRate = reader.GetDecimal(1),
                                    PawnDate = reader.GetDateTime(2)
                                };
                            }
                        }
                    }
                    return null;
                });

                if (pawnInfo != null)
                {
                    var days = (DateTime.Now - pawnInfo.PawnDate).Days;
                    var interest = pawnInfo.PawnAmount * (pawnInfo.InterestRate / 100) * (days / 30.0m);

                    MessageBox.Show(
                        $"Сумма залога: {pawnInfo.PawnAmount:C2}\n" +
                        $"Процентная ставка: {pawnInfo.InterestRate}%\n" +
                        $"Дней в залоге: {days}\n" +
                        $"Начисленные проценты: {interest:C2}\n" +
                        $"Общая сумма к выкупу: {pawnInfo.PawnAmount + interest:C2}",
                        "Расчет процентов",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void BtnAddEmployee_Click(object sender, EventArgs e)
        {
            if (currentUserRole == "Admin")
            {
                using (var form = new EmployeeForm())
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadEmployees();
                    }
                }
            }
            else
            {
                MessageBox.Show("У вас нет прав для добавления сотрудников", "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEditEmployee_Click(object sender, EventArgs e)
        {
            if (currentUserRole == "Admin")
            {
                if (dgvEmployees.SelectedRows.Count > 0)
                {
                    int employeeId = Convert.ToInt32(dgvEmployees.SelectedRows[0].Cells["EmployeeID"].Value);
                    using (var form = new EmployeeForm(employeeId))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            LoadEmployees();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Выберите сотрудника для редактирования", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("У вас нет прав для редактирования сотрудников", "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (currentUserRole == "Admin")
            {
                if (dgvEmployees.SelectedRows.Count > 0)
                {
                    var result = MessageBox.Show("Уволить выбранного сотрудника?", "Подтверждение",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        int employeeId = Convert.ToInt32(dgvEmployees.SelectedRows[0].Cells["EmployeeID"].Value);

                        string query = "DELETE FROM Employees WHERE EmployeeID = @id";
                        DbHelper.ExecuteNonQuery(query, cmd => cmd.Parameters.AddWithValue("@id", employeeId));

                        LoadEmployees();
                    }
                }
                else
                {
                    MessageBox.Show("Выберите сотрудника для увольнения", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("У вас нет прав для увольнения сотрудников", "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSellProduct_Click(object sender, EventArgs e)
        {
            using (var form = new SaleForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadSales();
                    LoadProducts();
                }
            }
        }

        private void ManageUsers_Click(object sender, EventArgs e)
        {
            if (currentUserRole == "Admin")
            {
                using (var form = new UsersForm())
                {
                    form.ShowDialog();
                }
            }
        }

        private void PawnsReport_Click(object sender, EventArgs e)
        {
            try
            {
                var report = new StringBuilder();
                report.AppendLine("ОТЧЕТ ПО ЗАЛОГАМ");
                report.AppendLine("=================\n");

                var stats = DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    var result = new
                    {
                        ActiveCount = 0,
                        ActiveSum = 0m,
                        ReturnedCount = 0,
                        ReturnedSum = 0m
                    };

                    string activeQuery = "SELECT COUNT(*), IFNULL(SUM(PawnAmount), 0) FROM Pawns WHERE IsReturned = 0";
                    using (var command = new SQLiteCommand(activeQuery, connection, transaction))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                result = new
                                {
                                    ActiveCount = reader.GetInt32(0),
                                    ActiveSum = reader.GetDecimal(1),
                                    ReturnedCount = 0,
                                    ReturnedSum = 0m
                                };
                            }
                        }
                    }

                    string returnedQuery = "SELECT COUNT(*), IFNULL(SUM(PawnAmount), 0) FROM Pawns WHERE IsReturned = 1";
                    using (var command = new SQLiteCommand(returnedQuery, connection, transaction))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                result = new
                                {
                                    ActiveCount = result.ActiveCount,
                                    ActiveSum = result.ActiveSum,
                                    ReturnedCount = reader.GetInt32(0),
                                    ReturnedSum = reader.GetDecimal(1)
                                };
                            }
                        }
                    }

                    return result;
                });

                report.AppendLine($"Активных залогов: {stats.ActiveCount}");
                report.AppendLine($"Общая сумма активных залогов: {stats.ActiveSum:C2}");
                report.AppendLine();
                report.AppendLine($"Выкупленных залогов: {stats.ReturnedCount}");
                report.AppendLine($"Общая сумма выкупленных залогов: {stats.ReturnedSum:C2}");

                if (stats.ActiveCount > 0)
                {
                    report.AppendLine();
                    report.AppendLine("ПРОЦЕНТЫ ПО АКТИВНЫМ ЗАЛОГАМ:");
                    report.AppendLine("------------------------------");

                    string interestQuery = @"
                        SELECT ProductID, CustomerName, PawnAmount, InterestRate, PawnDate,
                               julianday('now') - julianday(PawnDate) as Days
                        FROM Pawns 
                        WHERE IsReturned = 0";

                    DbHelper.ExecuteInTransaction((connection, transaction) =>
                    {
                        using (var command = new SQLiteCommand(interestQuery, connection, transaction))
                        {
                            using (var reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    var amount = reader.GetDecimal(2);
                                    var rate = reader.GetDecimal(3);
                                    var days = reader.GetDouble(4);
                                    var interest = amount * (rate / 100) * (decimal)(days / 30.0);

                                    report.AppendLine($"{reader["CustomerName"]}: {interest:C2}");
                                }
                            }
                        }
                    });
                }

                MessageBox.Show(report.ToString(), "Отчет по залогам",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DbHelper.ForceCleanup();
            base.OnFormClosing(e);
        }
    }
}