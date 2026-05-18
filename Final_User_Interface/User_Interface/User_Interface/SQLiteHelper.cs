using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace User_Interface
{
    public class SQLiteHelper
    {
        private string dbPath;
        private string connectionString;
        public bool IsNewDatabase { get; private set; }
        public SQLiteHelper(string dbPath)
        {
            this.dbPath = dbPath;
            this.connectionString = $@"Data Source=""{dbPath}"";Version=3;";

            // Nếu chưa có DB thì tự động tạo
            if (!File.Exists(dbPath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(dbPath));
                SQLiteConnection.CreateFile(dbPath);
                CreateTables();
                Console.WriteLine("Database: Database created successfully!");
                IsNewDatabase = true;
            }
            else
            {
                Console.WriteLine("Database: Database was available");
                IsNewDatabase = false;
            }
        }

        private void CreateTables()
        {
            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = @"
                    CREATE TABLE IF NOT EXISTS WaterData (
                        Time	TEXT NOT NULL,
	                    pH	REAL NOT NULL,
	                    TDS	INTEGER NOT NULL,
	                    Temp	REAL NOT NULL,
	                    WQ	INTEGER NOT NULL,
                        PRIMARY KEY(Time)
                    );";
                    using (var cmd = new SQLiteCommand(query, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] InsertRowToSQLite failed: {ex.Message}");
            }

        }

        public DataTable GetData(string tableName)
        {
            try
            {
                DataTable dt = new DataTable();
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = $"SELECT * FROM {tableName} ";
                    //string query = $"SELECT * FROM {tableName} ORDER BY ASC";
                    using (var cmd = new SQLiteCommand(query, con))
                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
                return dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] InsertRowToSQLite failed: {ex.Message}");
                return null;
            }
        }

        public void InsertRowToSQLite(SheetRow row)
        {
            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = @"INSERT INTO WaterData (Time, Temp, pH, TDS, WQ)
                             VALUES (@Time, @Temp, @pH, @TDS, @WQ)";
                    using (var cmd = new SQLiteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Time", row.Time);
                        cmd.Parameters.AddWithValue("@Temp", row.Temp);
                        cmd.Parameters.AddWithValue("@pH", row.pH);
                        cmd.Parameters.AddWithValue("@TDS", row.TDS);
                        cmd.Parameters.AddWithValue("@WQ", row.Water_quality);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] InsertRowToSQLite failed: {ex.Message}");
            }
        }

        public void InsertRowsToSQLite(List<SheetRow> rows)
        {
            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    using (var tran = con.BeginTransaction())
                    {
                        foreach (var row in rows)
                        {
                            string query = @"INSERT INTO WaterData (Time, Temp, pH, TDS, WQ)
                                     VALUES (@Time, @Temp, @pH, @TDS, @WQ)";
                            using (var cmd = new SQLiteCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@Time", row.Time);
                                cmd.Parameters.AddWithValue("@Temp", row.Temp);
                                cmd.Parameters.AddWithValue("@pH", row.pH);
                                cmd.Parameters.AddWithValue("@TDS", row.TDS);
                                cmd.Parameters.AddWithValue("@WQ", row.Water_quality);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        tran.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] InsertRowsToSQLite failed: {ex.Message}");
            }
        }

        public void UpdateRowToSQLite(SheetRow row)
        {
            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                UPDATE WaterData 
                SET Temp = @Temp, pH = @pH, TDS = @TDS, WQ = @WQ
                WHERE Time = @Time";

                    using (var cmd = new SQLiteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Temp", row.Temp);
                        cmd.Parameters.AddWithValue("@pH", row.pH);
                        cmd.Parameters.AddWithValue("@TDS", row.TDS);
                        cmd.Parameters.AddWithValue("@WQ", row.Water_quality);
                        cmd.Parameters.AddWithValue("@Time", row.Time);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            string insertQuery = @"
                        INSERT INTO WaterData (Time, Temp, pH, TDS, WQ)
                        VALUES (@Time, @Temp, @pH, @TDS, @WQ)";
                            using (var insertCmd = new SQLiteCommand(insertQuery, con))
                            {
                                insertCmd.Parameters.AddWithValue("@Time", row.Time);
                                insertCmd.Parameters.AddWithValue("@Temp", row.Temp);
                                insertCmd.Parameters.AddWithValue("@pH", row.pH);
                                insertCmd.Parameters.AddWithValue("@TDS", row.TDS);
                                insertCmd.Parameters.AddWithValue("@WQ", row.Water_quality);
                                insertCmd.ExecuteNonQuery();
                            }
                            Console.WriteLine($"[INFO] Inserted new record for {row.Time}");
                        }
                        else
                        {
                            Console.WriteLine($"[INFO] Updated record for {row.Time}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateRowToSQLite failed: {ex.Message}");
            }
        }

    }
}
