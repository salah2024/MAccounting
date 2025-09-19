using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.StoreGetValueTypeForProductModelStockOff;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetValueTypeForProductModelStockOff;

public class StoreGetValueTypeForProductModelStockOffService : IStoreGetValueTypeForProductModelStockOffService
{
    private readonly IDataBaseContext _context;
    public StoreGetValueTypeForProductModelStockOffService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultValueTypeForProductModelStockOffDto>> GetValueTypeForProductModelStockOff()
    {
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name == "ku-IR").FirstOrDefault().ID;
        List<ResultValueTypeForProductModelStockOffDto> ValueType =
            _context.BaseInfos.Where(x => x.BaseInfoType.Name.ToLower() == "currencyorpercenttype")
                .Select(p => new ResultValueTypeForProductModelStockOffDto()
                {
                    Id = p.ID,
                    Name = p.Name,
                    ShowName = p.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        p.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : p.Name,
                    Order = p.Order
                }).OrderBy(x => x.Order).ToList();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultValueTypeForProductModelStockOffDto>>()
        {
            Data = ValueType,
            IsSuccess = true,
            Message = strMessage,
            ListCount = ValueType.Count
        };
    }
}