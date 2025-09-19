using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.StoreGetProductModelStockWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetProductModelStockWithId;

public class StoreGetProductModelStockWithIdService : IStoreGetProductModelStockWithIdService
{
    private readonly IDataBaseContext _context;

    public StoreGetProductModelStockWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetProductModelStockWithIdDto> GetProductModelStockWithId(RequestGetProductModelStockWithIdDto Request)
    {
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name == "ku-IR").FirstOrDefault().ID;
        ResultGetProductModelStockWithIdDto ProductModelStock =
            _context.ProductModelStocks.Where(x => x.ID == Request.ProductModelStockId)
                .Select(PMS=>new ResultGetProductModelStockWithIdDto
                {
                    CategoryName = PMS.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        PMS.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        PMS.ProductModel.Product.Category.Name,
                    ProductName = PMS.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        PMS.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        PMS.ProductModel.Product.Name,
                    ProductModelName = PMS.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        PMS.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        PMS.ProductModel.Name.ToLower() == "withoutmodel" ? "" : PMS.ProductModel.Name,
                    ProductModelId = PMS.ProductModelId,
                    StorehouseId = PMS.StorehouseId,
                    ProductDate = PMS.ProductDate,
                    ExpireDate = PMS.ExpireDate,
                    SellPrice = PMS.MainSellPrice,
                    StockCount = PMS.StockCount,
                    lstPropertySubProperty = PMS.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                }).FirstOrDefault();
        return new ResultDto<ResultGetProductModelStockWithIdDto>
        {
            Data = ProductModelStock,
            IsSuccess = true,
            ListCount = 1,
            Message = "The record found"
        };
    }
}