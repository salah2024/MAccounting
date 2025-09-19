using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequeBook;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequeBook;

public interface IGetAllChequeBookService
{
    ResultDto<List<ResultGetAllChequeBookDto>> GetAllChequeBook();
}