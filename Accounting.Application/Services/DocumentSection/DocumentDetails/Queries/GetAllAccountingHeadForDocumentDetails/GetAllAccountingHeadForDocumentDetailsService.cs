using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetAllAccountingHeadForDocumentDetails;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllAccountingHeadForDocumentDetails;

public class GetAllAccountingHeadForDocumentDetailsService : IGetAllAccountingHeadForDocumentDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GetAllAccountingHeadForDocumentDetailsService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    public ResultDto<List<ResultGetAllAccountingHeadForDocumentDetailsDto>> GetAllAccountingHeadForDocumentDetails()
    {
        Guid LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        int rowsCount = 0;
        List<ResultGetAllAccountingHeadForDocumentDetailsDto> lstAccountingHead = _context.AccountingHeads
            .Select(p => new ResultGetAllAccountingHeadForDocumentDetailsDto
            {
                Id = p.ID,
                ParentId = p.ParentId,
                Code = p.Code,
                Name = p.AccountingHeadTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                   p.AccountingHeadTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : p.Name,
                IsPerson = p.IsPerson,
                IsNode = !(_context.AccountingHeads.Any(x => x.ParentId == p.ID) || p.ParentId == null),//بخش دوم بررسی بخاطر اینکه سرفصل انتخابی جزو حساب های اصلی نباشد
            }).ToList();
        List<ResultGetAllAccountingHeadForDocumentDetailsDto> lstAllBaseInfoes = new List<ResultGetAllAccountingHeadForDocumentDetailsDto>();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllAccountingHeadForDocumentDetailsDto>>()
        {
            Data = lstAccountingHead,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}