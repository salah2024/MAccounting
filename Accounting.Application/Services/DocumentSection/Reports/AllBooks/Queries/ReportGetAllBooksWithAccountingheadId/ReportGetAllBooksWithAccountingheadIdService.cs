using Accounting.Application.Interface.DocumentSection.Reports.AllBooks.Queries.ReportGetAllBooksWithAccountingheadId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.AccountingHead;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using static Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers.GetAllCustomerService;

namespace Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.ReportGetAllBooksWithAccountingheadId;

public class ReportGetAllBooksWithAccountingheadIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IReportGetAllBooksWithAccountingheadIdService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private List<clsAccountingHead> lstAccountingHead = context.AccountingHeads.ToList();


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
public ResultDto<List<ReportAllBooksWithAccountingheadIdDto>> ReportGetAllBooksWithAccountingheadId(RequestReportAllBooksWithAccountingheadIdDto Request)
{
    int rowsCount = 0;
    decimal dAllDebtorAmount = 0;
    decimal dAllCreditorAmount = 0;

    List<ReportAllBooksWithAccountingheadIdDto> lstDocumentDetails = new List<ReportAllBooksWithAccountingheadIdDto>();
    List<ReportAllBooksWithAccountingheadIdDto> lstDocumentDetailsForGetSumAmount = new List<ReportAllBooksWithAccountingheadIdDto>();
    if (Request.AccountingHeadId != null)
    {
        List<Guid> lstAH = GetAllChildren(new List<Guid>(), Request.AccountingHeadId);

        var qryDocumentDetails = _context.DocumentDetailses
            .Where(x => lstAH.Contains(x.AccountingHeadId))
            .GroupBy(D => new
            {
                //D.Document.ID,
                D.Document.Date,
                D.Document.Number,
                D.Document.Comment,
                D.AccountingHead.Code,
                D.AccountingHead.Name,
                D.AccountingHeadId
            })
            .Select(DD => new ReportAllBooksWithAccountingheadIdDto
            {
                Date = DD.Key.Date,
                Number = DD.Key.Number,
                AccountHeadCode = DD.Key.Code,
                AccountHeadName = DD.Key.Name,
                AccountingHeadId = DD.Key.AccountingHeadId,
                Description = DD.Key.Comment,
                DebtorAmount = DD.Sum(x => x.DebtorAmount),
                CreditorAmount = DD.Sum(x => x.CreditorAmount),
            }).Select(DD => new ReportAllBooksWithAccountingheadIdDto
            {
                Date = DD.Date,
                Number = DD.Number,
                AccountHeadCode = DD.AccountHeadCode,
                AccountHeadName = DD.AccountHeadName,
                AccountingHeadId = DD.AccountingHeadId,
                Description = DD.Description,
                DebtorAmount = DD.DebtorAmount,
                CreditorAmount = DD.CreditorAmount,
                Remain = DD.DebtorAmount - DD.CreditorAmount,
            }).Select(DD => new ReportAllBooksWithAccountingheadIdDto
            {
                Date = DD.Date,
                Number = DD.Number,
                AccountHeadCode = DD.AccountHeadCode,
                AccountHeadName = DD.AccountHeadName,
                AccountingHeadId = DD.AccountingHeadId,
                Description = DD.Description,
                DebtorAmount = DD.DebtorAmount,
                CreditorAmount = DD.CreditorAmount,
                Remain = DD.Remain < 0 ? DD.Remain * (-1) : DD.Remain,
                State = DD.Remain > 0 ? "بس" : "بد"
            }).OrderBy(x => x.AccountHeadCode).AsQueryable();


        PersianCalendar pc = new PersianCalendar();

        qryDocumentDetails = qryDocumentDetails.Where(x => x.Date >= Request.FromDate);
        if (Request.ToDate != null)
            qryDocumentDetails = qryDocumentDetails.Where(x => x.Date < Request.ToDate);


        lstDocumentDetails = qryDocumentDetails.ToList();
        foreach (var item in lstDocumentDetails)
        {
            if (item.Date.ToString() != "0001-01-01T00:00:00")
            {
                item.Month = pc.GetMonth(item.Date);
                item.Day = pc.GetDayOfMonth(item.Date);
            }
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

        //lstDocumentDetailsForGetSumAmount = qryDocumentDetails.ToPaged(1, (Request.Page - 1) * Request.PageSize, out rowsCount1).ToList();
        //dAllDebtorAmount = lstDocumentDetailsForGetSumAmount.Sum(x => x.DebtorAmount);
        //dAllCreditorAmount = lstDocumentDetailsForGetSumAmount.Sum(x => x.CreditorAmount);
    }
    else
    {
        var qryDocumentDetails = _context.DocumentDetailses
           .GroupBy(D => new
           {
               //D.Document.ID,
               D.Document.Date,
               D.Document.Number,
               D.Document.Comment,
               D.AccountingHead.Code,
               D.AccountingHead.Name,
               D.AccountingHeadId
           })
           .Select(DD => new ReportAllBooksWithAccountingheadIdDto
           {
               Date = DD.Key.Date,
               Number = DD.Key.Number,
               AccountHeadCode = DD.Key.Code,
               AccountHeadName = DD.Key.Name,
               AccountingHeadId = DD.Key.AccountingHeadId,
               Description = DD.Key.Comment,
               DebtorAmount = DD.Sum(x => x.DebtorAmount),
               CreditorAmount = DD.Sum(x => x.CreditorAmount),
           }).Select(DD => new ReportAllBooksWithAccountingheadIdDto
           {
               Date = DD.Date,
               Number = DD.Number,
               AccountHeadCode = DD.AccountHeadCode,
               AccountHeadName = DD.AccountHeadName,
               AccountingHeadId = DD.AccountingHeadId,
               Description = DD.Description,
               DebtorAmount = DD.DebtorAmount,
               CreditorAmount = DD.CreditorAmount,
               Remain = DD.DebtorAmount - DD.CreditorAmount,
           }).Select(DD => new ReportAllBooksWithAccountingheadIdDto
           {
               Date = DD.Date,
               Number = DD.Number,
               AccountHeadCode = DD.AccountHeadCode,
               AccountHeadName = DD.AccountHeadName,
               AccountingHeadId = DD.AccountingHeadId,
               Description = DD.Description,
               DebtorAmount = DD.DebtorAmount,
               CreditorAmount = DD.CreditorAmount,
               Remain = DD.Remain < 0 ? DD.Remain * (-1) : DD.Remain,
               State = DD.Remain > 0 ? "بد" : "بس"
           }).OrderBy(x => x.AccountHeadCode).AsQueryable();

        PersianCalendar pc = new PersianCalendar();

        qryDocumentDetails = qryDocumentDetails.Where(x => x.Date >= Request.FromDate);
        if (Request.ToDate != null)
            qryDocumentDetails = qryDocumentDetails.Where(x => x.Date < Request.ToDate);


        lstDocumentDetails = qryDocumentDetails.ToList();
        foreach (var item in lstDocumentDetails)
        {
            if (item.Date.ToString() != "0001-01-01T00:00:00")
            {
                item.Month = pc.GetMonth(item.Date);
                item.Day = pc.GetDayOfMonth(item.Date);
            }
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

        //lstDocumentDetailsForGetSumAmount = qryDocumentDetails.ToPaged(1, (Request.Page - 1) * Request.PageSize, out rowsCount1).ToList();
        //dAllDebtorAmount = lstDocumentDetailsForGetSumAmount.Sum(x => x.DebtorAmount);
        //dAllCreditorAmount = lstDocumentDetailsForGetSumAmount.Sum(x => x.CreditorAmount);
    }

    ReportGetAllBooksWithAccountingheadIdDto Result = new ReportGetAllBooksWithAccountingheadIdDto
    {
        lstAllBooksWithAccountingheadId = lstDocumentDetails,
        AllCreditorAmount = dAllCreditorAmount,
        AllDebtorAmount = dAllDebtorAmount
    };

    string strMessage = "the list was return correctly";
    return new ResultDto<List<ReportAllBooksWithAccountingheadIdDto>>()
    {
        IsSuccess = true,
        Message = strMessage,
        Data = lstDocumentDetails,
        ListCount = rowsCount
    };
}
}

public class RequestReportAllBooksWithAccountingheadIdDto
{
    public Guid? AccountingHeadId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class ReportGetAllBooksWithAccountingheadIdDto
{
    public List<ReportAllBooksWithAccountingheadIdDto> lstAllBooksWithAccountingheadId { get; set; }
    public decimal AllDebtorAmount { get; set; }
    public decimal AllCreditorAmount { get; set; }

}

public class ReportAllBooksWithAccountingheadIdDto
{
    public DateTime Date { get; set; }
    public long row { get; set; }
    public int Day { get; set; }
    public int Month { get; set; }
    public long Number { get; set; }
    public string AccountHeadCode { get; set; }
    public string AccountHeadName { get; set; }
    public string Description { get; set; }
    public decimal DebtorAmount { get; set; }
    public decimal CreditorAmount { get; set; }
    public decimal Remain { get; set; }
    public Guid AccountingHeadId { get; set; }
    public string ParentName { get; set; }
    public string State { get; set; }
}
