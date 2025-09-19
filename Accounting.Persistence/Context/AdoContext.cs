using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Accounting.Persistence.Context;

public class AdoContext : IAdoContext
{
    private readonly string _connectionString;
    public AdoContext(IConfiguration configuration)
    {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
    public void ExecuteNonQuery(string query)
    {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    
                }
            }
        }

    public DataTable ExecuteQuery(string query)
    {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                DataTable dataTable = new DataTable();
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter dataAdapter = new SqlDataAdapter(command))
                        {
                            dataAdapter.Fill(dataTable);
                        }
                    }
                }
                catch (Exception ex)
                {
                    
                }
                return dataTable;
            }
        }

    public SqlDataReader ExecuteReader(string query)
    {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader()) 
                        {
                            return reader;
                        }
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
}