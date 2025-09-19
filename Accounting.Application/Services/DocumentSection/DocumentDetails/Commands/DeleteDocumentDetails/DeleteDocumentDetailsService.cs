using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Commands.DeleteDocumentDetails;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Commands.DeleteDocumentDetails;

public class DeleteDocumentDetailsService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteDocumentDetailsService
{
    private IDataBaseContext _context = context;
    //private IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    //private IDateTimeService _dateTimeService = dateTimeService;
    private DateTime _now = dateTimeService.GetDateTimeNow();
    private Guid? UserId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;

    public async Task<ResultDto> DeleteDocumentDetails(RequestDeleteDocumentDetailsDto request)
    {
        var result = await _context.DocumentDetailses.FirstOrDefaultAsync(c => c.ID == request.DocumentDetailsId);
        if (result != null)
        {
            string strMessage = "";
            bool blnCheck = false;

            List<clsSellFactorDocumentDetails> lstSellFactorDocumentDetails = await
                _context.SellFactorDocumentDetailses.Where(x => x.DocumentDetailsId == result.ID).ToListAsync();

            if (lstSellFactorDocumentDetails.Count != 0)
            {
                strMessage += " SellFactor ";
                blnCheck = true;
            }

            //foreach (var item in lstSellFactorDocumentDetails)
            //{
            //    item.IsDeleted = true;
            //    item.DeleterId = UserId;
            //    item.RemoveDateTime = _now;
            //}

            List<clsStorehouseReceiptDocumentDetails> lstStorehouseReceiptDocumentDetails = await
                _context.StorehouseReceiptDocumentDetailses.Where(x => x.DocumentDetailsId == result.ID).ToListAsync();
            if (lstStorehouseReceiptDocumentDetails.Count != 0)
            {
                strMessage += " StorehouseReceipt ";
                blnCheck = true;
            }

            //foreach (var item in lstStorehouseReceiptDocumentDetails)
            //{
            //    item.IsDeleted = true;
            //    item.DeleterId = UserId;
            //    item.RemoveDateTime = _now;
            //}

            List<clsSellFactorPaied> lstSellFactorPaied = await
                _context.SellFactorPaieds.Where(x => x.DocumentDetailsId == result.ID).ToListAsync();
            if (lstSellFactorPaied.Count != 0)
            {
                strMessage += " Paied ";
                blnCheck = true;
            }

            //foreach (var item in lstSellFactorPaied)
            //{
            //    item.IsDeleted = true;
            //    item.DeleterId = UserId;
            //    item.RemoveDateTime = _now;
            //}

            if (blnCheck)
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "can not delete this record, has record in " + strMessage
                };
            }

            result.IsDeleted = true;
            result.DeleterId = UserId;
            result.RemoveDateTime = _now;
            await _context.SaveChangesAsync();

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