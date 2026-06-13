using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class DatabaseHelper
    {
        private readonly string connectionString = "Server=DESKTOP-V9UAEGU;Database=Factura;Trusted_Connection=True;Encrypt=False";

        public bool ExecuteInsert(string query, SqlParameter[] parameters = null)
        {
            return ExecuteNonQuery(query, parameters);
        }

        public bool ExecuteUpdate(string query, SqlParameter[] parameters = null)
        {
            return ExecuteNonQuery(query, parameters);
        }

        public bool ExecuteDelete(string query, SqlParameter[] parameters = null)
        {
            return ExecuteNonQuery(query, parameters);
        }

        private SqlConnection? GetConnection()
        {
            try
            {
                var connection = new SqlConnection(connectionString);
                connection.Open();
                Console.WriteLine("Connection successful!");
                return connection;

            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }

        private bool ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    if (connection == null)
                    {
                        Console.WriteLine("Failed to establish a database connection.");
                        return false;
                    }

                    using (var command = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                            int rowsAffected = command.ExecuteNonQuery();
                            Console.WriteLine($"{rowsAffected} row(s) inserted.");
                            return rowsAffected > 0;
                        }

                        return false;
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        public SqlDataReader ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                var connection = GetConnection();
                if (connection == null)
                {
                    Console.WriteLine("Failed to establish a database connection.");
                    return null;
                }

                var command = new SqlCommand(query, connection);
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }
                
                return command.ExecuteReader(CommandBehavior.CloseConnection);
            
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }
    }
}