using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCountries
{
    public interface IGetAllCountriesService
    {
        Task<Dictionary<Guid, string>> GetAllCountryAsync();
    }
}
