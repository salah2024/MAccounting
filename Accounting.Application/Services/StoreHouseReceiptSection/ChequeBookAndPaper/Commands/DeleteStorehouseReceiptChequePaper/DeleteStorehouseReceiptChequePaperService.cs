using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.DeleteStorehouseReceiptChequePaper;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.DeleteStorehouseReceiptChequePaper;

public class DeleteStorehouseReceiptChequePaperService(IDataBaseContext context) : IDeleteStorehouseReceiptChequePaperService
{
    private IDataBaseContext _context= context;

    public async Task<ResultDto> DeleteStorehouseReceiptChequePaper(RequestDeleteStorehouseReceiptChequePaperDto request)
    {
        var StorehouseReceiptChequePaper = await _context.StorehouseReceiptChequePapers.FirstOrDefaultAsync(b => b.ID == request.StorehouseReceiptChequePaperId);
        if (StorehouseReceiptChequePaper != null)
        {
            StorehouseReceiptChequePaper.IsDeleted = true;
            StorehouseReceiptChequePaper.RemoveDateTime = DateTime.Now;
            await _context.SaveChangesAsync();
            string strMessage = ConstantKeys.DeleteDoneSuccessfully; //"Delete was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound;// "The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}