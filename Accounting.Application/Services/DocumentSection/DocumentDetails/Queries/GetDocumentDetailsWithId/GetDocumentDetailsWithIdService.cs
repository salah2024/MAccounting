using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetDocumentDetailsWithId;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Cost;
using Microsoft.EntityFrameworkCore;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetDocumentDetailsWithId;

public class GetDocumentDetailsWithIdService : IGetDocumentDetailsWithIdService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetDocumentDetailsWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private string getCostCenterParentNameRecursive(string strParentsName, clsCostCenter CostCenter)
    {
        if (CostCenter.ParentId != null)
        {
            strParentsName += CostCenter.Name + " - ";
            CostCenter = CostCenter.CostCenter;
            return getCostCenterParentNameRecursive(strParentsName, CostCenter);
        }
        else
        {
            strParentsName += CostCenter.Name;
            return strParentsName;
        }
    }

    private Guid getCostCenterId(clsCostCenter CostCenter)
    {
        if (CostCenter.ParentId != null)
        {
            CostCenter = CostCenter.CostCenter;
            return getCostCenterId(CostCenter);
        }
        else
        {
            return CostCenter.ID;
        }
    }
    public ResultDto<ResultDocumentDetailsDto> GetDocumentDetailsWithId(RequestDocumentDetailsDto Request)
    {
        var qryDocumentDetailsTemp = _context.DocumentDetailses.Include(x => x.DocumentDetailsOtherCurrencies)
            .Include(x => x.DocumentDetailsChequePaperReceiveds)
            .Include(x => x.DocumentDetailsChequePaperPaids)
            .Include(x => x.DocumentDetailsCostCenter).Where(x => x.ID == Request.DocumentDetailsId).AsEnumerable();
        var qryDocumentDetails = qryDocumentDetailsTemp
            .Select(x => new ResultDocumentDetailsDto
            {
                AccountingHeadId = x.AccountingHeadId,
                CreditorAmount = x.CreditorAmount,
                DebtorAmount = x.DebtorAmount,
                Description = x.Description,
                UserInfoId = x.UserInfoId,
                OtherCurrencyTypeId = x.DocumentDetailsOtherCurrencies.FirstOrDefault() != null ? x.DocumentDetailsOtherCurrencies.FirstOrDefault().CurrencyTypeId : null,
                lstCostCenterItem = x.DocumentDetailsCostCenter.Where(x => x.DocumentDetailsId == Request.DocumentDetailsId).AsEnumerable()
                    .Select(item => new CostCenterItemForDocumentDetailsWithIdDto
                    {
                        CostCenterItemId = item.CostCenterId,
                        CostCenterId = getCostCenterId(_context.CostCenters.Include(x => x.CostCenter).ThenInclude(x => x.CostCenter)
                            .ThenInclude(x => x.CostCenter).ThenInclude(x => x.CostCenter).ThenInclude(x => x.CostCenter).ThenInclude(x => x.CostCenter)
                            .ThenInclude(x => x.CostCenter).ThenInclude(x => x.CostCenter).ThenInclude(x => x.CostCenter).ThenInclude(x => x.CostCenter)
                            .ThenInclude(x => x.CostCenter).ThenInclude(x => x.CostCenter).ThenInclude(x => x.CostCenter)
                            .ThenInclude(x => x.CostCenter).ThenInclude(x => x.CostCenter).ThenInclude(x => x.CostCenter)
                            .Where(cc => cc.ID == item.CostCenterId).FirstOrDefault()),
                    }).ToList(),
                DocumentDetailsRequiredDetailedValue = x.DocumentDetailsRequiredDetailedValues,
                lstDocumentDetailsChequePaperReceived = x.DocumentDetailsChequePaperReceiveds.Select(DDCPR => new GetDocumentDetailsChequePaperReceivedDto
                {
                    AccountNum = DDCPR.AccountNum,
                    BackNumber = DDCPR.BackNumber,
                    BankId = DDCPR.BankId,
                    BranchName = DDCPR.BranchName,
                    Description = DDCPR.Description,
                    DueDate = DDCPR.DueDate,
                    IssuanceDate = DDCPR.IssuanceDate,
                    OwnerCheque = DDCPR.OwnerCheque,
                    SerialNumber = DDCPR.SerialNumber,
                    UserId = DDCPR.UserId,
                    Value = DDCPR.Value
                }).ToList(),
                lstDocumentDetailsChequePaperPaied = x.DocumentDetailsChequePaperPaids.Select(DDCPP => new GetDocumentDetailsChequePaperPaiedDto
                {
                    Value = DDCPP.Value,
                    ChequePaperId = DDCPP.ChequePaperId,
                    DueDate = DDCPP.DueDate,
                    IsChequeOfDay = DDCPP.IsChequeOfDay,
                    IssuanceDate = DDCPP.IssuanceDate,
                }).ToList(),
            }).FirstOrDefault();

        if (qryDocumentDetails != null)
        {
            ResultDocumentDetailsDto ResultDocumentDetails = qryDocumentDetails;
            return new ResultDto<ResultDocumentDetailsDto>()
            {
                Data = ResultDocumentDetails,
                IsSuccess = true,
                Message = "The record found",
            };
        }
        else
        {
            return new ResultDto<ResultDocumentDetailsDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = "The record was not found",
            };
        }
    }
}