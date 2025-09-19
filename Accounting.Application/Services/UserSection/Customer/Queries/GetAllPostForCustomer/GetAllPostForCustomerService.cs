using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllPostForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.Customer.Queries.GetAllPostForCustomer;

public class GetAllPostForCustomerService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IGetAllPostForCustomerService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();


    public async Task<ResultDto<List<ResultGetAllPostForCustomerDto>>> GetAllPostForCustomer(ResultGetTokenDto reqFrm)
    {
        var languageId = Guid.Parse(reqFrm.LanguageId);
        List<ResultGetAllPostForCustomerDto> lstPostCustomer = await _context.BaseInfos.Include(x => x.BaseInfoType)
            .Where(x => x.BaseInfoType.Name.ToLower() == "PostInPlaceType").Select(p => new ResultGetAllPostForCustomerDto
            {
                PostName = p.BaseInfoTranslates.FirstOrDefault(b => b.LanguageId == languageId)!= null ?
                    p.BaseInfoTranslates.FirstOrDefault(b => b.LanguageId == languageId).Name : p.Name,
                PostId = p.ID,
            }).ToListAsync();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllPostForCustomerDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstPostCustomer,
        };
    }
}