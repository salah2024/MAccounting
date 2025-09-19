using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;

public interface IGetAllLanguageForCustomerInsertIraqService
{
    ResultDto<List<ResultGetAllLanguageForCustomerIraqDto>> GetAllLanguageForCustomerInsertIraq();
}