using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.UserSection.User.Queries.GetUserAllDetailsForEdit
{
    public class CreditLimitForCustomerActiveForEditDto
    {
        public decimal Amount { get; set; }
        //public DateTime Date { get; set; }
        public bool IsCash { get; set; }
    }
}
