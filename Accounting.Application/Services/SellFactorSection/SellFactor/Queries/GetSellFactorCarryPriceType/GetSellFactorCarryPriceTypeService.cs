using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorCarryPriceType;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorCarryPriceType;

public class GetSellFactorCarryPriceTypeService : IGetSellFactorCarryPriceTypeService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;

    public GetSellFactorCarryPriceTypeService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    public ResultDto<List<ResultGetSellFactorCarryPriceTypeDto>> GetSellFactorCarryPriceType()
    {
        Guid gCurrentUserId = _httpContextAccessor.HttpContext.GetLoggedInUserId(); //Guid.Parse(resultGetTokenDto.UserId);
        DateTime dateTimeNow = _dateTimeService.GetDateTimeNow();
        Guid LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "carrypricetype").Select(x => new ResultGetSellFactorCarryPriceTypeDto()
        {
            Id = x.ID,
            Name = x.Name,
            ShowName = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                   x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
            Order = x.Order,
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultGetSellFactorCarryPriceTypeDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}

public class ResultGetSellFactorCarryPriceTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ShowName { get; set; }
    public int Order { get; set; }
}
