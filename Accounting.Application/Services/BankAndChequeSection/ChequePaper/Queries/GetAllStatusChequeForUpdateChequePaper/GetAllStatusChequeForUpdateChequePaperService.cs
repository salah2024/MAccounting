using Accounting.Application.Interface.BankAndChequeSection.ChequePaper.Queries.GetAllStatusChequeForUpdateChequePaper;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.ChequePaper.Queries.GetAllStatusChequeForUpdateChequePaper;



public class GetAllStatusChequeForUpdateChequePaperService: IGetAllStatusChequeForUpdateChequePaperService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllStatusChequeForUpdateChequePaperService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllStatusChequeForUpdateChequePaperDto>> GetAllStatusChequeForUpdateChequePaper()
    {
        try
        {
            var getAllStatus = _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(b => b.BaseInfoType.Name.ToLower() == "chequepaperstatus").Select(item =>
                    new ResultGetAllStatusChequeForUpdateChequePaperDto()
                    {
                        StatusId = item.ID,
                        StatusName = item.Name,
                        StatusDescription = item.Description
                    }).ToList();
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllStatusChequeForUpdateChequePaperDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = getAllStatus,
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while listing";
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
            return new ResultDto<List<ResultGetAllStatusChequeForUpdateChequePaperDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllStatusChequeForUpdateChequePaperDto>()
            };
        }
    }
}