using Accounting.Application.Interface.Application.Pwa.Customer.Queries.DoesMobileExist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Services.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNomber;
using Accounting.Common.Constants;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Application.Pwa.Customer.Queries.DoesMobileExist;

public class DoesMobileExistService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor) : IDoesMobileExistService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<(bool DoesMobileExist, bool IsConfirm, bool IsCreatorIdNull, bool CustomerBelongsToCurrentVisitor, string? customerVisitorFullName)> DoesMobileExist(RequestGetCustomerInfoWithMobileNumberDto request)
    {
        var customerRoleId = ConstantKeys.CustomerRoleId;
        var currentVisitorId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var customer = await _context.Users
            .Where(x => x.UserInRoles.Any(ur => ur.RoleId == customerRoleId))
            .Where(x => x.PhoneNumber == request.MobileNumber)
            .Select(x => new
            {
                x.CreatorId,
                x.IsConfirm
            })
            .FirstOrDefaultAsync();
        // با این شماره تلفن، مشتری ایجاد نشده است
        if (customer is null)
        {
            return (false, default, default, default, default);
        }

        // آیا این مشتری از قبل تایید شده است
        if (customer.IsConfirm)
        {
            return (true, true, default, default, default);
        }

        if (customer.CreatorId == null)
        {
            return (true, false, true, default, default);
        }

        // با این شماره تلفن از قبل مشتری ایجاد شده است و این مشتری متعلق
        // به ویزیتور داخل سیستم است
        // یا این مشتری سازنده ندارد
        if (currentVisitorId == customer.CreatorId)
        {
            return (true, false, false, true, default);
        }

        // با این شماره تلفن از قبل مشتری ایجاد شده است
        // ولی این مشتری متعلق به ویزیتور جاری سیستم نیست
        var customerCreatorFullName = await _context.Users
            .Where(x => x.Id == customer.CreatorId)
            .Select(x => x.FirstName + " " + x.LastName)
            .FirstAsync();
        return (true, false, false, false, customerCreatorFullName);
    }
}