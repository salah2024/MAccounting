using Accounting.Application.Interface.DocumentSection.Reports.AllBooks.Queries.GetAllBooksWithAccountingheadId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.AccountingHead;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers.GetAllCustomerService;

namespace Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.GetAllBooksWithAccountingheadId;

public class GetAllBooksWithAccountingheadIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllBooksWithAccountingheadIdService
{
    private readonly IDataBaseContext _context = context;
    //private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private List<clsAccountingHead> lstAccountingHead = context.AccountingHeads.ToList();
    private readonly Guid languageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();


    private List<Guid> GetAllChildren(List<Guid> lstAllChild, Guid? currentAHId)
    {
        var AllChild = lstAccountingHead.Where(x => x.ParentId == currentAHId).Select(x => x.ID).ToList();
        if (AllChild.Count != 0)
        {
            lstAllChild.AddRange(AllChild);
            foreach (var item in AllChild)
            {
                GetAllChildren(lstAllChild, item);
            }
        }
        else
            lstAllChild.Add(currentAHId == null ? new Guid() : currentAHId.Value);
        return lstAllChild;
    }

    private List<string> GetAllParentName(List<string> str, Guid? currentAHId)
    {
        var CurrentAccountingHead = lstAccountingHead.Where(x => x.ID == currentAHId)
            .Select(x => new
            {
                x.Name,
                x.ParentId,
                x.ID
            }).FirstOrDefault();
        if (CurrentAccountingHead != null)
        {
            str.Add(CurrentAccountingHead.Name);
            if (CurrentAccountingHead.ParentId != null)
            {
                GetAllParentName(str, CurrentAccountingHead.ParentId);
            }
        }
        return str;
    }
    public ResultDto<ResultGetAllBooksWithAccountingheadIdDto> GetAllBooksWithAccountingheadId(RequestGetAllBooksWithAccountingheadIdDto Request)
    {
        int rowsCount = 0;
        int rowsCount1 = 0;
        decimal dAllDebtorAmount = 0;
        decimal dAllCreditorAmount = 0;

        decimal dCurrentDebtorAmount = 0;
        decimal dCurrentCreditorAmount = 0;

        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        CurrentCurrencyForGetAllCustomerDto BaseInfo =
            _context.BaseInfos.Include(x => x.BaseInfoTranslates).Select(x => new CurrentCurrencyForGetAllCustomerDto
            {
                ID = x.ID,
                CurrencyName = x.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                x.BaseInfoTranslates.Single(x => x.LanguageId == languageId).Name : x.Name,
            }).Single(x => x.ID == CurrentCurrencyId);

        List<AllBooksWithAccountingheadIdDto> lstDocumentDetails = new List<AllBooksWithAccountingheadIdDto>();
        List<AllBooksWithAccountingheadIdDto> lstDocumentDetailsForGetSumAmount = new List<AllBooksWithAccountingheadIdDto>();
        if (Request.AccountingHeadId != null)
        {
            List<Guid> lstAH = GetAllChildren(new List<Guid>(), Request.AccountingHeadId);

            var qryDocumentDetails = _context.DocumentDetailses.Include(x => x.sellFactorDocumentDetails)
                .Where(x => lstAH.Contains(x.AccountingHeadId))
                .GroupBy(D => new
                {
                    D.Document.ID,
                    D.Document.Date,
                    D.Document.Number,
                    D.Document.Comment,
                    D.AccountingHead.Code,
                    D.AccountingHead.Name,
                    D.AccountingHeadId,
                    D.Document.RecordId,
                    D.Document.FactorCode,
                    D.Document.factorType,
                })
                .Select(DD => new AllBooksWithAccountingheadIdDto
                {
                    Date = DD.Key.Date,
                    DocNumber = DD.Key.Number,
                    DocId = DD.Key.ID,
                    AccountHeadCode = DD.Key.Code,
                    AccountHeadName = DD.Key.Name,
                    AccountingHeadId = DD.Key.AccountingHeadId,
                    Description = DD.Key.Comment != null ? DD.Key.Comment : "",
                    DebtorAmount = DD.Sum(x => x.DebtorAmount),
                    CreditorAmount = DD.Sum(x => x.CreditorAmount),
                    FactorCode = DD.Key.FactorCode,
                    RecordId = DD.Key.RecordId,
                    factorType = DD.Key.factorType,
                    UserFullName = DD.FirstOrDefault(x => x.UserInfoId != null).UserInfo != null ?
                                  DD.Single(x => x.UserInfoId != null).UserInfo.FirstName + " "
                                  + DD.Single(x => x.UserInfoId != null).UserInfo.LastName : "",
                }).OrderBy(x => x.AccountHeadCode).AsQueryable();

            qryDocumentDetails = qryDocumentDetails.Where(x => x.Date >= Request.FromDate);
            if (Request.ToDate != null)
                qryDocumentDetails = qryDocumentDetails.Where(x => x.Date < Request.ToDate);


            lstDocumentDetails = qryDocumentDetails.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();

            dCurrentDebtorAmount = lstDocumentDetails.Sum(x => x.DebtorAmount);
            dCurrentCreditorAmount = lstDocumentDetails.Sum(x => x.CreditorAmount);

            foreach (var item in lstDocumentDetails)
            {
                List<string> AllParent = GetAllParentName(new List<string>(), item.AccountingHeadId);
                string strAllParent = "";
                for (int i = AllParent.Count - 1; i >= 0; i--)
                {
                    if (i == 0)
                    {
                        strAllParent += AllParent[i];
                    }
                    else
                        strAllParent += AllParent[i] + " / ";
                }
                item.ParentName = strAllParent;
            }

            lstDocumentDetailsForGetSumAmount = qryDocumentDetails.ToPaged(1, (Request.Page - 1) * Request.PageSize, out rowsCount1).ToList();

            dAllDebtorAmount = lstDocumentDetailsForGetSumAmount.Sum(x => x.DebtorAmount);
            dAllCreditorAmount = lstDocumentDetailsForGetSumAmount.Sum(x => x.CreditorAmount);

        }
        else
        {
            var qryDocumentDetails = _context.DocumentDetailses
               .GroupBy(D => new
               {
                   D.Document.ID,
                   D.Document.Date,
                   D.Document.Number,
                   D.Document.Comment,
                   D.AccountingHead.Code,
                   D.AccountingHead.Name,
                   D.AccountingHeadId,
                   D.Document.RecordId,
                   D.Document.FactorCode,
                   D.Document.factorType,
               })
               .Select(DD => new AllBooksWithAccountingheadIdDto
               {
                   Date = DD.Key.Date,
                   DocNumber = DD.Key.Number,
                   DocId = DD.Key.ID,
                   AccountHeadCode = DD.Key.Code,
                   AccountHeadName = DD.Key.Name,
                   AccountingHeadId = DD.Key.AccountingHeadId,
                   Description = DD.Key.Comment != null ? DD.Key.Comment : "",
                   DebtorAmount = DD.Sum(x => x.DebtorAmount),
                   CreditorAmount = DD.Sum(x => x.CreditorAmount),
                   FactorCode = DD.Key.FactorCode,
                   RecordId = DD.Key.RecordId,
                   factorType = DD.Key.factorType,
                   UserFullName = DD.FirstOrDefault(x => x.UserInfoId != null).UserInfo != null ?
                                  DD.Single(x => x.UserInfoId != null).UserInfo.FirstName + " "
                                  + DD.Single(x => x.UserInfoId != null).UserInfo.LastName : "",
               }).OrderBy(x => x.AccountHeadCode).AsQueryable();

            qryDocumentDetails = qryDocumentDetails.Where(x => x.Date >= Request.FromDate);
            if (Request.ToDate != null)
                qryDocumentDetails = qryDocumentDetails.Where(x => x.Date < Request.ToDate);


            lstDocumentDetails = qryDocumentDetails.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();

            dCurrentDebtorAmount = lstDocumentDetails.Sum(x => x.DebtorAmount);
            dCurrentCreditorAmount = lstDocumentDetails.Sum(x => x.CreditorAmount);

            foreach (var item in lstDocumentDetails)
            {
                List<string> AllParent = GetAllParentName(new List<string>(), item.AccountingHeadId);
                string strAllParent = "";
                for (int i = AllParent.Count - 1; i >= 0; i--)
                {
                    if (i == 0)
                    {
                        strAllParent += AllParent[i];
                    }
                    else
                        strAllParent += AllParent[i] + " / ";
                }
                item.ParentName = strAllParent;
            }

            lstDocumentDetailsForGetSumAmount = qryDocumentDetails.ToPaged(1, (Request.Page - 1) * Request.PageSize, out rowsCount1).ToList();

            dAllDebtorAmount = lstDocumentDetailsForGetSumAmount.Sum(x => x.DebtorAmount);
            dAllCreditorAmount = lstDocumentDetailsForGetSumAmount.Sum(x => x.CreditorAmount);
        }

        ResultGetAllBooksWithAccountingheadIdDto Result = new ResultGetAllBooksWithAccountingheadIdDto
        {
            CurrencyName = BaseInfo.CurrencyName,
            lstAllBooksWithAccountingheadId = lstDocumentDetails,
            AllCreditorAmount = dAllCreditorAmount,
            AllDebtorAmount = dAllDebtorAmount,
            CurrentCreditorAmount = dCurrentCreditorAmount,
            CurrentDebtorAmount = dCurrentDebtorAmount
        };

        string strMessage = ConstantKeys.ListMessageCorrectly; //"the list was return correctly";
        return new ResultDto<ResultGetAllBooksWithAccountingheadIdDto>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = Result,
            ListCount = rowsCount
        };
    }
}
