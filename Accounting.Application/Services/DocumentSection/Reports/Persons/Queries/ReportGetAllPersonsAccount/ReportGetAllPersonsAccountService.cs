using Accounting.Application.Interface.DocumentSection.Reports.Persons.Queries.ReportGetAllPersonsAccount;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelInsertedInSellFactor;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceiptWithoutParameter;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.ReportGetAllPersonsAccount;

public class ReportGetAllPersonsAccountService : IReportGetAllPersonsAccountService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public ReportGetAllPersonsAccountService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public ResultDto<List<ReportAllPersonsAccountDto>> ReportGetAllPersonsAccount(RequestReportAllPersonsAccountDto Request)
    {
        var qryDocumentDetails = _context.DocumentDetailses.Where(x => x.UserInfoId == Request.UserId)
            .Select(DD => new ReportAllPersonsAccountDto
            {
                Date = DD.Document.Date,
                Number = DD.Document.Number,
                AccountHeadCode = DD.AccountingHead.Code,
                AccountHeadName = DD.AccountingHead.Name,
                FullName = DD.UserInfo.FirstName + " " + DD.UserInfo.LastName,
                Description = DD.Document.Comment,
                Creditor = DD.CreditorAmount,
                Debtor = DD.DebtorAmount,
                FactorCode = DD.Document.FactorCode,
                factorType = DD.Document.factorType,
            }).Select(DD => new ReportAllPersonsAccountDto
            {
                Date = DD.Date,
                Number = DD.Number,
                AccountHeadCode = DD.AccountHeadCode,
                AccountHeadName = DD.AccountHeadName,
                FullName = DD.FullName,
                Description = DD.Description,
                Creditor = DD.Creditor,
                Debtor = DD.Debtor,
                Remain = DD.Debtor - DD.Creditor,
                FactorCode = DD.FactorCode,
                factorType = DD.factorType,
            }).Select(DD => new ReportAllPersonsAccountDto
            {
                Date = DD.Date,
                Number = DD.Number,
                AccountHeadCode = DD.AccountHeadCode,
                AccountHeadName = DD.AccountHeadName,
                FullName = DD.FullName,
                Description = DD.Description,
                Creditor = DD.Creditor,
                Debtor = DD.Debtor,
                Remain = DD.Remain < 0 ? DD.Remain * (-1) : DD.Remain,
                State = DD.Remain > 0 ? "بس" : "بد",
                FactorCode = DD.FactorCode,
                factorType = DD.factorType,
            }).AsQueryable();

        if (Request.StartDate != null)
        {
            qryDocumentDetails = qryDocumentDetails.Where(x => x.Date >= Request.StartDate);
        }
        if (Request.EndDate != null)
        {
            qryDocumentDetails = qryDocumentDetails.Where(x => x.Date < Request.EndDate);
        }

        List<ReportAllPersonsAccountDto> GetAllPersonsAccount = qryDocumentDetails.ToList();

        PersianCalendar pc = new PersianCalendar();
        foreach (var item in GetAllPersonsAccount)
        {
            if (item.Date.ToString() != "0001-01-01T00:00:00")
            {
                item.Month = pc.GetMonth(item.Date);
                item.Day = pc.GetDayOfMonth(item.Date);
            }
        }

        List<ReportAllPersonsAccountDto> lstSellFactor = GetAllPersonsAccount.Where(x => x.FactorCode != null && x.factorType == FactorType.SellFactor).ToList();


        //var lstGetAllPersonsAccount = qryDocumentDetails.ToList();
        //decimal dAllDebtor = lstGetAllPersonsAccount.Sum(x => x.Debtor);
        //decimal dAllCreditor = lstGetAllPersonsAccount.Sum(x => x.Creditor);

        List<ResultGetAllPMInsertedInSFDto> lstPMInsertedInSellFactor = new List<ResultGetAllPMInsertedInSFDto>();
        List<ResultGetAllProductModelStoreHouseReceiptDto> lstPMInStoreHouseReceipt = new List<ResultGetAllProductModelStoreHouseReceiptDto>();

        if (Request.IsViewDetails)
        {
            GetAllProductModelInsertedInSellFactorService getAllProductModelInsertedInSellFactor = new GetAllProductModelInsertedInSellFactorService(_context, _httpContextAccessor);
            List<clsSellFactor> lstSellFactors = _context.SellFactors.Where(x => x.BuyerId == Request.UserId && lstSellFactor.Select(SF => SF.FactorCode).Contains(x.Code)).ToList();


            if (lstSellFactors.Count != 0)
            {
                List<AllPMInsertedInSFDto> lstPMInsertedInSF = new List<AllPMInsertedInSFDto>();
                foreach (var item in lstSellFactors)
                {
                    RequestGetAllProductModelInsertedInSellFactorDto request = new RequestGetAllProductModelInsertedInSellFactorDto
                    {
                        SellFactorId = item.ID
                    };
                    ResultDto<ResultGetAllPMInsertedInSFDto> result1 = getAllProductModelInsertedInSellFactor.GetAllProductModelInsertedInSellFactor(request);
                    if (result1.IsSuccess)
                    {
                        lstPMInsertedInSellFactor.Add(result1.Data);
                    }
                }
            }

            List<ReportAllPersonsAccountDto> lstStoreHouseReceipts = GetAllPersonsAccount.Where(x => x.FactorCode != null && x.factorType == FactorType.StoreHouseReciept).ToList();

            GetAllProductModelStoreHouseReceiptWithoutParameterService getAllProductModelStoreHouseReceiptWithoutParameter = new GetAllProductModelStoreHouseReceiptWithoutParameterService(_context, _httpContextAccessor);
            List<clsStoreHouseReceipt> lstStoreHouseReceipt = _context.StoreHouseReceipts.Where(x => x.UserInfoId == Request.UserId && lstStoreHouseReceipts.Select(SR => SR.FactorCode).Contains(x.Code)).ToList();

            if (lstStoreHouseReceipts.Count != 0)
            {
                List<AllProductModelStoreHouseReceiptDto> lstPMInsertedInSR = new List<AllProductModelStoreHouseReceiptDto>();
                foreach (var item in lstStoreHouseReceipt)
                {
                    RequestGetAllProductModelStoreHouseReceiptWithoutParameterDto request = new RequestGetAllProductModelStoreHouseReceiptWithoutParameterDto
                    {
                        StoreHouseReceiptId = item.ID
                    };
                    ResultDto<ResultGetAllProductModelStoreHouseReceiptDto> result1 = getAllProductModelStoreHouseReceiptWithoutParameter.GetAllProductModelStoreHouseReceipt(request);
                    if (result1.IsSuccess)
                    {
                        lstPMInStoreHouseReceipt.Add(result1.Data);
                    }
                }
            }
        }

        //ResultReportAllPersonsAccountDto result = new ResultReportAllPersonsAccountDto
        //{
        //    AllPersonsAccount = GetAllPersonsAccount,
        //    AllPersonsSellFactor = lstPMInsertedInSellFactor,
        //    AllPersonsStorehouseReceiptFactor = lstPMInStoreHouseReceipt,
        //};

        return new ResultDto<List<ReportAllPersonsAccountDto>>()
        {
            IsSuccess = true,
            Message = "the list was return correctly",
            Data = GetAllPersonsAccount,
            ListCount = GetAllPersonsAccount.Count
        };
    }
}

public class ResultReportAllPersonsAccountDto
{
    public List<ReportAllPersonsAccountDto> AllPersonsAccount { get; set; }
    public List<ResultGetAllPMInsertedInSFDto> AllPersonsSellFactor { get; set; }
    public List<ResultGetAllProductModelStoreHouseReceiptDto> AllPersonsStorehouseReceiptFactor { get; set; }
}

public class ReportAllPersonsAccountDto
{
    public int Day { get; set; }
    public int Month { get; set; }
    public DateTime Date { get; set; }
    public long Number { get; set; }
    public string AccountHeadCode { get; set; }
    public string AccountHeadName { get; set; }
    public string FullName { get; set; }
    public string? Description { get; set; }
    public decimal Creditor { get; set; }
    public decimal Debtor { get; set; }
    public string? FactorCode { get; set; }
    public decimal Remain { get; set; }
    public string State { get; set; }
    public FactorType? factorType { get; set; }
}


public class RequestReportAllPersonsAccountDto
{
    public Guid UserId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsViewDetails { get; set; }
}