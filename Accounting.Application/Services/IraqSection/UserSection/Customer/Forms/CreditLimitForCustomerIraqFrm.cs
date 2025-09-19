
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertNewRequestCreditLimitForCustomerIraq;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;

public class CreditLimitForCustomerIraqFrm
{
    public Guid UserInfoId { get; set; }
    public List<RequestCreditLimitForCustomerIraqDto> lstCreditLimitForCustomerIraq { get; set; }
}