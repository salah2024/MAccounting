using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserInfoRoles;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetUserInfoRoles;

public class GetUserInfoRolesService : IGetUserInfoRolesService
{
    private readonly IDataBaseContext _context;
    public GetUserInfoRolesService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultUserRolesDto>> GetRolesWithId(RequestUserRolesDto Request)
    {
        List<ResultUserRolesDto> ResultRoles = _context.UserInRoles.Include(x => x.Role).Where(x => x.UserId == Request.UserId)
            .Select(p => new ResultUserRolesDto()
            {
                RoleId = p.Role.Id,
                RoleName = p.Role.Name,
                Description = p.Role.Description,
            }).ToList();
        return new ResultDto<List<ResultUserRolesDto>>()
        {
            Data = ResultRoles,
            IsSuccess = true,
            Message = "The list was returned correctly",
        };
    }
}