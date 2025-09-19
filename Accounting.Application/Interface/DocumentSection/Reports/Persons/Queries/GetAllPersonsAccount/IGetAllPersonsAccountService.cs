using Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllPersonsAccount;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.Reports.Persons.Queries.GetAllPersonsAccount;

public interface IGetAllPersonsAccountService
{
    ResultDto<ResultGetAllPersonsAccountDto> GetAllPersonsAccount(RequestGetAllPersonsAccountDto Request);
}
