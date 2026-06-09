using MySql.Data.MySqlClient;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DataFusionConsole
{
    public class Database
    {
        public string TipoBD { get; set; }
        public string ConnectionString { get; set; }

        // =========================
        // 🔎 OBTENER DATOS
        // =========================
        public List<DataItem> ObtenerDatos(string query)
        {
            if (string.IsNullOrEmpty(ConnectionString))
                throw new Exception("ConnectionString no está definido");

            if (string.IsNullOrEmpty(TipoBD))
                throw new Exception("TipoBD no está definido");

            if (string.IsNullOrWhiteSpace(query))
                throw new Exception("La consulta está vacía");

            string tipo = TipoBD.ToLower();

            if (tipo == "sqlserver") return LeerSQLServer(query);
            if (tipo == "mariadb" || tipo == "mysql") return LeerMariaDB(query);
            if (tipo == "postgresql") return LeerPostgreSQL(query);

            return new List<DataItem>();
        }

        // =========================
        // 💾 INSERTAR DATOS
        // =========================
        public void InsertarDatos(List<DataItem> lista)
        {
            if (lista == null || lista.Count == 0)
                return;

            // 🔥 columnas SIN LINQ
            var columnas = new List<string>();
            foreach (var key in lista[0].Campos.Keys)
                columnas.Add(key.Trim());

            // =========================
            // 🔵 SQL SERVER
            // =========================
            if (TipoBD.ToLower() == "sqlserver")
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    new SqlCommand("DROP TABLE IF EXISTS registros", conn).ExecuteNonQuery();

                    string columnasSQL = "";
                    for (int i = 0; i < columnas.Count; i++)
                    {
                        columnasSQL += $"[{columnas[i]}] NVARCHAR(MAX)";
                        if (i < columnas.Count - 1) columnasSQL += ", ";
                    }

                    new SqlCommand($"CREATE TABLE registros ({columnasSQL})", conn).ExecuteNonQuery();

                    DataTable dt = new DataTable();

                    foreach (var col in columnas)
                        dt.Columns.Add(col, typeof(string));

                    foreach (var item in lista)
                    {
                        var row = dt.NewRow();
                        foreach (var col in columnas)
                            row[col] = item.Campos.ContainsKey(col) ? item.Campos[col] ?? "" : "";
                        dt.Rows.Add(row);
                    }

                    Console.WriteLine($"Filas a insertar: {dt.Rows.Count}");

                    using (SqlBulkCopy bulk = new SqlBulkCopy(conn))
                    {
                        bulk.DestinationTableName = "registros";

                        foreach (DataColumn col in dt.Columns)
                            bulk.ColumnMappings.Add(col.ColumnName, col.ColumnName);

                        bulk.WriteToServer(dt);
                    }

                    Console.WriteLine("✔ Migración SQL Server completada");
                }
            }

            // =========================
            // 🟡 MYSQL / MARIADB
            // =========================
            else if (TipoBD.ToLower() == "mariadb" || TipoBD.ToLower() == "mysql")
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    new MySqlCommand("DROP TABLE IF EXISTS registros", conn).ExecuteNonQuery();

                    string columnasSQL = "";
                    for (int i = 0; i < columnas.Count; i++)
                    {
                        columnasSQL += $"`{columnas[i]}` TEXT";
                        if (i < columnas.Count - 1) columnasSQL += ", ";
                    }

                    new MySqlCommand($"CREATE TABLE registros ({columnasSQL})", conn).ExecuteNonQuery();

                    int batchSize = 500;
                    int total = lista.Count;

                    Console.WriteLine($"Filas a insertar: {total}");

                    for (int i = 0; i < total; i += batchSize)
                    {
                        var valuesList = new List<string>();

                        for (int j = i; j < i + batchSize && j < total; j++)
                        {
                            var item = lista[j];
                            string fila = "(";

                            for (int k = 0; k < columnas.Count; k++)
                            {
                                string val = item.Campos.ContainsKey(columnas[k]) ? item.Campos[columnas[k]] ?? "" : "";
                                val = val.Replace("'", "''");

                                fila += $"'{val}'";
                                if (k < columnas.Count - 1) fila += ",";
                            }

                            fila += ")";
                            valuesList.Add(fila);
                        }

                        string colNombres = "";
                        for (int c = 0; c < columnas.Count; c++)
                        {
                            colNombres += $"`{columnas[c]}`";
                            if (c < columnas.Count - 1) colNombres += ", ";
                        }

                        string sql = $"INSERT INTO registros ({colNombres}) VALUES {string.Join(",", valuesList)}";
                        new MySqlCommand(sql, conn).ExecuteNonQuery();
                    }

                    Console.WriteLine("✔ Migración MariaDB/MySQL completada");
                }
            }

            // =========================
            // 🟩 POSTGRESQL
            // =========================
            else if (TipoBD.ToLower() == "postgresql")
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
                {
                    conn.Open();

                    new NpgsqlCommand("DROP TABLE IF EXISTS registros", conn).ExecuteNonQuery();

                    string columnasSQL = "";
                    for (int i = 0; i < columnas.Count; i++)
                    {
                        columnasSQL += $"\"{columnas[i]}\" TEXT";
                        if (i < columnas.Count - 1) columnasSQL += ", ";
                    }

                    new NpgsqlCommand($"CREATE TABLE registros ({columnasSQL})", conn).ExecuteNonQuery();

                    int batchSize = 500;
                    int total = lista.Count;

                    Console.WriteLine($"Filas a insertar: {total}");

                    using (var tran = conn.BeginTransaction())
                    {
                        for (int i = 0; i < total; i += batchSize)
                        {
                            var valuesList = new List<string>();

                            for (int j = i; j < i + batchSize && j < total; j++)
                            {
                                var item = lista[j];
                                string fila = "(";

                                for (int k = 0; k < columnas.Count; k++)
                                {
                                    string val = item.Campos.ContainsKey(columnas[k]) ? item.Campos[columnas[k]] ?? "" : "";
                                    val = val.Replace("'", "''");

                                    fila += $"'{val}'";
                                    if (k < columnas.Count - 1) fila += ",";
                                }

                                fila += ")";
                                valuesList.Add(fila);
                            }

                            string cols = "";
                            for (int c = 0; c < columnas.Count; c++)
                            {
                                cols += $"\"{columnas[c]}\"";
                                if (c < columnas.Count - 1) cols += ", ";
                            }

                            string sql = $"INSERT INTO registros ({cols}) VALUES {string.Join(",", valuesList)}";

                            new NpgsqlCommand(sql, conn) { Transaction = tran }.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }

                    Console.WriteLine("✔ Migración PostgreSQL completada");
                }
            }
        }

        // =========================
        // 🔵 LECTURA BD
        // =========================
        private List<DataItem> LeerSQLServer(string query)
        {
            var lista = new List<DataItem>();

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new DataItem();
                        for (int i = 0; i < reader.FieldCount; i++)
                            item.Campos[reader.GetName(i)] = reader[i]?.ToString();
                        lista.Add(item);
                    }
                }
            }

            return lista;
        }

        private List<DataItem> LeerMariaDB(string query)
        {
            var lista = new List<DataItem>();

            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new DataItem();
                        for (int i = 0; i < reader.FieldCount; i++)
                            item.Campos[reader.GetName(i)] = reader[i]?.ToString();
                        lista.Add(item);
                    }
                }
            }

            return lista;
        }

        private List<DataItem> LeerPostgreSQL(string query)
        {
            var lista = new List<DataItem>();

            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new DataItem();
                        for (int i = 0; i < reader.FieldCount; i++)
                            item.Campos[reader.GetName(i)] = reader[i]?.ToString();
                        lista.Add(item);
                    }
                }
            }

            return lista;
        }
    }
}