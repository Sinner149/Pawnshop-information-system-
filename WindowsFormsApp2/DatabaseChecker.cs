using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace LombardApp
{
    public static class DatabaseChecker
    {
        public static bool CheckDatabase()
        {
            try
            {
                string dbPath = "lombard.db";

                // Проверяем существование файла
                if (!File.Exists(dbPath))
                {
                    return true; // Файл будет создан DatabaseHelper
                }

                // Проверяем, не заблокирован ли файл
                try
                {
                    using (var fs = new FileStream(dbPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                    {
                        // Файл не заблокирован
                    }
                }
                catch (IOException)
                {
                    MessageBox.Show("Файл базы данных заблокирован другим процессом.\n" +
                                  "Закройте все программы, которые могут использовать этот файл,\n" +
                                  "и повторите попытку.",
                        "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Проверяем целостность базы данных
                using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;Busy Timeout=30000;"))
                {
                    connection.Open();

                    // Включаем WAL режим для уменьшения блокировок
                    using (var cmd = new SQLiteCommand("PRAGMA journal_mode=WAL;", connection))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Проверка целостности
                    using (var cmd = new SQLiteCommand("PRAGMA integrity_check;", connection))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result.ToString() != "ok")
                        {
                            MessageBox.Show($"База данных повреждена: {result}\n\nРекомендуется восстановить базу из резервной копии.",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки базы данных: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}