using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAccountingHeadWithId;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using System.Reflection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadWithId;

public class GetAccountingHeadWithIdService : IGetAccountingHeadWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAccountingHeadWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultAccountingHeadDto> GetAccountingHeadWithId(RequestAccountingHeadDto Request)
    {
        List<clsBaseInfo> lstBIs = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "AccountingHeadRequiredDetailed".ToLower()).ToList();

        var qryAccountingHead = _context.AccountingHeads.Include(x => x.AccountingHeadRequiredDetaileds).Where(a => a.ID == Request.AccountingHeadId)
            .Select(item => new ResultAccountingHeadDto()
            {
                Name = item.Name,
                Description = item.Description,
                DisplayName = item.DisplayName,
                Color = item.Color,
                Code = item.Code,
                Nature = item.Nature,
                QuickCode = item.QuickCode,
                IsPerson = item.IsPerson,
                IsCheque = item.IsCheque,
                IsPos = item.IsPos,
                IsCart = item.IsCart,
                IsDetailed = item.IsDetailed,
                IsHasChild = item.IsHasChild,
                IsHasActionToChild = item.IsHasActionToChild,
                IsCommercial = item.IsCommercial,
                UseBuyAndSell = item.UseBuyAndSell,
                LstCostCenterForAccountingHead = item.AccountingHeadCostCenter.Select(item1 => new ResultCostCenterForAccountingHeadWithIdDto()
                {
                    CostCenterId = item1.CostCenterId,
                    CostCenterName = item1.CostCenter.Name,
                    LstCostCenterGroupSelectedForAccountingHead = item1.AccountingHeadCostCenterSelectedCostCenterGroups.Select(item2 => new ResultCostCenterGroupSelectedForAccountingHeadWithIdDto()
                    {
                        CostCenterId = item2.CostCenterId,
                        MainCostCenterId = item1.CostCenterId,
                        CostCenterName = item2.CostCenter.Name
                    }).ToList(),
                }).ToList(),
                LstUserGroupForAccountingHead = item.AccountingHeadUserGroup.Select(item3 => new ResultUserGroupForAccountingHeadWithIdDto()
                {
                    UserGroupId = item3.UserGroupId,
                    UserGroupName = item3.UserGroup.Name
                }).ToList(),
                AccountingHeadRequiredDetailed = item.AccountingHeadRequiredDetaileds
            }).AsQueryable();
        if (qryAccountingHead.Count() != 0)
        {
            string strMessage = "The record found";
            ResultAccountingHeadDto ResultAccountingHead = qryAccountingHead.FirstOrDefault();
            clsAccountingHeadRequiredDetailed AccountingHeadRequiredDetailed = ResultAccountingHead.AccountingHeadRequiredDetailed;
            
            if (AccountingHeadRequiredDetailed != null)
            {
                ResultAccountingHead.lstRequiredDetailed = new List<Guid>();

                if (AccountingHeadRequiredDetailed.IsColor)
                    ResultAccountingHead.lstRequiredDetailed.Add(lstBIs.FirstOrDefault(x => x.Name.ToLower().Contains("color")).ID);
                if (AccountingHeadRequiredDetailed.IsSize)
                    ResultAccountingHead.lstRequiredDetailed.Add(lstBIs.FirstOrDefault(x => x.Name.ToLower().Contains("size")).ID);
                if (AccountingHeadRequiredDetailed.IsWeight)
                    ResultAccountingHead.lstRequiredDetailed.Add(lstBIs.FirstOrDefault(x => x.Name.ToLower().Contains("weight")).ID);
                if (AccountingHeadRequiredDetailed.IsStorehouse)
                    ResultAccountingHead.lstRequiredDetailed.Add(lstBIs.FirstOrDefault(x => x.Name.ToLower().Contains("storehouse")).ID);
                if (AccountingHeadRequiredDetailed.IsProperties)
                    ResultAccountingHead.lstRequiredDetailed.Add(lstBIs.FirstOrDefault(x => x.Name.ToLower().Contains("properties")).ID);
                if (AccountingHeadRequiredDetailed.IsProductModelStock)
                    ResultAccountingHead.lstRequiredDetailed.Add(lstBIs.FirstOrDefault(x => x.Name.ToLower().Contains("productmodelstock")).ID);
                if (AccountingHeadRequiredDetailed.IsProductModelStockCount)
                    ResultAccountingHead.lstRequiredDetailed.Add(lstBIs.FirstOrDefault(x => x.Name.ToLower().Contains("productmodelstockcount")).ID);
                if (AccountingHeadRequiredDetailed.IsAccountNumber)
                    ResultAccountingHead.lstRequiredDetailed.Add(lstBIs.FirstOrDefault(x => x.Name.ToLower().Contains("accountnumber")).ID);
            }

            return new ResultDto<ResultAccountingHeadDto>()
            {
                Data = ResultAccountingHead,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            return new ResultDto<ResultAccountingHeadDto>()
            {
                Data = new ResultAccountingHeadDto(),
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound, //"The record was not found",
            };
        }

    }
}