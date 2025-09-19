using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;

namespace Accounting.Application.Dtos
{
    public class GetDataForUpsertCustomerPlaceDto
    {
        
        public ResultGetCustomerPlaceWithCustomerPlaceIdDto CustomerPlace { get; set; }

    }
}
