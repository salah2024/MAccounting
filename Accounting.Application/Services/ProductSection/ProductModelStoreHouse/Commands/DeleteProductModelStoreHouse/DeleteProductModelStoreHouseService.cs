using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.DeleteProductModelStoreHouse;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.DeleteProductModelStoreHouse;

public class DeleteProductModelStoreHouseService : IDeleteProductModelStoreHouseService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public DeleteProductModelStoreHouseService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeleteProductModelStoreHouse(RequestDeleteProductModelStoreHouseDto request)
    {
        clsProductModelStorehouse currentProductModelStorehouse =
            _context.ProductModelStorehouses.FirstOrDefault(x => x.ID == request.Id);
        if (currentProductModelStorehouse != null)
        {
            bool blnCheckUseInProductModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts
                .Any(x => x.ProductModelId == currentProductModelStorehouse.ProductModelId && x.StorehouseId==currentProductModelStorehouse.StorehouseId);
            if (!blnCheckUseInProductModelStoreHouseReceipt)
            {
                currentProductModelStorehouse.IsDeleted = true;
                currentProductModelStorehouse.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "Delete was successful"
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "can not change,the item use in storehousereceipt"
                };
            }
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "No record found"
            };
        }
    }
}