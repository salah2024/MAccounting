using Accounting.Application.Interface.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;

public class GetDailyBooksService : IGetDailyBooksService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GetDailyBooksService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public ResultDto<ResultGetDailyBooksDto> GetDailyBooks(RequestGetDailyBooksDto Request)
    {
        int rowsCount = 0;
        int rowsCount1 = 0;
        decimal dAllDebtorAmount = 0;
        decimal dAllCreditorAmount = 0;

        //var qryDocument = _context.DocumentDetailses
        //       .GroupBy(D => new
        //       {
        //           D.ID,
        //           D.Document.Date,
        //           D.Document.Number,
        //           D.Document.Comment,
        //           D.AccountingHead.Code,
        //           D.AccountingHead.Name,
        //           D.AccountingHeadId,
        //       })
        //       .Select(DD => new GetDailyBooksDto
        //       {
        //           Date = DD.Key.Date,
        //           Number = DD.Key.Number,
        //           AccountHeadCode = DD.Key.Code,
        //           AccountHeadName = DD.Key.Name,
        //           AccountingHeadId = DD.Key.AccountingHeadId,
        //           Description = DD.Key.Comment,
        //           lst = DD.Where(x => x.DocumentId == DD.Key.ID).Select(x => x.CreditorAmount).ToList()//.Sum(x=>x.CreditorAmount),
        //           //lstDocumentDetails = DD.Select(x => new DocumentDetailsForDailyBooksDto
        //           //{
        //           //    //AccountHeadCode = x.AccountingHead.Code,
        //           //    //AccountHeadName = x.AccountingHead.Name,
        //           //    DebtorAmount = x.DebtorAmount,
        //           //    //CreditorAmount = x.CreditorAmount,
        //           //    //Description = x.Description
        //           //}).ToList(),
        //       }).OrderBy(x => x.Number).AsQueryable();

        var qryDocument = _context.Documents.Select(Doc => new GetDailyBooksDto
        {
            Date = Doc.Date,
            Number = Doc.Number,
            Description = Doc.Comment,
            lstDocumentDetails = Doc.DocumentDetailses.Select(DocDetails => new DocumentDetailsForDailyBooksDto
            {
                AccountHeadCode = DocDetails.AccountingHead.Code,
                AccountHeadName = DocDetails.AccountingHead.Name,
                DebtorAmount = DocDetails.DebtorAmount,
                CreditorAmount = DocDetails.CreditorAmount,
                Description = DocDetails.Description
            }).ToList(),
        }).OrderBy(x => x.Number).AsQueryable();

        qryDocument = qryDocument.Where(x => x.Date >= Request.FromDate);
        if (Request.ToDate != null)
            qryDocument = qryDocument.Where(x => x.Date < Request.ToDate);

        List<GetDailyBooksDto> lstDocument = qryDocument.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        var qryDocumentDetails = _context.DocumentDetailses
                .Select(DD => new
                {
                    Date = DD.Document.Date,
                    Number = DD.Document.Number,
                    DebtorAmount = DD.DebtorAmount,
                    CreditorAmount = DD.CreditorAmount,
                }).OrderBy(x => x.Number).AsQueryable();

        qryDocumentDetails = qryDocumentDetails.Where(x => x.Date >= Request.FromDate);
        if (Request.ToDate != null)
            qryDocumentDetails = qryDocumentDetails.Where(x => x.Date < Request.ToDate);

        var lstDocumentDetails = qryDocumentDetails.ToPaged(1, (Request.Page - 1) * Request.PageSize, out rowsCount1).ToList();

        dAllDebtorAmount = lstDocumentDetails.Sum(x => x.DebtorAmount);
        dAllCreditorAmount = lstDocumentDetails.Sum(x => x.CreditorAmount);

        ResultGetDailyBooksDto Result = new ResultGetDailyBooksDto
        {
            AllCreditorAmount = dAllCreditorAmount,
            AllDebtorAmount = dAllDebtorAmount,
            lstGetDailyBooks = lstDocument
        };

        string strMessage = "the list was return correctly";
        return new ResultDto<ResultGetDailyBooksDto>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = Result,
            ListCount = rowsCount
        };
    }
}