using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.StoreGetUnitForInsertProductModelStockOff;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetUnitForInsertProductModelStockOff;

public class StoreGetUnitForInsertProductModelStockOffService: IStoreGetUnitForInsertProductModelStockOffService
{
    private readonly IDataBaseContext _context;
    public StoreGetUnitForInsertProductModelStockOffService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultUnitsForInsertProductModelStockOffDto> GetUnitForInsertProductModelStockOff(RequestUnitsForInsertProductModelStockOffDto Request)
    {
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name == "ku-IR").FirstOrDefault().ID;
        var UnitsForPMSHReceiptValues =
            _context.ProductModelUnits
                .Where(x => x.ProductModelId == Request.ProductModelId && x.IsActive == true)
                .OrderByDescending(x => x.Level).Select(p => new ResultUnitsForInsertProductModelStockOffDto
                {
                    NumIncludedFromPreviousLevel = p.Count,
                    Level = p.Level,
                    UnitId = p.UnitId,
                    UnitName = p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        p.BaseInfo.Name,
                }).FirstOrDefault();
        string strMessage = "The list was returned correctly";
        return new ResultDto<ResultUnitsForInsertProductModelStockOffDto>()
        {
            Data = UnitsForPMSHReceiptValues,
            IsSuccess = true,
            Message = strMessage,
            ListCount = 1
        };
    }

}