using System.Data;
using System.Data.SqlClient;

namespace EndPoint.Accounting.GetConnectionString;

public static class clsGetConnectionString
{
    public static string GetCurrentConnectionString(string conn)
    {
        SqlConnection sqlConnection = new SqlConnection();
        sqlConnection.ConnectionString = conn;
        sqlConnection.Open();
        DataTable DT = new DataTable();
        string sqlQuery1 = " select * from tblCon ";
        SqlCommand sqlCommand = new SqlCommand(sqlQuery1, sqlConnection);
        sqlCommand.CommandType = System.Data.CommandType.Text;
        SqlDataAdapter sqlDA = new SqlDataAdapter(sqlQuery1, sqlConnection);
        sqlDA.SelectCommand.CommandType = CommandType.Text;
        sqlDA.Fill(DT);
        string strConn = "";
        strConn = DT.Rows[0]["Connection"].ToString();
        return strConn;
    }
}