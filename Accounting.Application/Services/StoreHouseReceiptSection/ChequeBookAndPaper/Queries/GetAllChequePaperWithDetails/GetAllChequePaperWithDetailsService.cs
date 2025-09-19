using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequePaperWithDetails;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequePaperWithDetails;

public class GetAllChequePaperWithDetailsService(IDataBaseContext context) : IGetAllChequePaperWithDetailsService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResulGetAllChequePaperWithDetailsDto>>> GetAllChequePaperWithDetails(RequestGetAllChequePaperWithDetailsDto request)
    {
        int rowsCount = 0;
        var qurGetAllChequePaper = _context.ChequePapers
            .Where(x => x.ChequeBookId == request.ChequeBookId).Select(x => new ResulGetAllChequePaperWithDetailsDto()
            {
                Id = x.ID,
                SerialNumber = x.SerialNumber,
                ShenaseSayadi = x.ShenaseSayadi,
                StatusName = x.Status.Name,
                StatusId = x.StatusId,
                ForUser = x.StorehouseReceiptChequePapers.FirstOrDefault() != null ? x.StorehouseReceiptChequePapers.First().StoreHouseReceipt.UserInfo :
                          x.StoreHouseReceiptPayingTypeMixedChequePapers.FirstOrDefault() != null ? x.StoreHouseReceiptPayingTypeMixedChequePapers.First().StoreHouseReceiptPayingTypeMixed.StoreHouseReceipt.UserInfo : null,
            }).Select(x => new ResulGetAllChequePaperWithDetailsDto()
            {
                Id = x.Id,
                SerialNumber = x.SerialNumber,
                ShenaseSayadi = x.ShenaseSayadi,
                StatusName = x.StatusName,
                StatusId = x.StatusId,
                ForUser = x.ForUser,
                ForUserFullName = x.ForUser != null ? x.ForUser.FirstName + " - " + x.ForUser.LastName : null
            }).AsQueryable();

        var result = await qurGetAllChequePaper.ToListAsync();

        return new ResultDto<List<ResulGetAllChequePaperWithDetailsDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = result,
            ListCount = rowsCount
        };
    }
}