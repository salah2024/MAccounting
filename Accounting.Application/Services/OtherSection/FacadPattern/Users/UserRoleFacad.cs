using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.UserSection.UserRole.Queries.CheckUserInRole;
using Accounting.Application.Services.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;
using Accounting.Application.Services.UserSection.UserRole.Queries.CheckUserInRole;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class UserRoleFacad(IDataBaseContext context) : IUserRoleFacad
{
    private readonly IDataBaseContext _context = context;

    private ICheckUserInRoleService? _checkUserInRoleService;

    public ICheckUserInRoleService CheckUserInRoleService => _checkUserInRoleService ??= new CheckUserInRoleService(_context);
}