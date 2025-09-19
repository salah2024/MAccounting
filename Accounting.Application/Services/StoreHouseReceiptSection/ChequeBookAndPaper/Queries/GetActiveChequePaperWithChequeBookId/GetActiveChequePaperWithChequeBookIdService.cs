using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetActiveChequePaperWithChequeBookId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetActiveChequePaperWithChequeBookId;

public class GetActiveChequePaperWithChequeBookIdService : IGetActiveChequePaperWithChequeBookIdService
{
    private IDataBaseContext _context;

    public GetActiveChequePaperWithChequeBookIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetActiveChequePaperWithChequeBookIdDto> GetActiveChequePaperWithChequeBookId(RequesGetActiveChequePaperWithChequeBookIdDto request)
    {
        ResultGetActiveChequePaperWithChequeBookIdDto? StorehouseReceiptChequePaper =
            _context.ChequePapers
                .Include(x => x.ChequeBook).OrderBy(x => x.SerialNumber)
                .Where(x => x.ChequeBookId == request.ChequeBookId && x.Status.Name.ToLower() == "notissued")
                .Select(item => new ResultGetActiveChequePaperWithChequeBookIdDto
                {
                    ChequePaperId = item.ID,
                    SerialNumber = item.SerialNumber,
                    ShenaseSayadi = item.ShenaseSayadi
                }).FirstOrDefault();

        if (StorehouseReceiptChequePaper == null)
        {
            return new ResultDto<ResultGetActiveChequePaperWithChequeBookIdDto>()
            {
                IsSuccess = false,
                Message = "The Papers Of ChequeBook are finished",
                Data = new ResultGetActiveChequePaperWithChequeBookIdDto(),
                ListCount = 0
            };
        }

        return new ResultDto<ResultGetActiveChequePaperWithChequeBookIdDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = StorehouseReceiptChequePaper,
            ListCount = 0
        };
    }
}