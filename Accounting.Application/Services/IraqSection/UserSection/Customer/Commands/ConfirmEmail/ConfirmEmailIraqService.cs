using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.ConfirmEmail;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ConfirmEmail;

public class ConfirmEmailIraqService(IDataBaseContext context) : IConfirmEmailIraqService
{
    private readonly IDataBaseContext _context = context;
    //private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;
    //private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    public async Task<ResultDto> ConfirmEmailIraq(string email, Guid activationToken)
    {
        var result = new ResultDto();
        var userInfo = await _context.Users
            .Where(x => x.Email == email)
            .FirstOrDefaultAsync(x => x.EmailCheckCode == activationToken);
        if (userInfo != null)
        {
            if (userInfo.EmailConfirmed)
            {
                result.IsSuccess = true;
                return result;
            }

            userInfo.EmailConfirmed = true;
            await _context.SaveChangesAsync();

            result.IsSuccess = true;
            return result;
        }

        return result;
    }
}
