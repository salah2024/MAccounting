using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Interface.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNumber;
using Accounting.Common.Function;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNomber;

public class GetCustomerInfoWithMobileNumberService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor)
    : IGetCustomerInfoWithMobileNumberService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<ResultGetCustomerInfoWithMobileNumberDto?> GetCustomerInfoWithMobileNumber(RequestGetCustomerInfoWithMobileNumberDto request)
    {
        var currentVisitorId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var result = await _context.Users
            .Where(u => u.PhoneNumber == request.MobileNumber)
            .Where(x => x.CreatorId == null || x.CreatorId == currentVisitorId)
            .Where(x => x.UserInRoles.Any(ur => ur.RoleId == ConstantKeys.CustomerRoleId))
            .Select(item => new ResultGetCustomerInfoWithMobileNumberDto()
            {
                Id = item.Id,
                FirstName = item.FirstName,
                LastName = item.LastName,
                BirthDate = item.BirthDate.ToString(),
                NationalCode = item.NationalCode,
                NationalityId = item.NationalityId,
                Gender = item.Gender
            }).FirstOrDefaultAsync();
        if (result is { BirthDate: not null })
        {
            result.BirthDate = result.BirthDate.ConvertToPersianDateWithEx();
        }
        return result;
    }
    private async Task<bool> CheckIsExistMobileNumber(string phoneNumber)
    {
        return await _context.Users.AnyAsync(u => u.PhoneNumber == phoneNumber);
    }
}