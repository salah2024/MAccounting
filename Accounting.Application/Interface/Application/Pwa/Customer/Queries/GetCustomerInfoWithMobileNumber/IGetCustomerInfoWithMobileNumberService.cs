using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNomber;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Interface.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNumber
{
    public interface IGetCustomerInfoWithMobileNumberService
    {
        Task<ResultGetCustomerInfoWithMobileNumberDto?> GetCustomerInfoWithMobileNumber(RequestGetCustomerInfoWithMobileNumberDto request);
    }
}
