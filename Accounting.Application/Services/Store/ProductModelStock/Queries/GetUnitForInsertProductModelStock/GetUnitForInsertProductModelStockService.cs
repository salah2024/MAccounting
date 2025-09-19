using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetUnitForInsertProductModelStock;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetUnitForInsertProductModelStock;

public class GetUnitForInsertProductModelStockService: IGetUnitForInsertProductModelStockService
{
    private readonly IDataBaseContext _context;
    public GetUnitForInsertProductModelStockService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultUnitForInsertProductModelStockDto>> 
        GetUnitForInsertProductModelStock(RequestUnitForInsertProductModelStockDto Request,string LangId)
    {
        Guid LanguageId = Guid.Parse(LangId);
        var UnitsForPMSHReceiptValues =
            _context.ProductModelUnits.Include(x=>x.BaseInfo).ThenInclude(x=>x.BaseInfoTranslates)
                .Where(x => x.ProductModelId == Request.ProductModelId && x.IsActive == true)
                .OrderBy(x => x.Level).Select(p => new ResultUnitForInsertProductModelStockDto
                {
                    NumIncludedFromPreviousLevel = p.Count,
                    Level = p.Level,
                    UnitId = p.UnitId,
                    UnitName = p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        p.BaseInfo.Name,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultUnitForInsertProductModelStockDto>>()
        {
            Data = UnitsForPMSHReceiptValues,
            IsSuccess = true,
            Message = strMessage,
            ListCount = UnitsForPMSHReceiptValues.Count
        };
    }
}