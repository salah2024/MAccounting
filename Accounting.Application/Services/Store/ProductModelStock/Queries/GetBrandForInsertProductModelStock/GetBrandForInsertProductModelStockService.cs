using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetBrandForInsertProductModelStock;
using Accounting.Application.Services.ProductSection.Product.Queries.GetBrandsForProductInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetBrandForInsertProductModelStock;

public class GetBrandForInsertProductModelStockService : IGetBrandForInsertProductModelStockService
{
    private IDataBaseContext _context;
    public GetBrandForInsertProductModelStockService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultBrandsForProductInsertDto>> GetBrandForInsertProductModelStock()
    {
        var BrandInfo = _context.Brands.Select(x => new ResultBrandsForProductInsertDto()
        {
            Id = x.ID,
            Name = x.Name,
            //x.BrandTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
            //    x.BrandTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault().Name :
                    
            Order = x.Order
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultBrandsForProductInsertDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BrandInfo,
            ListCount = BrandInfo.Count()
        };
    }
}