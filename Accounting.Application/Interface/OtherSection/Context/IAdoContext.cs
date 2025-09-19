using Microsoft.Data.SqlClient;
using System.Data;

namespace Accounting.Application.Interface.OtherSection.Context;

public interface IAdoContext
{
    DataTable ExecuteQuery(string query);
    void ExecuteNonQuery(string query);
    SqlDataReader ExecuteReader(string query);
}