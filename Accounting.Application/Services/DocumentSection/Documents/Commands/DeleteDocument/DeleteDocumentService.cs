using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.Documents.Commands.DeleteDocument;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DocumentSection.Documents.Commands.DeleteDocument;

public class DeleteDocumentService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteDocumentService
{
    private IDataBaseContext _context = context;
    //private IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    //private IDateTimeService _dateTimeService = dateTimeService;
    private Guid? UserId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;
    private DateTime _now = dateTimeService.GetDateTimeNow();

    public async Task<ResultDto> DeleteDocument(RequestDeleteDocumentDto request)
    {
        var result = await _context.Documents.FirstOrDefaultAsync(c => c.ID == request.DocumentId);
        if (result != null)
        {
            string strMessage = "";
            bool blnCheck = false;
            //در صورتی که سند با فاکتور خرید یا فروش ارتباط داشته باشد، نبایستی سند حذف گردد
            clsSellFactor? SellFactor = await _context.SellFactors.Where(x => x.DocumentNumber == result.Number).FirstOrDefaultAsync();
            clsStoreHouseReceipt? StoreHouseReceipt = await _context.StoreHouseReceipts.Where(x => x.DocumentNumber == result.Number).FirstOrDefaultAsync();
            if (SellFactor != null)
            {
                List<clsSellFactorDocumentDetails> lstSFDD = await _context.SellFactorDocumentDetailses.Where(x => x.SellFactorId == SellFactor.ID).ToListAsync();
                ///در صورتی که پرداختی برای فاکتور صورت گرفته باشد
                List<clsSellFactorPaied> lstSFP = await _context.SellFactorPaieds.Where(x => x.SellFactorId == SellFactor.ID).ToListAsync();

                if (lstSFDD.Count != 0)
                {
                    strMessage += " SellFactor ";
                    blnCheck = true;
                }

                if (lstSFP.Count != 0)
                {
                    strMessage += " SellFactor Paied ";
                    blnCheck = true;
                }

                //List<Guid> lstSFPId = lstSFP.Select(x => x.ID).ToList();
                //List<Guid> lstSFDDId = lstSFDD.Select(x => x.DocumentDetailsId).ToList();
                ////لیستی پرداختی فاکتور فروش نیز به لیست اسناد فاکتور فروش اضافه میگردد
                //lstSFDDId.AddRange(lstSFPId);
                /////بدست آوردن لیست مرتبط با اسناد ثبت شده فاکتور فروش و لیست پرداختی ها
                //List<clsDocumentDetails> lstdocumentDetails = _context.DocumentDetailses.Where(x => lstSFDDId.Contains(x.ID)).ToList();

                ////پرداختی های فاکتور فروش
                //foreach (var item in lstSFP)
                //{
                //    item.IsDeleted = true;
                //    item.DeleterId = UserId;
                //    item.RemoveDateTime = _now;
                //}
                ////
                //foreach (var item in lstSFDD)
                //{
                //    item.IsDeleted = true;
                //    item.DeleterId = UserId;
                //    item.RemoveDateTime = _now;
                //}

                ////کلیه اسناد مرتبط با فاکتور و همچنین پرداختی های فاکتور فروش حذف میگردند
                //foreach (var item in lstdocumentDetails)
                //{
                //    item.IsDeleted = true;
                //    item.RemoveDateTime = _now;
                //    item.DeleterId = UserId;
                //}
            }

            if (StoreHouseReceipt != null)
            {
                //blnHasFactor = true;
                List<clsStorehouseReceiptDocumentDetails> lstSHDD = await _context.StorehouseReceiptDocumentDetailses.Where(x => x.ID == StoreHouseReceipt.ID).ToListAsync();
                //List<Guid> lstSHDDId = lstSHDD.Select(x => x.DocumentDetailsId).ToList();
                ///بدست آوردن لیست مرتبط با اسناد ثبت شده حواله انبار
                //List<clsDocumentDetails> lstdocumentDetails = _context.DocumentDetailses.Where(x => lstSHDDId.Contains(x.ID)).ToList();

                if (lstSHDD.Count != 0)
                {
                    strMessage += " StorehouseReceipt ";
                    blnCheck = true;
                }

                //foreach (var item in lstSHDD)
                //{
                //    item.IsDeleted = true;
                //    item.DeleterId = UserId;
                //    item.RemoveDateTime = _now;
                //}

                //foreach (var item in lstdocumentDetails)
                //{
                //    item.IsDeleted = true;
                //    item.RemoveDateTime = _now;
                //    item.DeleterId = UserId;
                //}
            }

            if (!blnCheck)
            {
                List<clsDocumentDetails> lstDD = await _context.DocumentDetailses.Where(x => x.DocumentId == request.DocumentId).ToListAsync();
                foreach (var item in lstDD)
                {
                    item.IsDeleted = true;
                    item.DeleterId = UserId;
                    item.RemoveDateTime = _now;
                }
                result.IsDeleted = true;
                result.RemoveDateTime = _now;
                result.DeleterId = UserId;
                await _context.SaveChangesAsync();
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "can not delete this record, has record in " + strMessage
                };
            }

            return new ResultDto()
            {
                IsSuccess = true,
                Message = ConstantKeys.DeleteDoneSuccessfully //"Delete was successful"//حذف با موفقیت انجام شد
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound //"The record was not found"//رکورد یافت نشد
            };
        }
    }
}