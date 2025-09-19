using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceipt;
using Accounting.Application.Services.Common.CheckPropertySubProperty;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceipt;

public class DeleteStoreHouseReceiptService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteStoreHouseReceiptService
{
    private IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();

    public async Task<ResultDto> DeleteStoreHouseReceipt(RequestDeleteStoreHouseReceiptsDto request)
    {
        var result = await _context.StoreHouseReceipts.FirstOrDefaultAsync(c => c.ID == request.StoreHouseReceiptsId);
        if (result != null)
        {
            bool FixConfirm = result.Confirm == null ? false : result.Confirm.Value;
            if (FixConfirm)
            {
                ///در صورتی که فاکتور تایید شده باشد، محصولات داخل فاکتور به موجودی انبار اضافه شده است و سند حسابداری برای این فاکتور ثبت شده است
                ///پس بایستی محصولات از انبار برگشت داده شود، و اسناد حسابداری حذف گردد
                List<clsProductModelStoreHouseReceipt> lstPMSR = await _context.ProductModelStoreHouseReceipts.Include(x => x.ProductModelStoreHouseReceiptPropertySubProperties)
                    .Where(x => x.StoreHouseReceiptId == request.StoreHouseReceiptsId).ToListAsync();

                List<Guid> lstPMIds = lstPMSR.Select(x => x.ProductModelId).ToList();

                List<clsProductModelStock> lstPMStock = await _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties)
                                                        .Where(x => lstPMIds.Contains(x.ProductModelId)).ToListAsync();

                foreach (var item in lstPMSR)
                {
                    clsProductModelStock productModelStock = new clsProductModelStock();
                    foreach (var Stock in lstPMStock)
                    {
                        if (item.ProductModelId == Stock.ProductModelId &&
                          item.ProductionDate == Stock.ProductDate &&
                          item.ExpireDate == Stock.ExpireDate &&
                          item.StorehouseId == Stock.StorehouseId &&
                          CheckPropertySubProperty.CheckProductModelPropertySubproperty(
                                      item.ProductModelStoreHouseReceiptPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                                      Stock.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList()))
                        {
                            productModelStock = Stock;
                            break;
                        }
                    }
                    //میزان کالا از انبار کم میشود
                    productModelStock.StockCount -= item.AllCount;
                    clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
                    {
                        ProductModelStockId = productModelStock.ID,
                        Confirm = true,
                        SourceId = item.StoreHouseReceiptId,
                        Count = item.AllCount,
                        Type = ProductModelStockBuySellType.Return_Buy,
                    };
                    _context.ProductModelStockHistories.Add(productModelStockHistory);

                    item.IsDeleted = true;
                    item.RemoveDateTime = _now;
                    item.DeleterId = _userId;
                }

                clsDocument? currentDocument = await _context.Documents.FirstOrDefaultAsync(x => x.FactorCode == result.Code && x.factorType == FactorType.StoreHouseReciept);
                //در صورتی که فاکتور سند داشته باشد
                if (currentDocument != null)
                {
                    List<clsDocumentDetails> lstdocumentDetails = await _context.DocumentDetailses.Where(x => x.DocumentId == currentDocument.ID).ToListAsync();
                    foreach (var item in lstdocumentDetails)
                    {
                        item.IsDeleted = true;
                        item.DeleterId = _userId;
                        item.RemoveDateTime = _now;
                    }

                    currentDocument.IsDeleted = true;
                    currentDocument.DeleterId = _userId;
                    currentDocument.RemoveDateTime = _now;
                }
            }
            else
            {
                List<clsProductModelStoreHouseReceipt> lstPM = await _context.ProductModelStoreHouseReceipts
                    .Where(x => x.StoreHouseReceiptId == request.StoreHouseReceiptsId).ToListAsync();
                foreach (var item in lstPM)
                {
                    item.IsDeleted = true;
                    item.RemoveDateTime = _now;
                    item.DeleterId = _userId;
                }
            }

            result.IsDeleted = true;
            result.RemoveDateTime = _now;
            result.DeleterId = _userId;
            _context.SaveChanges();

            string strMessage = ConstantKeys.DeleteDoneSuccessfully; //"Delete was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage //حذف با موفقیت انجام شد
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound; //"The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage//رکورد یافت نشد
            };
        }
    }
}