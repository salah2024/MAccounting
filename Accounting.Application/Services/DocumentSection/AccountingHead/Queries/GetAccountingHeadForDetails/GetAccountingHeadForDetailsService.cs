using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAccountingHeadForDetails;
using Accounting.Common.Dto;
using System.Reflection;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadForDetails;

public class GetAccountingHeadForDetailsService: IGetAccountingHeadForDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAccountingHeadForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultAccountingHeadForDetailsDto> GetAccountingHeadForDetails(RequestAccountingHeadForDetailsDto Request)
    {
        try
        {
            var qryAccountingHead = _context.AccountingHeads.Where(x=>x.ID == Request.AccountingHeadId)
                .Select(item => new ResultAccountingHeadForDetailsDto()
                {
                    Name = item.Name,
                    Description = item.Description,
                    DisplayName = item.DisplayName,
                    Color = item.Color,
                    Code= item.Code,
                    NatureText = item.BaseInfo.Name,
                    QuickCode = item.QuickCode,
                    IsPersonText = item.IsPerson == true ? "Yes" : "No",
                    IsHasChildText = item.IsHasChild == true ? "Yes" : "No",
                    IsHasActionToChildText = item.IsHasActionToChild == true ? "Yes" : "No",
                    UseBuyAndSellText = item.UseBuyAndSell==true?"Yes":"No",
                    IsCommercialText= item.IsCommercial==true ? "Commercial" : "NoneCommercial",
                    LstCostCenterForAccountingHead = item.AccountingHeadCostCenter.Select(item1=>new ResultCostCenterForAccountingHeadDetailDto()
                    {
                        CostCenterId = item1.CostCenterId,
                        CostCenterName = item1.CostCenter.Name,
                        MainCostCenterId = item.ID
                    }).ToList(),
                    LstUserGroupForAccountingHead = item.AccountingHeadUserGroup.Select(item2=>new ResultUserGroupForAccountingHeadDetailDto()
                    {
                        UserGroupId = item2.UserGroupId,
                        UserGroupName = item2.UserGroup.Name
                    }).ToList()
                }).AsQueryable();
            if (qryAccountingHead.Count() != 0)
            {
                ResultAccountingHeadForDetailsDto ResultAccountingHead = qryAccountingHead.FirstOrDefault();
                return new ResultDto<ResultAccountingHeadForDetailsDto>()
                {
                    Data = ResultAccountingHead,
                    IsSuccess = true,
                    Message = "The record found",
                };

            }
            else
            {
                return new ResultDto<ResultAccountingHeadForDetailsDto>()
                {
                    Data = new ResultAccountingHeadForDetailsDto(),
                    IsSuccess = false,
                    Message = "The record was not found",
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
            return new ResultDto<ResultAccountingHeadForDetailsDto>()
            {
                Data = new ResultAccountingHeadForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}