using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserInfoUserGroups;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetUserInfoUserGroups;

public class GetUserInfoUserGroupsService: IGetUserInfoUserGroupsService
{
    private readonly IDataBaseContext _context;
    public GetUserInfoUserGroupsService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultUserInfoUserGroupsDto>> GetUserInfoUserGroups(RequestUserInfoUserGroupsDto Request)
    {
        List<ResultUserInfoUserGroupsDto> ResultUserInfoUserGroups = _context.UserInfoUserGroups.Include(x => x.UserGroup).Where(x => x.UserInfoId == Request.UserId)
            .Select(p => new ResultUserInfoUserGroupsDto()
            {
                GroupId = p.UserGroup.ID,
                GroupName = p.UserGroup.Name,
                Description = p.UserGroup.Description,
            }).ToList();

        return new ResultDto<List<ResultUserInfoUserGroupsDto>>()
        {
            Data = ResultUserInfoUserGroups,
            IsSuccess = true,
            Message = "The list was returned correctly",
        };
    }
}