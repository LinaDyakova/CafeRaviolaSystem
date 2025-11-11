using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeRaviolaSystem
{
    public static class DatabaseHelper
    {
        private static string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=Cafe_Raviola;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка выполнения запроса: " + ex.Message);
                }
            }
            return dt;
        }

        public static int ExecuteNonQuery(string query)
        {
            int result = -1;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        result = cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка выполнения команды: " + ex.Message);
                }
            }
            return result;
        }

        public static object ExecuteScalar(string query, SqlParameter[] parameters)
        {
            object result = null;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            // Создаем копии параметров вместо повторного использования
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.Add(new SqlParameter(param.ParameterName, param.Value));
                            }
                        }
                        result = cmd.ExecuteScalar();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка выполнения скалярного запроса: " + ex.Message);
                }
            }
            return result;
        }

        public static DataTable ExecuteParameterizedQuery(string query, SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            // Создаем копии параметров вместо повторного использования
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.Add(new SqlParameter(param.ParameterName, param.Value));
                            }
                        }
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка параметризованного запроса: " + ex.Message);
                }
            }
            return dt;
        }

        public static int ExecuteParameterizedNonQuery(string query, SqlParameter[] parameters)
        {
            int result = -1;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            // Создаем копии параметров вместо повторного использования
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.Add(new SqlParameter(param.ParameterName, param.Value));
                            }
                        }
                        result = cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка выполнения команды: " + ex.Message);
                }
            }
            return result;
        }
    }
}