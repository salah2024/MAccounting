using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNomber;

namespace Accounting.Application.Dtos
{
    public class GetDataForUpsertCustomerDto
    {
        public bool DoesMobileExist { get; set; }
        public ResultGetCustomerInfoWithMobileNumberDto CustomerInfo { get; set; }
    }
}
