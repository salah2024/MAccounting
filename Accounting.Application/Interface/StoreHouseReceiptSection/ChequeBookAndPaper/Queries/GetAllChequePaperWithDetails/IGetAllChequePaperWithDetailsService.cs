using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequePaperWithDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequePaperWithDetails;

public interface IGetAllChequePaperWithDetailsService
{
    Task<ResultDto<List<ResulGetAllChequePaperWithDetailsDto>>> GetAllChequePaperWithDetails(RequestGetAllChequePaperWithDetailsDto request);
}
