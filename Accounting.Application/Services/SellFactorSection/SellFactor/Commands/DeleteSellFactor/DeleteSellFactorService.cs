using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.DeleteSellFactor;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Commands.DeleteSellFactor;

public class DeleteSellFactorService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IDeleteSellFactorService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;

    public async Task<ResultDto> DeleteSellFactor(RequestDeleteSellFactorDto request)
    {
        clsSellFactor? result = await _context.SellFactors.FirstOrDefaultAsync(c => c.ID == request.SellFactorId);
        if (result != null)
        {
            bool FixConfirm = result.Confirm == null ? false : result.Confirm.Value;
            if (FixConfirm)
            {
                ///در صورتی که فاکتور تایید شده باشد، محصولات داخل فاکتور از موجودی انبار کم شده است و سند حسابداری برای این فاکتور ثبت شده است
                ///پس بایستی محصولات به انبار برگشت داده شود، و اسناد حسابداری حذف گردد
                List<clsProductModelStockSellFactor> lstPMSSF = await _context.ProductModelStockSellFactors.Include(x => x.ProductModelStock)
                    .Where(x => x.SellFactorId == request.SellFactorId).ToListAsync();
                foreach (var item in lstPMSSF)
                {
                    //میزان کالا به انبار اضافه میشود
                    item.ProductModelStock.StockCount += item.Count;
                    clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
                    {
                        ProductModelStockId = item.ProductModelStockId,
                        Confirm = true,
                        SourceId = item.SellFactorId,
                        Count = item.Count,
                        Type = ProductModelStockBuySellType.Return_Sell,
                    };
                    _context.ProductModelStockHistories.Add(productModelStockHistory);

                    item.IsDeleted = true;
                    item.RemoveDateTime = _now;
                    item.DeleterId = _userId;
                }

                clsDocument? currentDocument = await _context.Documents.FirstOrDefaultAsync(x => x.FactorCode == result.Code && x.factorType == FactorType.SellFactor);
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
                //return new ResultDto()
                //{
                //    IsSuccess = false,
                //    Message = ConstantKeys.RecordConfirmed
                //};
            }
            else
            {
                List<clsProductModelStockSellFactor> lstPMSSF = await _context.ProductModelStockSellFactors.Include(x => x.ProductModelStock)
                    .Where(x => x.SellFactorId == request.SellFactorId).ToListAsync();
                foreach (var item in lstPMSSF)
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
                Message = strMessage//حذف با موفقیت انجام شد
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