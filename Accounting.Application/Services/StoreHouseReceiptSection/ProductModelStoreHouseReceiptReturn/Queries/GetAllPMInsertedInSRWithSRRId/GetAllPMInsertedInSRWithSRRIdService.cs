using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Forms;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInsertedInSRWithSRRId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInsertedInSRWithSRRId;

public class GetAllPMInsertedInSRWithSRRIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    : IGetAllPMInsertedInSRWithSRRIdService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public async Task<ResultDto<ResultGetSRRInSRWithSRRIdDto>> 
        GetAllPMInsertedInSRWithSRRId(GetAllPMInsertedInSRWithSRRIdFrm request)
    {
        var result = await _context.StoreHouseReceiptReturns.Include(x => x.productModelStoreHouseReceiptReturns)
           .ThenInclude(x => x.ProductModelStoreHouseReceipt).ThenInclude(x => x.ProductModel)
           .ThenInclude(x => x.Product).Where(x => x.StoreHouseReceiptId == request.StoreHouseReceiptId)
           .Select(x => new ResultGetSRRInSRWithSRRIdDto
           {
               Confirm = x.Confirm,
               StoreHouseReceiptId=x.StoreHouseReceiptId,
               lstPMIInSRR = x.productModelStoreHouseReceiptReturns.Select(x => new ProductModelInsertedInSRWithSRRIdDto
               {
                   ProductModelShowName = x.ProductModelStoreHouseReceipt.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.ProductModelStoreHouseReceipt.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                       x.ProductModelStoreHouseReceipt.ProductModel.Product.Name + " - " +
                       (x.ProductModelStoreHouseReceipt.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.ProductModelStoreHouseReceipt.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                       x.ProductModelStoreHouseReceipt.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModelStoreHouseReceipt.ProductModel.Name : ""),
                   ProductModelStoreHouseReceiptId = x.ProductModelStoreHouseReceiptId,
                   ReturnCount = x.ReturnCount,
                   AllCount = x.AllCount,
                   InsertDateTime = x.InsertDateTime,
                   ProductDate = x.ProductModelStoreHouseReceipt.ProductionDate,
                   ExpireDate = x.ProductModelStoreHouseReceipt.ExpireDate
               }).ToList()
           }).FirstOrDefaultAsync();

        if (result != null)
        {
            //List<clsSellFactorReturn> lstSellFactorReturn = await _context.SellFactorReturns.Where(x => x.ID == request.SellFactorReturnId).ToListAsync();
            //List<Guid> lstSFR = lstSellFactorReturn.Select(x => x.ID).ToList();
            //List<clsProductModelStockSellFactorReturn> lstPMSSFR = await _context.ProductModelStockSellFactorReturns.Where(x => lstSFR.Contains(x.SellFactorReturnId)).ToListAsync();

            //List<clsSellFactorReturn> lstSellFactorReturn = await _context.SellFactorReturns.OrderBy(x => x.InsertDateTime).Where(x => x.ID == request.SellFactorReturnId).ToListAsync();
            //List<Guid> lstSFR = lstSellFactorReturn.Select(x => x.ID).ToList();
            //List<clsProductModelStockSellFactorReturn> lstPMSSFR = await _context.ProductModelStockSellFactorReturns.Where(x => lstSFR.Contains(x.SellFactorReturnId)).ToListAsync();

            //List<ProductModelInsertedInSellFactorForSFRWithSFRIdDto> lstNewPMInserted = new List<ProductModelInsertedInSellFactorForSFRWithSFRIdDto>();
            //long SumReturnCount = 0;
            foreach (var SFR in result.lstPMIInSRR)
            {
                //long lngBeforeReturnCount = 0;
                //foreach (var _PMSSFR in lstPMSSFR)
                //{
                //    if (SFR.ProductModelStockSellFactorId == _PMSSFR.ProductModelStockSellFactorId)
                //    {
                //        lngBeforeReturnCount += _PMSSFR.ReturnCount;
                //        //break;
                //    }
                //}
                //SFR.AllCount -= SumReturnCount;
                SFR.RemainCount = SFR.AllCount - SFR.ReturnCount;
                //SumReturnCount += SFR.ReturnCount;
                //lstNewPMInserted.Add(SFR);
            }

            return new ResultDto<ResultGetSRRInSRWithSRRIdDto>
            {
                Data = result,
                IsSuccess = true,
                Message = ConstantKeys.ListMessageCorrectly
            };
        }
        else
        {
            return new ResultDto<ResultGetSRRInSRWithSRRIdDto>
            {
                Data = null,
                IsSuccess = false,
                Message = "list is empty"
            };
        }
    }
}

