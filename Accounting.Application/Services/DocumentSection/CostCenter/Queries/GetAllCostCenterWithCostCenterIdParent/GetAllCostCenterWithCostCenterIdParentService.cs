using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetAllCostCenterWithCostCenterIdParent;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetAllCostCenterWithCostCenterIdForDocumentDetails;



public class GetAllCostCenterWithCostCenterIdParentService: IGetAllCostCenterWithCostCenterIdParentService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllCostCenterWithCostCenterIdParentService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public List<ResultGetAllCostCenterWithCostCenterIdParentDto> getAllChild(List<ResultGetAllCostCenterWithCostCenterIdParentDto> lstCostCenter
        , Guid CostCenterId, Guid CostCenterMainParentId,int Level)
    {
        List<ResultGetAllCostCenterWithCostCenterIdParentDto> currentCostCenter = _context.CostCenters.Where(x => x.ParentId == CostCenterId).Select(item => new ResultGetAllCostCenterWithCostCenterIdParentDto
        {
            Code = item.Code,
            Description = item.Description,
            Id = item.ID,
            Name = item.Name,
            ParentId = Level == 1 ? null : item.ParentId,
            CostCenterMainParentId = CostCenterMainParentId
        }).ToList();

        //if (currentCostCenter != null)
        //{
        foreach (ResultGetAllCostCenterWithCostCenterIdParentDto item in currentCostCenter)
        {
            bool IsHasChild = _context.CostCenters.Any(x => x.ParentId == item.Id);
            if (IsHasChild)
                item.IsNode = false;
            else
                item.IsNode = true;
            lstCostCenter.Add(item);
            getAllChild(lstCostCenter, item.Id, CostCenterMainParentId,++Level);
        }
        //}
        //else
        //    return lstCostCenter;
        return lstCostCenter;
    }

    public ResultDto<List<ResultGetAllCostCenterWithCostCenterIdParentDto>> GetAllCostCenterWithCostCenterIdParent(RequestGetAllCostCenterWithCostCenterIdParentDto request)
    {
        try
        {
            List<ResultGetAllCostCenterWithCostCenterIdParentDto> lstCostCenter = new List<ResultGetAllCostCenterWithCostCenterIdParentDto>();
            foreach (var MainParentCostCenter in request.MainParentCostCenterIds)
            {
                var lstAccountingHeadCostCenter = _context.AccountingHeadCostCenters.Where(x => x.AccountingHeadId == request.AccountingHeadId
                    && x.CostCenterId == MainParentCostCenter.MainParentCostCenterId).Select(item => new ResultGetAllCostCenterWithCostCenterIdParentDto
                {
                    Code = item.CostCenter.Code,
                    Description = item.CostCenter.Description,
                    Id = item.CostCenter.ID,
                    Name = item.CostCenter.Name,
                    ParentId = null,
                    CostCenterMainParentId = MainParentCostCenter.MainParentCostCenterId,
                    IsNode = false
                }).FirstOrDefault();
                if (lstAccountingHeadCostCenter != null)
                {
                    var lstAccountingHeadCostCenterSelectedCostCenterGroups = _context.AccountingHeadCostCenterSelectedCostCenterGroups.Include(x => x.AccountingHeadCostCenter)
                        .Where(x => x.AccountingHeadCostCenter.AccountingHeadId == request.AccountingHeadId && x.AccountingHeadCostCenter.CostCenterId
                            == MainParentCostCenter.MainParentCostCenterId).Select(item => new ResultGetAllCostCenterWithCostCenterIdParentDto
                        {
                            Code = item.CostCenter.Code,
                            Description = item.CostCenter.Description,
                            Id = item.CostCenter.ID,
                            Name = item.CostCenter.Name,
                            ParentId = null,
                            CostCenterMainParentId = MainParentCostCenter.MainParentCostCenterId,
                            IsNode = false
                        }).ToList();
                    if (lstAccountingHeadCostCenterSelectedCostCenterGroups.Count() != 0)
                    {
                        foreach (var costCenter in lstAccountingHeadCostCenterSelectedCostCenterGroups)
                        {
                            //lstCostCenter.Add(costCenter);
                            lstCostCenter = getAllChild(lstCostCenter, costCenter.Id, MainParentCostCenter.MainParentCostCenterId,1);
                        }
                    }
                    else
                    {
                        var lstCostCenters = _context.CostCenters.Where(xx => xx.ParentId == MainParentCostCenter.MainParentCostCenterId).Select(item => new ResultGetAllCostCenterWithCostCenterIdParentDto
                        {
                            Code = item.Code,
                            Description = item.Description,
                            Id = item.ID,
                            Name = item.Name,
                            ParentId = null,
                            CostCenterMainParentId = MainParentCostCenter.MainParentCostCenterId,
                            IsNode = false
                        }).ToList();
                        if (lstCostCenters.Count != 0)
                        {
                            foreach (var costCenter in lstCostCenters)
                            {
                                //lstCostCenter.Add(costCenter);
                                lstCostCenter = getAllChild(lstCostCenter, costCenter.Id, MainParentCostCenter.MainParentCostCenterId,1);
                            }
                        }
                    }
                }
            }
                
            if (lstCostCenter.Count() > 0)
            {
                return new ResultDto<List<ResultGetAllCostCenterWithCostCenterIdParentDto>>()
                {
                    IsSuccess = true,
                    Message = "The list was returned correctly",
                    Data = lstCostCenter,
                    ListCount=lstCostCenter.Count()
                };
            }
            else
            {
                string strMessage = "The list is empty";
                return new ResultDto<List<ResultGetAllCostCenterWithCostCenterIdParentDto>>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = new List<ResultGetAllCostCenterWithCostCenterIdParentDto>()
                };
            }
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
            return new ResultDto<List<ResultGetAllCostCenterWithCostCenterIdParentDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllCostCenterWithCostCenterIdParentDto>()
            };
        }
    }
}