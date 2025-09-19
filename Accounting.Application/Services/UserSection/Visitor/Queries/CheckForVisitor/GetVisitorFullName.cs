using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.CheckForVisitor;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.CheckForVisitor;

public class GetVisitorFullName(IDataBaseContext context) : IGetVisitorFullName
{
    private readonly IDataBaseContext _context = context;

    public Task<string?> ExecuteAsync(Guid visitorId)
    {
        var visitorRoleId = ConstantKeys.VisitorRoleId;
        return _context.Users.Where(x => x.UserInRoles.Any(ur => ur.RoleId == visitorRoleId))
            .Where(x => x.Id == visitorId)
            .Select(x => x.FirstName + " " + x.LastName)
            .FirstOrDefaultAsync();
    }
}