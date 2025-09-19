using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupForAccountingHead;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Cost;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupForAccountingHead;

public class GetAllCostCenterGroupForAccountingHeadService: IGetAllCostCenterGroupForAccountingHeadService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllCostCenterGroupForAccountingHeadService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public List<ResultGetAllCostCenterGroupForAccountingHeadDto> getAllChild(List<ResultGetAllCostCenterGroupForAccountingHeadDto> lstCostCenter
        , Guid currentCostCenterId, int Level)
    {
        List<ResultGetAllCostCenterGroupForAccountingHeadDto> lstCurrentCostCenter =
            _context.CostCenters.Where(x => x.ParentId == currentCostCenterId).Select(item => new ResultGetAllCostCenterGroupForAccountingHeadDto
            {
                CostCenterId = item.ID,
                CostCenterParentId = Level == 1 ? null : item.ParentId,
                CostCenterName = item.Name,
            }).ToList();

        foreach (var item in lstCurrentCostCenter)
        {
            clsCostCenter costCenter = _context.CostCenters.Where(x => x.ParentId == item.CostCenterId).FirstOrDefault();
            if (costCenter != null)
            {
                lstCostCenter.Add(item);
                getAllChild(lstCostCenter, item.CostCenterId, ++Level);
            }
        }
        return lstCostCenter;
    }

    public ResultDto<List<ResultGetAllCostCenterGroupForAccountingHeadDto>> 
        GetAllCostCenterGroupForAccountingHead(RequestGetAllCostCenterGroupForAccountingHeadDto request)
    {
        try
        {
            List<ResultGetAllCostCenterGroupForAccountingHeadDto> result = _context.CostCenters
                .Where(a => a.ID == request.CostCenterId)
                .Select(z =>
                    new ResultGetAllCostCenterGroupForAccountingHeadDto()
                    {
                        CostCenterName = z.Name,
                        CostCenterId = z.ID,
                        CostCenterParentId = z.ParentId,
                    }).ToList();

            List<ResultGetAllCostCenterGroupForAccountingHeadDto> lstCostCenter = new List<ResultGetAllCostCenterGroupForAccountingHeadDto>();
            foreach (var item in result)
            {
                getAllChild(lstCostCenter, item.CostCenterId,1);
            }

            return new ResultDto<List<ResultGetAllCostCenterGroupForAccountingHeadDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = lstCostCenter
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
            return new ResultDto<List<ResultGetAllCostCenterGroupForAccountingHeadDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllCostCenterGroupForAccountingHeadDto>()
            };
        }
    }
}