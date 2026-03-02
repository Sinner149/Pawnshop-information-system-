using System;
using System.Windows.Forms;

namespace LombardApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Инициализация SQLite перед всем остальным
            SQLiteConfig.Initialize();

            // Проверка базы данных
            if (!DatabaseChecker.CheckDatabase())
            {
                MessageBox.Show("Невозможно продолжить работу из-за проблем с базой данных.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}