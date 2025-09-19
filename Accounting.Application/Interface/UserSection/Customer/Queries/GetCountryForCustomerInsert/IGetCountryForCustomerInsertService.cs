using Accounting.Application.Services.UserSection.Customer.Queries.GetCountryForCustomerInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetCountryForCustomerInsert;

public interface IGetCountryForCustomerInsertService
{
    ResultDto<List<ResultAllCountryForCustomerInsertDto>> GetCountryForCustomerInsert();
}