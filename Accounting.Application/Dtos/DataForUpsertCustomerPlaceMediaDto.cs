using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;

namespace Accounting.Application.Dtos
{
    public class DataForUpsertCustomerPlaceMediaDto
    {
        public string CustomerFullName { get; set; }
        public string CustomerPlaceName { get; set; }
        public List<ResultMediaTypeForCustomerMediaDto> MediaTypes { get; set; }
    }
}
