using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoIdForPwa;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoIdForPwa
{
    public interface IGetAllMediaWithCustomerPlaceInfoIdForPwaService
    {
        Task<Dictionary<Guid, string?>> GetAllMediaWithCustomerPlaceInfoIdForPwaAsync(RequestGetAllMediaWithCustomerPlaceInfoIdForPwaDto request, string mediaType);
    }
}
