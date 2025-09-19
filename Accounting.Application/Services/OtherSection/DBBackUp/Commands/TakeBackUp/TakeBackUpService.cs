using Accounting.Application.Interface.OtherSection.DBBackUp.Commands.TakeBackUp;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common;
using Accounting.Common.Dto;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Hosting;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.OtherSection.DBBackUp.Commands.TakeBackUp;

public class TakeBackUpService : ITakeBackUpService
{
    private IConfiguration _configuration;
    private readonly IDataBaseContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;
    public TakeBackUpService(IConfiguration configuration, IDataBaseContext context, IWebHostEnvironment webHostEnvironment)
    {
        _configuration = configuration;
        _context = context;
        _webHostEnvironment = webHostEnvironment;
    }
    public async Task<ResultDto> BackupDatabase()
    {
        var projectPath = _webHostEnvironment.ContentRootPath;
        var backUpFolderPath = Path.Combine(projectPath, ConstantKeys.DbBackUpFolderName);
        if (!Directory.Exists(backUpFolderPath))
        {
            Directory.CreateDirectory(backUpFolderPath);
        }
        string connectionString = this._configuration.GetConnectionString("DefaultConnection");
        var sqlConStrBuilder = new SqlConnectionStringBuilder(connectionString);
        var backupFileName = $@"{backUpFolderPath}\{SolarDate.CurrentDate.Replace('/', '-')}{SolarDate.CurrentTime.Replace(':', '-')}.bak";
        await using var connection = new SqlConnection(sqlConStrBuilder.ConnectionString);
        var query = $"BACKUP DATABASE [{sqlConStrBuilder.InitialCatalog}] TO DISK='{backupFileName}'";
        await using var command = new SqlCommand(query, connection);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
        InsertNewBackUpHistory insertNewBackUpHistory = new InsertNewBackUpHistory(_context);
        RequestNewBackUpHistoryDto request = new RequestNewBackUpHistoryDto
        {
            FileName = backupFileName,
            FilePath = backupFileName,
            Year = int.Parse(SolarDate.CurrentYear),
        };
        ResultDto result = insertNewBackUpHistory.insertNewBackUpHistory(request);
        if (result.IsSuccess)
        {
            return new ResultDto
            {
                IsSuccess = true,
                Message = $"insert was done correctly file name is: {backupFileName}"
            };
        }
        else
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = "An error occurred while inserting"
            };
        }

    }
}