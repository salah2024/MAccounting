using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Dtos
{
    public class GetAllDataCustomerPlaceMediaByCustomerPlaceIdDto
    {
        public Dictionary<Guid, string?> PlaceMediaPhoto { get; set; }
        public Dictionary<Guid, string?> PlaceMediaVideo { get; set; }
    }
}
