using System.Reflection;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetInfoFromParentForDefaultDataForAccountingHeadInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetInfoFromParentForDefaultDataForAccountingHeadInsert;



internal class GetInfoFromParentForDefaultDataForAccountingHeadInsertService: IGetInfoFromParentForDefaultDataForAccountingHeadInsertService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetInfoFromParentForDefaultDataForAccountingHeadInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetInfoFromParentForDefaultDataForAccountingHeadInsertDto> GetInfoFromParentForDefaultDataForAccountingHeadInsert(
        RequestGetInfoFromParentForDefaultDataForAccountingHeadInsertDto request)
    {
        try
        {
            var result = _context.AccountingHeads.Where(a => a.ID == request.Id).FirstOrDefault();
            if (result != null)
            {
                if (result.ParentId != null)
                {
                    var getParentInfo = _context.AccountingHeads.Where(b => b.ID == result.ParentId).Select(item =>
                        new ResultGetInfoFromParentForDefaultDataForAccountingHeadInsertDto()
                        {
                            IsPerson = item.IsPerson,
                            IsHasChild = item.IsHasChild,
                            IsHasActionToChild = item.IsHasActionToChild,
                            LstCenterFromParentForUpdateAccountingHeadDtos = item.AccountingHeadCostCenter.Select(
                                item1 => new CostCenterFromParentForUpdateAccountingHeadDto()
                                {
                                    CostCenterId = item1.CostCenterId,
                                    CostCenterName = item1.CostCenter.Name,
                                    lstCenterGroupForUpdateAccountingHead = item1
                                        .AccountingHeadCostCenterSelectedCostCenterGroups.Select(item2 =>
                                            new CostCenterGroupFromParentForUpdateAccountingHeadDto()
                                            {
                                                CostCenterGroupId = item2.CostCenterId,
                                                CostCenterName = item2.CostCenter.Name,
                                                MainCostCenterId = item1.CostCenterId

                                            }).ToList()
                                }).ToList(),
                            lstUserGroupFromParentForUpdateAccounting = item.AccountingHeadUserGroup.Select(item3 => new UserGroupFromParentForUpdateAccountingHeadDto()
                            {
                                UserGroupId = item3.UserGroupId,
                                UserGroupName = item3.UserGroup.Name

                            }).ToList()

                        }).FirstOrDefault();
                    return new ResultDto<ResultGetInfoFromParentForDefaultDataForAccountingHeadInsertDto>()
                    {
                        IsSuccess = true,
                        Message = "The list was returned correctly",
                        Data = getParentInfo
                    };
                }
                else
                {
                    return new ResultDto<ResultGetInfoFromParentForDefaultDataForAccountingHeadInsertDto>()
                    {
                        IsSuccess = false,
                        Message = "parent has no information",
                        Data = new ResultGetInfoFromParentForDefaultDataForAccountingHeadInsertDto()
                    };
                }
            }
            else
            {
                return new ResultDto<ResultGetInfoFromParentForDefaultDataForAccountingHeadInsertDto>()
                {
                    IsSuccess = false,
                    Message = "No record found",
                    Data = new ResultGetInfoFromParentForDefaultDataForAccountingHeadInsertDto()
                };
            }
        }
        catch (Exception ex)
        {

            LoggedSave loggedSave = new LoggedSave(_appLogService);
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
            return new ResultDto<ResultGetInfoFromParentForDefaultDataForAccountingHeadInsertDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetInfoFromParentForDefaultDataForAccountingHeadInsertDto()
            };
        }
    }
}