using System;
using System.Data;
using System.Data.SQLite;
using System.Threading;

namespace LombardApp
{
    public static class DbHelper
    {
        // Критически важная строка подключения с правильными параметрами
        private static string _connectionString = "Data Source=lombard.db;Version=3;Busy Timeout=60000;Journal Mode=WAL;Synchronous=NORMAL;Pooling=False;";

        // Глобальная блокировка для синхронизации доступа к БД
        private static readonly object _globalLock = new object();

        // Счетчик активных соединений для отладки
        private static int _activeConnections = 0;

        public static string ConnectionString
        {
            get { return _connectionString; }
        }

        /// <summary>
        /// Выполняет действие в транзакции с гарантированной блокировкой
        /// </summary>
        public static T ExecuteInTransaction<T>(Func<SQLiteConnection, SQLiteTransaction, T> action, int maxRetries = 3)
        {
            int retryCount = 0;

            while (retryCount < maxRetries)
            {
                try
                {
                    lock (_globalLock)
                    {
                        Interlocked.Increment(ref _activeConnections);

                        using (var connection = new SQLiteConnection(_connectionString))
                        {
                            connection.Open();

                            // Настраиваем WAL режим
                            using (var cmd = new SQLiteCommand("PRAGMA journal_mode=WAL;", connection))
                            {
                                cmd.ExecuteNonQuery();
                            }

                            using (var transaction = connection.BeginTransaction())
                            {
                                try
                                {
                                    T result = action(connection, transaction);
                                    transaction.Commit();
                                    return result;
                                }
                                catch
                                {
                                    transaction.Rollback();
                                    throw;
                                }
                                finally
                                {
                                    if (connection.State != ConnectionState.Closed)
                                    {
                                        connection.Close();
                                    }
                                    Interlocked.Decrement(ref _activeConnections);
                                }
                            }
                        }
                    }
                }
                catch (SQLiteException ex) when (ex.ErrorCode == 5 || ex.ErrorCode == 6) // SQLITE_BUSY or SQLITE_LOCKED
                {
                    retryCount++;
                    if (retryCount >= maxRetries)
                        throw new Exception($"База данных заблокирована после {maxRetries} попыток. Пожалуйста, повторите позже.", ex);

                    // Экспоненциальная задержка перед повтором
                    Thread.Sleep(100 * (int)Math.Pow(2, retryCount));
                }
                catch (Exception)
                {
                    Interlocked.Decrement(ref _activeConnections);
                    throw;
                }
            }

            throw new Exception("Не удалось выполнить операцию с базой данных");
        }

        public static void ExecuteInTransaction(Action<SQLiteConnection, SQLiteTransaction> action, int maxRetries = 3)
        {
            ExecuteInTransaction<int>((conn, trans) =>
            {
                action(conn, trans);
                return 0;
            }, maxRetries);
        }

        /// <summary>
        /// Для операций чтения без транзакции
        /// </summary>
        public static DataTable GetDataTable(string query, Action<SQLiteCommand> parameterize = null, int maxRetries = 3)
        {
            int retryCount = 0;

            while (retryCount < maxRetries)
            {
                try
                {
                    lock (_globalLock)
                    {
                        Interlocked.Increment(ref _activeConnections);

                        var dt = new DataTable();

                        using (var connection = new SQLiteConnection(_connectionString))
                        {
                            connection.Open();

                            using (var command = new SQLiteCommand(query, connection))
                            {
                                parameterize?.Invoke(command);
                                using (var adapter = new SQLiteDataAdapter(command))
                                {
                                    adapter.Fill(dt);
                                }
                            }

                            connection.Close();
                        }

                        Interlocked.Decrement(ref _activeConnections);
                        return dt;
                    }
                }
                catch (SQLiteException ex) when (ex.ErrorCode == 5 || ex.ErrorCode == 6)
                {
                    retryCount++;
                    if (retryCount >= maxRetries)
                        throw new Exception($"База данных заблокирована после {maxRetries} попыток", ex);

                    Thread.Sleep(100 * (int)Math.Pow(2, retryCount));
                }
                catch (Exception)
                {
                    Interlocked.Decrement(ref _activeConnections);
                    throw;
                }
            }

            throw new Exception("Не удалось выполнить операцию с базой данных");
        }

        public static object ExecuteScalar(string query, Action<SQLiteCommand> parameterize = null, int maxRetries = 3)
        {
            int retryCount = 0;

            while (retryCount < maxRetries)
            {
                try
                {
                    lock (_globalLock)
                    {
                        Interlocked.Increment(ref _activeConnections);

                        using (var connection = new SQLiteConnection(_connectionString))
                        {
                            connection.Open();

                            using (var command = new SQLiteCommand(query, connection))
                            {
                                parameterize?.Invoke(command);
                                var result = command.ExecuteScalar();
                                connection.Close();
                                return result;
                            }
                        }
                    }
                }
                catch (SQLiteException ex) when (ex.ErrorCode == 5 || ex.ErrorCode == 6)
                {
                    retryCount++;
                    if (retryCount >= maxRetries)
                        throw new Exception($"База данных заблокирована после {maxRetries} попыток", ex);

                    Thread.Sleep(100 * (int)Math.Pow(2, retryCount));
                }
                catch (Exception)
                {
                    Interlocked.Decrement(ref _activeConnections);
                    throw;
                }
            }

            throw new Exception("Не удалось выполнить операцию с базой данных");
        }

        public static int ExecuteNonQuery(string query, Action<SQLiteCommand> parameterize = null, int maxRetries = 3)
        {
            int retryCount = 0;

            while (retryCount < maxRetries)
            {
                try
                {
                    lock (_globalLock)
                    {
                        Interlocked.Increment(ref _activeConnections);

                        using (var connection = new SQLiteConnection(_connectionString))
                        {
                            connection.Open();

                            using (var transaction = connection.BeginTransaction())
                            {
                                try
                                {
                                    using (var command = new SQLiteCommand(query, connection, transaction))
                                    {
                                        parameterize?.Invoke(command);
                                        int result = command.ExecuteNonQuery();
                                        transaction.Commit();
                                        return result;
                                    }
                                }
                                catch
                                {
                                    transaction.Rollback();
                                    throw;
                                }
                                finally
                                {
                                    connection.Close();
                                }
                            }
                        }
                    }
                }
                catch (SQLiteException ex) when (ex.ErrorCode == 5 || ex.ErrorCode == 6)
                {
                    retryCount++;
                    if (retryCount >= maxRetries)
                        throw new Exception($"База данных заблокирована после {maxRetries} попыток", ex);

                    Thread.Sleep(100 * (int)Math.Pow(2, retryCount));
                }
                catch (Exception)
                {
                    Interlocked.Decrement(ref _activeConnections);
                    throw;
                }
            }

            throw new Exception("Не удалось выполнить операцию с базой данных");
        }

        /// <summary>
        /// Принудительно закрывает все соединения (вызывать при закрытии формы)
        /// </summary>
        public static void ForceCleanup()
        {
            try
            {
                SQLiteConnection.ClearAllPools();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                Interlocked.Exchange(ref _activeConnections, 0);
            }
            catch { }
        }

        /// <summary>
        /// Получить количество активных соединений (для отладки)
        /// </summary>
        public static int GetActiveConnections()
        {
            return _activeConnections;
        }
    }
}