using Accounting.Application.Interface.Application.Users.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.Users.Commands.AddPhoneNumberToUser;

public class AddPhoneNumberToUserByVisitorService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor)
    : IAddPhoneNumberToUserByVisitorService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<ResultDto<ResultAddPhoneNumberToUserDto>> ExecuteAsync(RequestAddPhoneNumberToUserDto request)
    {
        var result = new ResultDto<ResultAddPhoneNumberToUserDto>()
        {
            IsSuccess = true,
            Data = new()
            {
                PhoneNumber = request.PhoneNumber,
                CustomerId = request.CustomerId
            }
        };
        var user = await _context.Users.Where(x => x.Id == request.CustomerId)
            .Where(x => x.PhoneNumber == null)
            .FirstOrDefaultAsync(x => !x.IsConfirm);
        // سازنده کاربر، باید ویزیتور داخل سیستم باشد
        if (user is null)
        {
            return result;
        }

        user.PhoneNumber = request.PhoneNumber;
        await _context.SaveChangesAsync();
        return result;
    }
}