using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNomber
{
    public class ResultGetCustomerInfoWithMobileNumberDto
    {
        public Guid? Id { get; set; }
        public Guid? NationalityId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? NationalCode { get; set; }
        public string? BirthDate { get; set; }
        public bool? Gender { get; set; }

    }
}
