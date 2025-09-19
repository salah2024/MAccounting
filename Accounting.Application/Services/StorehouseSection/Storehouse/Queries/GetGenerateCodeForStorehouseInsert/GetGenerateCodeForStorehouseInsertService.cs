using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetGenerateCodeForStorehouseInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetGenerateCodeForStorehouseInsert;

public class GetGenerateCodeForStorehouseInsertService: IGetGenerateCodeForStorehouseInsertService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetGenerateCodeForStorehouseInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetGenerateCodeForStorehouseInsertDto> GetGenerateCodeForStorehouseInsert()
    {
        try
        {
            string Code = "";
            var getLastCode = _context.Storehouses.OrderByDescending(x => x.Code)
                .Select(
                    x => new ResultGetGenerateCodeForStorehouseInsertDto()
                    {
                        Code = x.Code,
                    }).FirstOrDefault();

            if (getLastCode != null)
            {
                int intLengthCode = getLastCode.Code.Length;
                string strZero = "";
                for (int i = 0; i < intLengthCode; i++)
                {
                    strZero += "0";
                }
                Code = (long.Parse(getLastCode.Code) + 1).ToString(strZero);
            }
            else
                Code = "01";

            string strMessage = "The code was sent successfully";
            return new ResultDto<ResultGetGenerateCodeForStorehouseInsertDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultGetGenerateCodeForStorehouseInsertDto()
                {
                    Code = Code
                }
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while creating code";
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
            return new ResultDto<ResultGetGenerateCodeForStorehouseInsertDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetGenerateCodeForStorehouseInsertDto()
            };
        }
    }
}