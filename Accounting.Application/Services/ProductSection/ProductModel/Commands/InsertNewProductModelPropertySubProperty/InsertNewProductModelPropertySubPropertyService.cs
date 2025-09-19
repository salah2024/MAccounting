using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.InsertNewProductModelPropertySubProperty;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.PropertySubProperty;
using Accounting.Domain.Entities.StoreHouseReceipt;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModelPropertySubProperty;

public class InsertNewProductModelPropertySubPropertyService : IInsertNewProductModelPropertySubPropertyService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewProductModelPropertySubPropertyService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto InsertNewProductModelPropertySubProperty(RequestInsertPropertySubPropertyInProductModelDto request)
    {
        List<clsProductModelPropertySubProperty> currentProductModelPropertySubProperty = _context.ProductModelPropertySubProperties
            .Where(x => x.ProductModelId == request.ProductModelId).ToList();

        List<clsProductModelStoreHouseReceiptPropertySubProperty> ProductModelStoreHouseReceiptPropertySubProperty =
            _context.ProductModelStoreHouseReceiptPropertySubProperties.Include(x => x.ProductModelStoreHouseReceipt)
            .Include(x => x.PropertySubProperty)
            .Where(x => x.ProductModelStoreHouseReceipt.ProductModelId == request.ProductModelId).ToList();

        List<Guid> lstPMSHRPS = ProductModelStoreHouseReceiptPropertySubProperty.Select(x => x.PropertySubPropertyId).ToList();

        bool blnCheck = false;
        foreach (var item in currentProductModelPropertySubProperty)
        {
            //بررسی اینکه پراپرتی که قرار است حذف شود در محصولات حواله انبار استفاده شده است
            bool blnContain = lstPMSHRPS.Contains(item.PropertySubPropertyId);
            if (blnContain)
            {
                blnCheck = true;
                break;
            }
            item.IsDeleted = true;
            item.RemoveDateTime = DateTime.Now;
        }

        if (blnCheck)
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "the property used in storehousereceipt",
            };
        }

        Guid ProductModelId = request.ProductModelId;
        foreach (var item in request.lstPropertyIds)
        {
            Guid propertyId = item.PropertyId;
            foreach (var subPropertyId in item.lstSubPropertyIds)
            {
                clsPropertySubProperty PropertySubProperty = _context.PropertySubProperties
                    .Where(x => x.PropertyId == propertyId && x.SubPropertyId == subPropertyId).FirstOrDefault();
                if (PropertySubProperty != null)
                {
                    clsProductModelPropertySubProperty productModelPropertySubProperty = new clsProductModelPropertySubProperty
                    {
                        ProductModelId = ProductModelId,
                        PropertySubPropertyId = PropertySubProperty.ID,
                    };
                    _context.ProductModelPropertySubProperties.Add(productModelPropertySubProperty);
                }
            }
        }
        _context.SaveChanges();

        return new ResultDto()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
        };
    }
}