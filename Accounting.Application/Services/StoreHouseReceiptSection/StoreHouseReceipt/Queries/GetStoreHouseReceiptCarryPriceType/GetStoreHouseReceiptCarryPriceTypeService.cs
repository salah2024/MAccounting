using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCarryPriceType;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCarryPriceType;

public class GetStoreHouseReceiptCarryPriceTypeService : IGetStoreHouseReceiptCarryPriceTypeService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;

    public GetStoreHouseReceiptCarryPriceTypeService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    public ResultDto<List<ResultGetStoreHouseReceiptCarryPriceTypeDto>> GetStoreHouseReceiptCarryPriceType()
    {
        Guid gCurrentUserId = _httpContextAccessor.HttpContext.GetLoggedInUserId(); //Guid.Parse(resultGetTokenDto.UserId);
        DateTime dateTimeNow = _dateTimeService.GetDateTimeNow();
        Guid LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

        //var LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "carrypricetype").Select(x => new ResultGetStoreHouseReceiptCarryPriceTypeDto()
        {
            Id = x.ID,
            Name = x.Name,
            ShowName = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                   x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
            Order = x.Order,
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultGetStoreHouseReceiptCarryPriceTypeDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}