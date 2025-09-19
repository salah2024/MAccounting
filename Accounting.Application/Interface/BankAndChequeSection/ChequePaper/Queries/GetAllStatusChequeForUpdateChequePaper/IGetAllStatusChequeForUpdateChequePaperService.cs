using Accounting.Application.Services.BankAndChequeSection.ChequePaper.Queries.GetAllStatusChequeForUpdateChequePaper;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.ChequePaper.Queries.GetAllStatusChequeForUpdateChequePaper;



public interface IGetAllStatusChequeForUpdateChequePaperService
{
    ResultDto<List<ResultGetAllStatusChequeForUpdateChequePaperDto>> GetAllStatusChequeForUpdateChequePaper();
}