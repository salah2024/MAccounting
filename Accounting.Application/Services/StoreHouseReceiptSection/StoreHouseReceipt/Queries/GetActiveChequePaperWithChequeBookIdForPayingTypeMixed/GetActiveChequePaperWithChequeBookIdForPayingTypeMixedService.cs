using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetActiveChequePaperWithChequeBookIdForPayingTypeMixed;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetActiveChequePaperWithChequeBookIdForPayingTypeMixed;



public class GetActiveChequePaperWithChequeBookIdForPayingTypeMixedService : IGetActiveChequePaperWithChequeBookIdForPayingTypeMixedService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetActiveChequePaperWithChequeBookIdForPayingTypeMixedService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultGetActiveChequePaperWithChequeBookIdForPayingTypeMixedDto>
        GetActiveChequePaperWithChequeBookIdForPayingTypeMixed(RequesGetActiveChequePaperWithChequeBookIdForPayingTypeMixedDto request)
    {
        ResultGetActiveChequePaperWithChequeBookIdForPayingTypeMixedDto StorehouseReceiptChequePaper =
            _context.ChequePapers
                .Include(x => x.ChequeBook).OrderByDescending(x => x.SerialNumber)
                .Where(x => x.ChequeBookId == request.ChequeBookId && x.Status.Name.ToLower() == "notissued")
                .Select(item => new ResultGetActiveChequePaperWithChequeBookIdForPayingTypeMixedDto
                {
                    ChequePaperId = item.ID,
                    SerialNumber = item.SerialNumber,
                    ShenaseSayadi = item.ShenaseSayadi
                }).FirstOrDefault();
        if (StorehouseReceiptChequePaper == null)
        {
            return new ResultDto<ResultGetActiveChequePaperWithChequeBookIdForPayingTypeMixedDto>()
            {
                IsSuccess = false,
                Message = "The Papers Of ChequeBook are finished",
                Data = new ResultGetActiveChequePaperWithChequeBookIdForPayingTypeMixedDto(),
                ListCount = 0
            };
        }
        return new ResultDto<ResultGetActiveChequePaperWithChequeBookIdForPayingTypeMixedDto>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = StorehouseReceiptChequePaper,
            ListCount = 0
        };
    }
}