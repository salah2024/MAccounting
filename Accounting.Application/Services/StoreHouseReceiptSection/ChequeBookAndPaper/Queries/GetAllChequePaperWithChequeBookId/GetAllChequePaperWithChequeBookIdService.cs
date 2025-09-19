using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequePaperWithChequeBookId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequePaperWithChequeBookId;

public class GetAllChequePaperWithChequeBookIdService(IDataBaseContext context) : IGetAllChequePaperWithChequeBookIdService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllChequePaperWithChequeBookIdDto>>> GetAllChequePaperWithChequeBookId(RequestGetAllChequePaperWithChequeBookIdDto request)
    {
        int rowsCount = 0;
        var qurGetAllChequePaper = _context.ChequePapers
            .Where(x => x.ChequeBookId == request.ChequeBookId).Select(x => new ResultGetAllChequePaperWithChequeBookIdDto()
            {
                Id = x.ID,
                SerialNumber = x.SerialNumber,
                ShenaseSayadi = x.ShenaseSayadi,
                StatusName = x.Status.Name,
            }).AsQueryable();

        var result = await qurGetAllChequePaper.ToListAsync();
        return new ResultDto<List<ResultGetAllChequePaperWithChequeBookIdDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = result,
            ListCount = rowsCount
        };
    }
}