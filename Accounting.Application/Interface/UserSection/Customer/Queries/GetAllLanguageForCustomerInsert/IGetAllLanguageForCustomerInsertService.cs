using Accounting.Application.Services.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;

public interface IGetAllLanguageForCustomerInsertService
{
    ResultDto<List<ResultGetAllLanguageForCustomerDto>> GetAllLanguageForCustomerInsert();
}