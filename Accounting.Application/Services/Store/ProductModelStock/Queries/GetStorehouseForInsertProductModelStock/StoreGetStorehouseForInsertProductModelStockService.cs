using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetStorehouseForInsertProductModelStock;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetStorehouseForInsertProductModelStock;

public class StoreGetStorehouseForInsertProductModelStockService: IStoreGetStorehouseForInsertProductModelStockService
{
    private IDataBaseContext _context;

    public StoreGetStorehouseForInsertProductModelStockService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetStorehouseForInsertProductModelStockDto>> 
        GetStorehouseForInsertProductModelStock(RequestGetStorehouseForInsertProductModelStockDto Request)
    {
        List<ResultGetStorehouseForInsertProductModelStockDto> ProductModelStorehouses =
            _context.ProductModelStorehouses
                .Where(x => x.IsActive == true && x.ProductModelId == Request.ProductModelId)
                .Select(SH=>new ResultGetStorehouseForInsertProductModelStockDto
                {
                    StorehouseId = SH.StorehouseId,
                    StorehouseName = SH.Storehouse.Name,
                    IsNode = !SH.Storehouse.Children.Any(x => x.ParentId == SH.Storehouse.ID)
                }).ToList();

        return new ResultDto<List<ResultGetStorehouseForInsertProductModelStockDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = ProductModelStorehouses,
            ListCount = ProductModelStorehouses.Count()
        };
    }
}