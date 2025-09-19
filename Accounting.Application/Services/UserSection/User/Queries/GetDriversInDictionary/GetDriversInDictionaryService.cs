using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetDriversInDictionary;
using Accounting.Application.Services.UserSection.User.Queries.GetDistributorsInDictionary;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.User.Queries.GetDriversInDictionary;

public class GetDriversInDictionaryService(IDataBaseContext context) : IGetDriversInDictionaryService
{
    private readonly IDataBaseContext _context = context;

    public Task<Dictionary<Guid, string>> ExecuteAsync(RequestGetDriversInDictionaryDto request)
    {
        var driverId = ConstantKeys.DriverRoleId;
        return _context.Users.Where(x => x.UserInRoles.Any(ur => ur.RoleId == driverId))
            .Where(x => (x.FirstName + " " + x.LastName).Contains(request.Term))
            .ToDictionaryAsync(x => x.Id, x => x.FirstName + " " + x.LastName);
    }
}

