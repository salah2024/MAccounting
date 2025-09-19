using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetStorehouseReceiptPayingType;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetStorehouseReceiptPayingType;



public class GetStorehouseReceiptPayingTypeService : IGetStorehouseReceiptPayingTypeService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetStorehouseReceiptPayingTypeService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetStorehouseReceiptPayingTypeDto>> GetStorehouseReceiptPayingType(ResultGetTokenDto resultGetTokenDto)
    {
        var LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "storehousereceiptpayingtype")
            .Select(x => new ResultGetStorehouseReceiptPayingTypeDto()
            {
                Id = x.ID,
                Name = x.Name,
                ShowName = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
                Order = x.Order
            }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultGetStorehouseReceiptPayingTypeDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}