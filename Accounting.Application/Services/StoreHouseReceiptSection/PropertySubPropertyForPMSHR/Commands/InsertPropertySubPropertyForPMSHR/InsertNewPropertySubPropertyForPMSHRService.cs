using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.InsertPropertySubPropertyForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Forms;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Domain.Entities.PropertySubProperty;
using Accounting.Domain.Entities.StoreHouseReceipt;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.InsertPropertySubPropertyForPMSHR;



public class InsertNewPropertySubPropertyForPMSHRService : IInsertNewPropertySubPropertyForPMSHRService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewPropertySubPropertyForPMSHRService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto InsertNewPropertySubPropertyForPMSHR(InsertNewPropertySubPropertyForPMSHRFrm reqFrm, ResultGetTokenDto resultGetTokenDto)
    {
        Guid gCurrentUserId = Guid.Parse(resultGetTokenDto.UserId);
        List<clsProductModelStoreHouseReceiptPropertySubProperty> lstCurrentPropertySubProperty =
            _context.ProductModelStoreHouseReceiptPropertySubProperties
                .Where(x => x.ProductModelStoreHouseReceiptId == reqFrm.ProductModelStoreHouseReceiptId).ToList();
        if (lstCurrentPropertySubProperty.Count != 0)
        {
            foreach (var item in lstCurrentPropertySubProperty)
            {
                item.IsDeleted = true;
                item.UpdateDateTime = DateTime.Now;
                item.DeleterId = gCurrentUserId;
            }
        }

        foreach (var item in reqFrm.lstPropertySubPropertyIds)
        {
            Guid propertyId = item.PropertyId;
            //Guid subPropertyId = item.SubPropertyId;
            foreach (var subPropertyId in item.lstSubPropertyIds)
            {
                clsPropertySubProperty PropertySubProperty = _context.PropertySubProperties
                    .Where(x => x.PropertyId == propertyId && x.SubPropertyId == subPropertyId).FirstOrDefault();
                if (PropertySubProperty != null)
                {
                    clsProductModelStoreHouseReceiptPropertySubProperty ProductModelStoreHouseReceiptPropertySubProperty =
                        new clsProductModelStoreHouseReceiptPropertySubProperty
                        {
                            ProductModelStoreHouseReceiptId = reqFrm.ProductModelStoreHouseReceiptId,
                            PropertySubPropertyId = PropertySubProperty.ID,
                            CreatorId = gCurrentUserId
                        };
                    _context.ProductModelStoreHouseReceiptPropertySubProperties.Add(ProductModelStoreHouseReceiptPropertySubProperty);
                }
            }
        }
        _context.SaveChanges();

        string strMessage = "insert was done correctly";
        return new ResultDto()
        {
            IsSuccess = true,
            Message = strMessage,
        };
    }
}