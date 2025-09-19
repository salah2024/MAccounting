using Accounting.Application.Interface.DocumentSection.Reports.AllBooks.Queries.GetAccountingHeadForComboInReportsAllBook;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.GetAccountingHeadForComboInReportsAllBook;

public class GetAccountingHeadForComboInReportsAllBookService : IGetAccountingHeadForComboInReportsAllBookService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GetAccountingHeadForComboInReportsAllBookService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    public ResultDto<List<ResultGetAccountingHeadForComboInReportsAllBookDto>> GetAccountingHeadForComboInReportsAllBook()
    {
        Guid LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        int rowsCount = 0;
        List<ResultGetAccountingHeadForComboInReportsAllBookDto> lstAccountingHead = _context.AccountingHeads
            .Select(p => new ResultGetAccountingHeadForComboInReportsAllBookDto
            {
                Id = p.ID,
                ParentId = p.ParentId,
                Code = p.Code,
                Name = p.AccountingHeadTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       p.AccountingHeadTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : p.Name,
                IsPerson = p.IsPerson,
                IsNode = !(_context.AccountingHeads.Any(x => x.ParentId == p.ID) || p.ParentId == null),//بخش دوم بررسی بخاطر اینکه سرفصل انتخابی جزو حساب های اصلی نباشد
            }).ToList();
        List<ResultGetAccountingHeadForComboInReportsAllBookDto> lstAllBaseInfoes = new List<ResultGetAccountingHeadForComboInReportsAllBookDto>();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAccountingHeadForComboInReportsAllBookDto>>()
        {
            Data = lstAccountingHead,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}

public class ResultGetAccountingHeadForComboInReportsAllBookDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public bool IsPerson { get; set; }
    public bool IsNode { get; set; }
}
