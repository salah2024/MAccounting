using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFWithSFRId;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFWithSFRId;

public class GetAllPMInsertedInSFWithSFRIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    : IGetAllPMInsertedInSFWithSFRIdService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public async Task<ResultDto<ResultGetSFRInSFWithSFRIdDto>> GetAllPMInsertedInSFWithSFRId(GetAllPMInsertedInSFWithSFRIdFrm request)
    {
        var result = await _context.SellFactorReturns.Include(x => x.productModelStockSellFactorReturns)
               .ThenInclude(x => x.ProductModelStockSellFactor).ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.ProductModel)
               .ThenInclude(x => x.Product).Where(x => x.ID == request.SellFactorReturnId)
               .Select(x => new ResultGetSFRInSFWithSFRIdDto
               {
                   Confirm = x.Confirm,
                   SellFactorId = x.SellFactorId,
                   lstPMIInSFR = x.productModelStockSellFactorReturns.Select(x => new ProductModelInsertedInSFWithSFRIdDto
                   {
                       ProductModelShowName = x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                           x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                           x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Product.Name + " - " +
                           (x.ProductModelStockSellFactor.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                           x.ProductModelStockSellFactor.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                           x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Name : ""),
                       ProductModelStockSellFactorId = x.ProductModelStockSellFactorId,
                       ReturnCount = x.ReturnCount,
                       AllCount = x.AllCount,
                       ProductDate = x.ProductModelStockSellFactor.ProductModelStock.ProductDate,
                       ExpireDate = x.ProductModelStockSellFactor.ProductModelStock.ExpireDate,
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
            foreach (var SFR in result.lstPMIInSFR)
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

            return new ResultDto<ResultGetSFRInSFWithSFRIdDto>
            {
                Data = result,
                IsSuccess = true,
                Message = ConstantKeys.ListMessageCorrectly
            };
        }
        else
        {
            return new ResultDto<ResultGetSFRInSFWithSFRIdDto>
            {
                Data = null,
                IsSuccess = false,
                Message = "list is empty"
            };
        }
    }
}
