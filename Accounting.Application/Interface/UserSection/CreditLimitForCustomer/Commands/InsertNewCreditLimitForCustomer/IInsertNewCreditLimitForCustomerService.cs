using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CreditLimitForCustomer.Commands.InsertNewCreditLimitForCustomer;

public interface IInsertNewCreditLimitForCustomerService
{
    ResultDto InsertNewCreditLimitForCustomer(CreditLimitForCustomerFrm Request);
}