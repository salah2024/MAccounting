using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Application.Customer.Common
{
    public class GetDataForCreateCustomerDto
    {
        /// <summary>
        /// لیست تمامی کشور ها
        /// </summary>
        public Dictionary<Guid, string> Countries { get; set; }
    }
}
