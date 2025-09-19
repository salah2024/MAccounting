using Accounting.Application.Interface.Common.GetAllOffType;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Common.GetAllOffType;

public class GetAllOffTypeService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllOffTypeService
{
    private IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();

    public async Task<ResultDto<List<ResultGetAllOffTypeDto>>> GetAllOffType()
    {
        var result = await _context.BaseInfos.Include(x => x.BaseInfoType)
            .Where(i => i.BaseInfoType.Name.ToLower() == "currencyorpercenttype").Select(item =>
                new ResultGetAllOffTypeDto()
                {
                    OffOnSellFactorTypeId = item.ID,
                    Name = item.Name,
                    ShowName = item.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? item.Name :
                        item.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                }).ToListAsync();

        return new ResultDto<List<ResultGetAllOffTypeDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, 
            Data = result
        };
    }
}