using System;
using System.Data.SQLite;
using System.Runtime.InteropServices;

namespace LombardApp
{
    public static class SQLiteConfig
    {
        public static void Initialize()
        {
            try
            {
                // Для версии 1.0.119 эти методы не поддерживаются
                // Просто устанавливаем таймаут через строку подключения

                // Очищаем пулы соединений
                SQLiteConnection.ClearAllPools();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SQLite init error: {ex.Message}");
            }
        }
    }
}