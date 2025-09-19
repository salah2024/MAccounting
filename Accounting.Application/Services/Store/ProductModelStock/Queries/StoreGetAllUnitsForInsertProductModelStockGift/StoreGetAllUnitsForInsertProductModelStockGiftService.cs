using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.StoreGetAllUnitsForInsertProductModelStockGift;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetAllUnitsForInsertProductModelStockGift;



public class StoreGetAllUnitsForInsertProductModelStockGiftService: IStoreGetAllUnitsForInsertProductModelStockGiftService
{
    private readonly IDataBaseContext _context;
    public StoreGetAllUnitsForInsertProductModelStockGiftService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultUnitsForInsertProductModelStockGiftsDto>> GetAllUnitsForInsertProductModelStockGift(RequestUnitsForInsertProductModelStockGiftsDto Request)
    {
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name == "ku-IR").FirstOrDefault().ID;
        var UnitsForPMSHReceiptValues =
            _context.ProductModelUnits.Include(x=>x.BaseInfo).ThenInclude(x=>x.BaseInfoTranslates)
                .Where(x => x.ProductModelId == Request.ProductModelId && x.IsActive == true)
                .OrderBy(x => x.Level).Select(p => new ResultUnitsForInsertProductModelStockGiftsDto
                {
                    NumIncludedFromPreviousLevel = p.Count,
                    Level = p.Level,
                    UnitId = p.UnitId,
                    UnitName = p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        p.BaseInfo.Name,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultUnitsForInsertProductModelStockGiftsDto>>()
        {
            Data = UnitsForPMSHReceiptValues,
            IsSuccess = true,
            Message = strMessage,
            ListCount = 1
        };
    }
}