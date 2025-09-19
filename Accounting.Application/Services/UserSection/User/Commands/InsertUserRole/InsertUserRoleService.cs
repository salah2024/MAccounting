using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.InsertUserRoles;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.UserSection.User.Commands.InsertUserRole;

public class InsertUserRoleService : IInsertUserRoleService
{
    private readonly IDataBaseContext _context;
    public InsertUserRoleService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto InsertUserRole(RequestUserRoleListForInsertDto Request)
    {
        Guid UserId = Request.UserId;
        var AllUserRoles = _context.UserInRoles.Where(x => x.UserId == UserId).ToList();
        foreach (var item in AllUserRoles)
        {
            item.IsDeleted = true;
            item.RemoveDateTime = DateTime.Now;
        }

        foreach (var item in Request.lstRoleId)
        {
            clsUserInRole userInRole = new clsUserInRole()
            {
                UserId = UserId,
                RoleId = item
            };
            _context.UserInRoles.Add(userInRole);
        }
        _context.SaveChanges();

        string strMessage = "insert was done correctly";
        return new ResultDto()
        {
            IsSuccess = true,
            Message = strMessage
        };
    }
}