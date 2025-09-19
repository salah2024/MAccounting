using Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetAllBranchBankWithBankId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BranchBank.Queries.GetAllBranchBankWithBankId;

public interface IGetAllBranchBankWithBankIdService
{
    ResultDto<List<ResultGetAllBranchBankWithBankIdDto>> GetAllBranchBankWithBankId(RequestGetAllBranchBankWithBankIdDto request);
}