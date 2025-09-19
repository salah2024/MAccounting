using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.InsertNewCreditLimitForCustomerIraq;

public interface IInsertNewCreditLimitForCustomerService
{
    ResultDto InsertNewCreditLimitForCustomerIraq(CreditLimitForCustomerFrm Request);
}
