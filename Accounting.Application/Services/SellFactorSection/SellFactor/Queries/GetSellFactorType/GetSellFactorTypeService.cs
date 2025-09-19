using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorType;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorType;

public class GetSellFactorTypeService : IGetSellFactorTypeService
{
    private IDataBaseContext _context;
    private IHttpContextAccessor _httpContextAccessor;

    public GetSellFactorTypeService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public ResultDto<List<ResultGetSellFactorTypeDto>> GetSellFactorType()
    {
        var LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();//Guid.Parse(resultGetTokenDto.LanguageId);
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "sellfactortype").Select(x => new ResultGetSellFactorTypeDto()
        {
            Id = x.ID,
            Name = x.Name,
            ShowName = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? x.Name :
                       x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name,
            Order = x.Order
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultGetSellFactorTypeDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}