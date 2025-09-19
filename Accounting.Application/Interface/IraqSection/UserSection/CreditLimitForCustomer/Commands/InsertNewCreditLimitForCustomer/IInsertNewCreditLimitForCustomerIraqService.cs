using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.CreditLimitForCustomer.Commands.InsertNewCreditLimitForCustomer;

public interface IInsertNewCreditLimitForCustomerIraqService
{
    ResultDto InsertNewCreditLimitForCustomerIraq(CreditLimitForCustomerIraqFrm Request);
}