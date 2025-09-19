using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDoc;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDoc;

public class GetAllAccountingHeadForAutoDocService : IGetAllAccountingHeadForAutoDocService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GetAllAccountingHeadForAutoDocService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public ResultDto<List<ResultGetAllAccountingHeadForAutoDocDto>> GetAllAccountingHeadForAutoDoc()
    {
        var LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        List<ResultGetAllAccountingHeadForAutoDocDto> lstAH = _context.AccountingHeads.Select(x => new ResultGetAllAccountingHeadForAutoDocDto
        {
            Id = x.ID,
            Code = x.Code,
            Name = x.Name,
            ParentId = x.ParentId,
            IsNode = !_context.AccountingHeads.Any(xx => xx.ParentId == x.ID)
        }).ToList();

        return new ResultDto<List<ResultGetAllAccountingHeadForAutoDocDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstAH,
            ListCount = lstAH.Count()
        };
    }
}