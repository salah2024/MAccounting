using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetDistributorsInDictionary;
using Accounting.Application.Interface.UserSection.User.Queries.GetDriversInDictionary;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.User.Queries.GetDistributorsInDictionary;

public class GetDistributorsInDictionaryService(IDataBaseContext context) : IGetDistributorsInDictionaryService
{
    private readonly IDataBaseContext _context = context;

    public Task<Dictionary<Guid, string>> ExecuteAsync(RequestGetDistributorsInDictionaryDto request)
    {
        var distributorRoleId = ConstantKeys.DistributorRoleId;
        return _context.Users.Where(x => x.UserInRoles.Any(ur => ur.RoleId == distributorRoleId))
            .Where(x => (x.FirstName + " " + x.LastName).Contains(request.Term))
            .ToDictionaryAsync(x => x.Id, x => x.FirstName + " " + x.LastName);
    }
}
