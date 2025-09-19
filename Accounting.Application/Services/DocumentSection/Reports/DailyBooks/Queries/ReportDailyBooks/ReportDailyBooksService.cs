using Accounting.Application.Interface.DocumentSection.Reports.DailyBooks.Queries.ReportDailyBooks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Http;
using System.Globalization;

namespace Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.ReportDailyBooks;

public class ReportDailyBooksService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IReportDailyBooksService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public ResultDto<List<ResultDocumentDetailsForDailyBooksDto>> ReportDailyBooks(RequestReportDailyBooksDto Request)
    {
        var qryDocumentDetails = _context.DocumentDetailses.Select(Doc => new ResultDocumentDetailsForDailyBooksDto
        {
            Date = Doc.Document.Date,
            Number = Doc.Document.Number,
            Comment = Doc.Document.Comment,
            AccountHeadCode = Doc.AccountingHead.Code,
            AccountHeadName = Doc.AccountingHead.Name,
            DebtorAmount = Doc.DebtorAmount,
            CreditorAmount = Doc.CreditorAmount,
            Remain = Doc.CreditorAmount - Doc.DebtorAmount,
            Description = Doc.Description,
            FullName = Doc.UserInfo.FirstName + " " + Doc.UserInfo.LastName
        }).OrderBy(x => x.Number).AsQueryable();

        qryDocumentDetails = qryDocumentDetails.Where(x => x.Date >= Request.FromDate);
        if (Request.ToDate != null)
            qryDocumentDetails = qryDocumentDetails.Where(x => x.Date < Request.ToDate);
        List<ResultDocumentDetailsForDailyBooksDto> lstDocumentDetails = qryDocumentDetails.ToList();

        PersianCalendar pc = new PersianCalendar();

        foreach (var item in lstDocumentDetails)
        {
            if (item.Date.ToString() != "0001-01-01T00:00:00")
            {
                item.Month = pc.GetMonth(item.Date);
                item.Day = pc.GetDayOfMonth(item.Date);
            }
        }

        string strMessage = ConstantKeys.ListMessageCorrectly; //"the list was return correctly";
        return new ResultDto<List<ResultDocumentDetailsForDailyBooksDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstDocumentDetails,
            ListCount = lstDocumentDetails.Count
        };
    }
}