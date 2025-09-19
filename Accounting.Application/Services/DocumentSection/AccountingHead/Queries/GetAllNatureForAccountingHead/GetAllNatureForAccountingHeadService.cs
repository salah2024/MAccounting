using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllNatureForAccountingHead;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using System.Reflection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllNatureForAccountingHead;

public class GetAllNatureForAccountingHeadService: IGetAllNatureForAccountingHeadService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllNatureForAccountingHeadService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllNatureForAccountingHeadDto>> GetAllNatureForAccountingHead()
    {
        try
        {

            List<ResultGetAllNatureForAccountingHeadDto> result =
                _context.BaseInfos.Include(b => b.BaseInfoType).Where(s => s.BaseInfoType.Name == "Nature")
                    .Select(x => new ResultGetAllNatureForAccountingHeadDto()
                    {
                        NatureId = x.ID,
                        Name = x.Name,
                        Order = x.Order
                    }).OrderBy(x => x.Order).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllNatureForAccountingHeadDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = result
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
            return new ResultDto<List<ResultGetAllNatureForAccountingHeadDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllNatureForAccountingHeadDto>()
            };
        }
    }
}