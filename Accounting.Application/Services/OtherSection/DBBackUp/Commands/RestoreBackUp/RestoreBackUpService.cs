using Accounting.Application.Interface.OtherSection.DBBackUp.Commands.RestoreBackUp;
using Accounting.Common.Dto;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Accounting.Application.Services.OtherSection.DBBackUp.Commands.RestoreBackUp;

public class RestoreBackUpService: IRestoreBackUpService
{
    private IConfiguration Configuration;
    public RestoreBackUpService(IConfiguration _Configuration)
    {
        Configuration = _Configuration;
    }
    public ResultDto RestoreBackUp(RequestRestoreBackUpDto request)
    {
        try
        {
            string _connectionString = this.Configuration.GetConnectionString("DefaultConnection");

            SqlConnection sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = _connectionString;
            sqlConnection.Open();

            string sqlQuery1 = " USE master; DROP DATABASE Acc5; ";
            SqlCommand sqlCommand = new SqlCommand(sqlQuery1, sqlConnection);
            int iRows = sqlCommand.ExecuteNonQuery();

            string sqlQuery = "RESTORE DATABASE Acc5 FROM DISK ='" + request.BackupName + "'" +
                              "WITH MOVE 'Acc3' TO 'e:\\Acc5.mdf', MOVE 'Acc3_log' TO 'e:\\Acc5_log.ldf'";

            sqlCommand = new SqlCommand(sqlQuery, sqlConnection);
            sqlCommand.CommandType = CommandType.Text;
            iRows = sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();

            string _connectionString1 = "Data Source=DESKTOP-6TRGC0H;Initial Catalog=DBConnection;user id=sa;password=123456;";
            SqlConnection sqlConnection1 = new SqlConnection();
            sqlConnection1.ConnectionString = _connectionString1;
            sqlConnection1.Open();
            string sqlQuery2 = " update tblCon SET [Connection] = 'Data Source=DESKTOP-6TRGC0H;Initial Catalog=Acc5;user id=sa;password=123456;'";
            SqlCommand sqlCommand2 = new SqlCommand(sqlQuery2, sqlConnection1);
            int iRows1 = sqlCommand2.ExecuteNonQuery();

            return new ResultDto
            {
                IsSuccess = true,
                Message = "Restore backup is success",
            };
        }
        catch (Exception ex)
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = "error when restoring",
            };
        }
    }
}