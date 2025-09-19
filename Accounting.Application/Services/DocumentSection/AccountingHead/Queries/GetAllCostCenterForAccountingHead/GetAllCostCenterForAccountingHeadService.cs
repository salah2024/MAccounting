using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterForAccountingHead;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterForAccountingHead;

public class GetAllCostCenterForAccountingHeadService: IGetAllCostCenterForAccountingHeadService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllCostCenterForAccountingHeadService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllCostCenterForAccountingHeadDto>> GetAllCostCenterForAccountingHead()
    {
        try
        {
            List<ResultGetAllCostCenterForAccountingHeadDto> result = _context.CostCenters.Where(x=>x.ParentId==null).Select(
                x => new ResultGetAllCostCenterForAccountingHeadDto()
                {
                    CostCenterId = x.ID,
                    CostCenterName = x.Name
                }).ToList();

            return new ResultDto<List<ResultGetAllCostCenterForAccountingHeadDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",//لیست بدرستی برگشت داده شد
                Data = result,
                ListCount = result.Count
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
            return new ResultDto<List<ResultGetAllCostCenterForAccountingHeadDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllCostCenterForAccountingHeadDto>()
            };
        }
    }

}