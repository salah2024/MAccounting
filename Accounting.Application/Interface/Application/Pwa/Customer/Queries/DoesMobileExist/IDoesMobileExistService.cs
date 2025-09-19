using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNomber;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Pwa.Customer.Queries.DoesMobileExist
{
    public interface IDoesMobileExistService
    {
        Task<(bool DoesMobileExist, bool IsConfirm, bool IsCreatorIdNull, bool CustomerBelongsToCurrentVisitor, string? customerVisitorFullName)> DoesMobileExist(RequestGetCustomerInfoWithMobileNumberDto mobileNumber);
    }
}
