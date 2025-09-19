using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Reflection;

namespace Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;

public class GetAllWithObjectNameService : IGetAllWithObjectNameService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllWithObjectNameService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<Dictionary<string, object>> GetAllWithObjectName(RequestGetAllWithObjectNameDto request)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var GetAllWithObjectName =
                _context.FieldsForFilters.Where(x=>x.ObjectName==request.ObjectName)
                    .Select(x=>new ResultGetAllWithObjectNameDto {
                        FieldsName=x.FieldsName
                    }).FirstOrDefault();

            if (GetAllWithObjectName != null)
            {
                DataTable table = new DataTable(request.ObjectName);

                table.Columns.Add(request.ObjectName);


                string[] split = GetAllWithObjectName.FieldsName.Split(",");
                for (int i = 0; i < split.Length; i++)
                {
                    DataRow row = table.NewRow();
                    row[0] = split[i];
                    table.Rows.Add(row);
                }
                table.Dispose();
                Dictionary<string, object> str = TableToJsonDto.DataTableToJSONWithJavaScriptSerializer(table);

                string strMessage = "The info found";
                Guid UserId = new Guid();
                LoggPropertyDto loggProperty = new LoggPropertyDto
                {
                    Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                    Message = strMessage,
                    Logger = UserId.ToString(),
                    logLevel = LogLevel.Information,
                    ApplicationName = "Information"
                };
                loggedSave.LoggedSaveMethod(loggProperty);

                return new ResultDto<Dictionary<string, object>>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = str
                };
            }
            else
            {
                string strMessage = "The infoes was not found";
                Guid UserId = new Guid();
                LoggPropertyDto loggProperty = new LoggPropertyDto
                {
                    Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                    Message = strMessage,
                    Logger = UserId.ToString(),
                    logLevel = LogLevel.Warning,
                    ApplicationName = "Warning"
                };
                loggedSave.LoggedSaveMethod(loggProperty);

                return new ResultDto<Dictionary<string, object>>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new Dictionary<string, object>()
                };
            }
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while Get record info";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<Dictionary<string, object>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new Dictionary<string, object>()
            };
        }

    }
}