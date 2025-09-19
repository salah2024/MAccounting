using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllPostForCustomer;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllPostForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllPostForCustomerIraq;

public class GetAllPostForCustomerIraqService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IGetAllPostForCustomerIraqService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();


    public async Task<ResultDto<List<ResultGetAllPostForCustomerIraqDto>>> GetAllPostForCustomerIraq(ResultGetTokenDto reqFrm)
    {
        var languageId = Guid.Parse(reqFrm.LanguageId);
        List<ResultGetAllPostForCustomerIraqDto> lstPostCustomer = await _context.BaseInfos.Include(x => x.BaseInfoType)
            .Where(x => x.BaseInfoType.Name.ToLower() == "PostInPlaceType").Select(p => new ResultGetAllPostForCustomerIraqDto
            {
                PostName = p.BaseInfoTranslates.FirstOrDefault(b => b.LanguageId == languageId)!= null ?
                    p.BaseInfoTranslates.FirstOrDefault(b => b.LanguageId == languageId).Name : p.Name,
                PostId = p.ID,
            }).ToListAsync();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllPostForCustomerIraqDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstPostCustomer,
        };
    }
}