using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterSelectedForAccountingHead;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterSelectedForAccountingHead;



public class GetAllCostCenterSelectedForAccountingHeadService: IGetAllCostCenterSelectedForAccountingHeadService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllCostCenterSelectedForAccountingHeadService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllCostCenterSelectedForAccountingHeadDto>>
        GetAllCostCenterSelectedForAccountingHead(RequestGetAllCostCenterSelectedForAccountingHeadDto request)
    {
        try
        {
            List<ResultGetAllCostCenterSelectedForAccountingHeadDto> result = _context.AccountingHeadCostCenters
                .Where(a => a.AccountingHeadId == request.AccountingHeadId)
                .Select(z =>
                    new ResultGetAllCostCenterSelectedForAccountingHeadDto()
                    {
                        CostCenterId = z.CostCenterId,
                    }).ToList();

            return new ResultDto<List<ResultGetAllCostCenterSelectedForAccountingHeadDto>>()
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
            return new ResultDto<List<ResultGetAllCostCenterSelectedForAccountingHeadDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllCostCenterSelectedForAccountingHeadDto>()
            };
        }
    }
}