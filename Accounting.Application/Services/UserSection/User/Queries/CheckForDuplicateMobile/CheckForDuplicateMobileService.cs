using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.CheckForDuplicateMobile;
using Accounting.Common.Constants;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.User.Queries.CheckForDuplicateMobile;

public class CheckForDuplicateMobileService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor) : ICheckForDuplicateMobileService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public Task<bool> ExecuteAsync(RequestCheckForDuplicateMobileDto request)
    {
        var visitorId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var visitorRoleId = ConstantKeys.VisitorRoleId;

        return _context.Users.Where(x => x.PhoneNumber == request.Mobile)
            .Where(x => x.Id != request.CustomerId)
            .AnyAsync();
    }
}