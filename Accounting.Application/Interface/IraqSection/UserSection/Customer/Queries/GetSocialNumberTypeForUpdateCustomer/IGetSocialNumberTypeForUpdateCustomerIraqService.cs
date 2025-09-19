using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetSocialNumberTypeForUpdateCustomerIraq;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetSocialNumberTypeForUpdateCustomer;

public interface IGetSocialNumberTypeForUpdateCustomerIraqService
{
    ResultDto<List<ResultGetSocialNumberTypeForUpdateCustomerIraqDto>> GetSocialNumberTypeForUpdateCustomerIraq();
}