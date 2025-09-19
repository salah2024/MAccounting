using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupSelectedForAccountingHead;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupSelectedForAccountingHead;



public class GetAllCostCenterGroupSelectedForAccountingHeadService: IGetAllCostCenterGroupSelectedForAccountingHeadService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllCostCenterGroupSelectedForAccountingHeadService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllCostCenterGroupSelectedForAccountingHeadDto>> GetAllCostCenterGroupSelectedForAccountingHead(
        RequestGetAllCostCenterGroupSelectedForAccountingHeadDto request)
    {
        try
        {
            List<ResultGetAllCostCenterGroupSelectedForAccountingHeadDto> result = _context.AccountingHeadCostCenterSelectedCostCenterGroups
                .Where(a => a.AccountingHeadCostCenter.AccountingHeadId == request.AccountingHeadId && a.AccountingHeadCostCenter.CostCenterId==request.CostCenterId)
                .Select(z =>
                    new ResultGetAllCostCenterGroupSelectedForAccountingHeadDto()
                    {
                        CostCenterName = z.AccountingHeadCostCenter.CostCenter.Name,
                        CostCenterId = z.CostCenterId,
                    }).ToList();

            return new ResultDto<List<ResultGetAllCostCenterGroupSelectedForAccountingHeadDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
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
            return new ResultDto<List<ResultGetAllCostCenterGroupSelectedForAccountingHeadDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllCostCenterGroupSelectedForAccountingHeadDto>()
            };
        }
    }
}