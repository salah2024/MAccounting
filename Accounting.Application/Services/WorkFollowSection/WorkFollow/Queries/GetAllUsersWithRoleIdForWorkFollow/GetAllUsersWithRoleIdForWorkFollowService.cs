using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllUsersWithRoleIdForWorkFollow;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllUsersWithRoleIdForWorkFollow;

public class GetAllUsersWithRoleIdForWorkFollowService: IGetAllUsersWithRoleIdForWorkFollowService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllUsersWithRoleIdForWorkFollowService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultAllUsersForWorkFollowDto>> 
        GetAllUsersWithRoleIdForWorkFollow(RequestGetAllUsersWithRolesForWorkFollowDto Request)
    {
        try
        {
            List<ResultAllUsersForWorkFollowDto> lstResultAllUsers = _context.UserInRoles
                .Include(x => x.UserInfo).Include(x => x.Role)
                .Select(p => new ResultAllUsersForWorkFollowDto()
                {
                    RoleId = p.RoleId,
                    UserId = p.UserInfo.Id,
                    FullName = p.UserInfo.FirstName + " " + p.UserInfo.LastName,
                }).Where(x => x.RoleId == Request.RoleId).ToList();
            return new ResultDto<List<ResultAllUsersForWorkFollowDto>>
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = lstResultAllUsers,
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while listing";
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = strMessage
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<List<ResultAllUsersForWorkFollowDto>>
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultAllUsersForWorkFollowDto>(),
                ListCount = 0
            };
        }
    }
}