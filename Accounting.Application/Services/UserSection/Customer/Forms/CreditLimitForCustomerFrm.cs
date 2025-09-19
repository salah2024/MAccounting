using Accounting.Application.Services.UserSection.Customer.Commands.InsertNewRequestCreditLimitForCustomer;

namespace Accounting.Application.Services.UserSection.Customer.Forms;

public class CreditLimitForCustomerFrm
{
    public Guid UserInfoId { get; set; }
    public List<RequestCreditLimitForCustomerDto> lstCreditLimitForCustomer { get; set; }
}