using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptValueType;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptValueType;



public class GetStoreHouseReceiptValueTypeService : IGetStoreHouseReceiptValueTypeService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetStoreHouseReceiptValueTypeService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetStoreHouseReceiptValueTypeDto>> GetStoreHouseReceiptValueType(ResultGetTokenDto resultGetTokenDto)
    {
        var LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "currencyorpercenttype")
                .Select(x => new ResultGetStoreHouseReceiptValueTypeDto()
                {
                    Id = x.ID,
                    Name = x.Name,
                    ShowName = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                           x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
                    Order = x.Order,
                }).OrderBy(x => x.Order).ToList();
        return new ResultDto<List<ResultGetStoreHouseReceiptValueTypeDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}