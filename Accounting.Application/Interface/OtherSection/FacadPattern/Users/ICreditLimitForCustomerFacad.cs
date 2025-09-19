using Accounting.Application.Interface.UserSection.CreditLimitForCustomer.Commands.InsertNewCreditLimitForCustomer;
using Accounting.Application.Interface.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users
{
    public interface ICreditLimitForCustomerFacad
    {
        IInsertNewCreditLimitForCustomerService insertNewCreditLimitForCustomerService { get; }
        IGetCreditLimitForCustomerActiveService getCreditLimitForCustomerActiveService { get; }

    }
}
