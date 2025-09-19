using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.UpdateCarryPriceProductModelSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.StoreHouseReceipt;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.UpdateCarryPriceProductModelSHR;

public class UpdateCarryPriceProductModelSHRService : IUpdateCarryPriceProductModelSHRService
{
    private IDataBaseContext _context;
    private readonly IDateTimeService _dateTimeService;
    private readonly DateTime now;

    public UpdateCarryPriceProductModelSHRService(
        IDataBaseContext context,
        IDateTimeService dateTimeService)
    {
            _context = context;
            _dateTimeService = dateTimeService;
            now = _dateTimeService.GetDateTimeNow();
        }
    public ResultDto UpdateCarryPriceProductModelSHR(UpdateCarryPriceProductModelSHRFrm request)
    {
            clsStoreHouseReceipt? storeHouseReceipt = _context.StoreHouseReceipts.Where(x => x.ID == request.StorehouseReceiptId).FirstOrDefault();

            if (storeHouseReceipt != null)
            {
                if (request.AllCarryPrice != 0)
                {
                    storeHouseReceipt.CarryPrice = request.AllCarryPrice;
                }

                decimal carryPrice = request.AllCarryPrice;
                decimal? AllRequestCarryPrice = request.lstCarryPriceProductModelSHR.Sum(x => x.CarryPrice);
                if (AllRequestCarryPrice > carryPrice)
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "Sending CarryPrice Must Less Than StoreHouseReceipt CarryPrice"
                    };
                }
                List<Guid> lstProductModelId = request.lstCarryPriceProductModelSHR.Select(x => x.ProductModelSHRId).ToList();
                var lstCurrentProductModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts.Where(x => lstProductModelId.Contains(x.ID)).ToList();
                foreach (var item in lstCurrentProductModelStoreHouseReceipt)
                {
                    item.CarryPrice = request.lstCarryPriceProductModelSHR.Where(x => x.ProductModelSHRId == item.ID).FirstOrDefault().CarryPrice;
                    item.UpdateDateTime = now;
                }
                _context.SaveChanges();

                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = ConstantKeys.UpdateDoneSuccessfully// "Update was successful"
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = ConstantKeys.RecordNotFound//"The StoreHouseReceipt Not Found"
                };
            }
        }
}