using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCountryForCustomerInsert;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCountryForCustomerInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCountryForCustomerInsert;

public interface IGetCountryForCustomerInsertIraqService
{
    ResultDto<List<ResultAllCountryForCustomerInsertIraqDto>> GetCountryForCustomerInsertIraq();
}