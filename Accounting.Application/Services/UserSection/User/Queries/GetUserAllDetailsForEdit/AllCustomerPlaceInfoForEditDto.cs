using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.UserSection.User.Queries.GetUserAllDetailsForEdit
{
    public class AllCustomerPlaceInfoForEditDto
    {
        public string Name { get; set; }
        public decimal Lang { get; set; }
        public decimal Lat { get; set; }
        public string Phone { get; set; }
        public string PostalCode { get; set; }
        public Guid RouteId { get; set; }
        public Guid AreaId { get; set; }
        public Guid CityId { get; set; }
        public Guid ProvinceId { get; set; }
        public Guid CountryId { get; set; }
        public string Address { get; set; }
        public CustomerPlaceInfoCompanyInfoForEditDto CompanyInfo { get; set; }

    }
}
